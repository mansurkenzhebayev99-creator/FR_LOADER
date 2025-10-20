using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.IO.Compression;
using FR_SANCTION_LIST.Model;


namespace FR_SANCTION_LIST
{
    class Program
    {
        static void Main(string[] args)
        {
            LoggerUtils loggerUtils = new LoggerUtils();
            DB db = null;
            string hash = "";

            try
            {
                if (args.Length > 0)
                {
                    if (args[0].ToUpper() == "-ENC")
                    {
                        // Encrypt connection string
                        loggerUtils.writeInfoLog("Encrypting started..");
                        Crypto.Encrypt();
                        loggerUtils.writeInfoLog("Encrypting finished.");
                        return;
                    }
                    if (args[0].ToUpper() == "-DEC")
                    {
                        // Decrypt connection string
                        loggerUtils.writeInfoLog("Decrypting started..");
                        Crypto.Decrypt(true);
                        loggerUtils.writeInfoLog("Decrypting finished.");
                        return;
                    }
                }

                db = new DB();
                loggerUtils.writeInfoLog("start", "Start working...", db, "", "fc_sanc.xml");

                String proxy = ConfigurationManager.AppSettings["proxy"].ToString();
                String ip = ConfigurationManager.AppSettings["ip"].ToString();
                String port = ConfigurationManager.AppSettings["port"].ToString();
                String username = ConfigurationManager.AppSettings["username"].ToString();
                String password = ConfigurationManager.AppSettings["password"].ToString();
                String domain = ConfigurationManager.AppSettings["domain"].ToString();
                String url = ConfigurationManager.AppSettings["url"].ToString();

                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                WebClient web = new WebClient();

                if (proxy.ToUpper() == "TRUE")
                {
                    WebProxy wp = new WebProxy(ip + ":" + port, true);
                    wp.Credentials = new NetworkCredential(username, password, domain);
                    web.Proxy = wp;
                }

                loggerUtils.writeInfoLog("process", "Downloading file from - " + url, db, "", "fc_sanc.xml");
                web.DownloadFile(url, "fc_sanc.xml");
                loggerUtils.writeInfoLog("process", "Download finished.", db, "", "fc_sanc.xml");

                /*Checking hash*/

                loggerUtils.writeInfoLog("process", "Retrieving the hash of - fc_sanc.xml", db, "", "fc_sanc.xml");
                using (var md5 = MD5.Create())
                {
                    using (var stream = File.OpenRead("fc_sanc.xml"))
                    {
                        hash = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
                    }
                }
                loggerUtils.writeInfoLog("process", "Hash of file - fc_sanc.xml - " + hash, db, hash, "fc_sanc.xml");

                loggerUtils.writeInfoLog("process", "Checking the hash in DB.", db, hash, "fc_sanc.xml");

                string status = db.CheckHash("FR_SANCTION_LIST", hash, "MD5");
                if (!status.Equals("SUCCESS")) // there is no record with this hash 
                {
                    loggerUtils.writeInfoLog("process", "There is no file with this hash in DB.", db, hash, "fc_sanc.xml");


                    new Parser().parse("fc_sanc.xml", db, hash);

                    loggerUtils.writeInfoLog("process", "Zip and Archive the parsed file...", db, hash, "fc_sanc.xml");
                    string compressedFileName = CompressFile("fc_sanc.xml", hash);
                    if (!Directory.Exists("Archive"))
                    {
                        Directory.CreateDirectory("Archive");
                    }
                    string newFileName = "Archive/" + Path.GetFileNameWithoutExtension(compressedFileName) + "_" + DateTime.Now.ToString("yyyy-MM-dd") + "_" + hash + "_" + ".zip";
                    File.Move(compressedFileName, newFileName);
                }
                else
                {
                    loggerUtils.writeInfoLog("process", "File fc_sanc.xml with hash " + hash + " already exists in DB", db, hash, "fc_sanc.xml");
                }


                loggerUtils.writeInfoLog("process", "GatherStatistics", db, hash, "fc_sanc.xml");
                db.GatherStatistics();
                loggerUtils.writeInfoLog("process", "FinalizeLoading", db, hash, "fc_sanc.xml");
                db.FinalizeLoading("fc_sanc.xml", hash);
                loggerUtils.writeInfoLog("process", "SendNotifications", db, hash, "fc_sanc.xml");
                db.SendNotifications("fc_sanc.xml", hash);

                loggerUtils.writeInfoLog("finish", "Finalization", db, hash, "fc_sanc.xml");

                db.CloseDatabase();

            }
            catch (Exception e)
            {
                loggerUtils.writeInfoLog("process", e.ToString(), db, hash, "fc_sanc.xml");
            }
        }

        private static string CompressFile(string sourceFileName, string hash)
        {
         
            using (ZipArchive archive = ZipFile.Open(Path.ChangeExtension(sourceFileName , ".zip"), ZipArchiveMode.Create))
            {
                archive.CreateEntryFromFile(sourceFileName, Path.GetFileName(sourceFileName));
            }
            return Path.ChangeExtension(sourceFileName, ".zip");
        }
    }
}
