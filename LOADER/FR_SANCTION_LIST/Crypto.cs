using System;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;

namespace FR_SANCTION_LIST
{
    public static class Crypto
    {
        static LoggerUtils loggerUtils = new LoggerUtils();

        // This constant is used to determine the keysize of the encryption algorithm in bits.
        // We divide this by 8 within the code below to get the equivalent number of bytes.
        private const int Keysize = 256;

        // This constant determines the number of iterations for the password bytes generation function.
        private const int DerivationIterations = 1000;

        // Password salt
        private const string passPhrase = "MAKV2SPBNI99212";

        // Options.xml path
        private const string configPath = "UNListLoader.exe.config";

        public static void Encrypt()
        {
            string encString = "", plainText = "";
            plainText = GetConnString();
            if (plainText == "")
                return;

            // Salt and IV is randomly generated each time, but is preprended to encrypted cipher text
            // so that the same Salt and IV values can be used when decrypting.  
            var saltStringBytes = Generate256BitsOfRandomEntropy();
            var ivStringBytes = Generate256BitsOfRandomEntropy();
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            using (var password = new Rfc2898DeriveBytes(passPhrase, saltStringBytes, DerivationIterations))
            {
                var keyBytes = password.GetBytes(Keysize / 8);
                using (var symmetricKey = new RijndaelManaged())
                {
                    symmetricKey.BlockSize = 256;
                    symmetricKey.Mode = CipherMode.CBC;
                    symmetricKey.Padding = PaddingMode.PKCS7;
                    using (var encryptor = symmetricKey.CreateEncryptor(keyBytes, ivStringBytes))
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                            {
                                cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                cryptoStream.FlushFinalBlock();
                                // Create the final bytes as a concatenation of the random salt bytes, the random iv bytes and the cipher bytes.
                                var cipherTextBytes = saltStringBytes;
                                cipherTextBytes = cipherTextBytes.Concat(ivStringBytes).ToArray();
                                cipherTextBytes = cipherTextBytes.Concat(memoryStream.ToArray()).ToArray();
                                memoryStream.Close();
                                cryptoStream.Close();
                                encString = Convert.ToBase64String(cipherTextBytes);
                            }
                        }
                    }
                }
            }

            SetConnString(encString, 1);
        }

        public static string Decrypt(bool dosave)
        {
            string cipherText = GetConnString(), decString = "";
            // Get the complete stream of bytes that represent:
            // [32 bytes of Salt] + [32 bytes of IV] + [n bytes of CipherText]
            var cipherTextBytesWithSaltAndIv = Convert.FromBase64String(cipherText);
            // Get the saltbytes by extracting the first 32 bytes from the supplied cipherText bytes.
            var saltStringBytes = cipherTextBytesWithSaltAndIv.Take(Keysize / 8).ToArray();
            // Get the IV bytes by extracting the next 32 bytes from the supplied cipherText bytes.
            var ivStringBytes = cipherTextBytesWithSaltAndIv.Skip(Keysize / 8).Take(Keysize / 8).ToArray();
            // Get the actual cipher text bytes by removing the first 64 bytes from the cipherText string.
            var cipherTextBytes = cipherTextBytesWithSaltAndIv.Skip((Keysize / 8) * 2).Take(cipherTextBytesWithSaltAndIv.Length - ((Keysize / 8) * 2)).ToArray();

            using (var password = new Rfc2898DeriveBytes(passPhrase, saltStringBytes, DerivationIterations))
            {
                var keyBytes = password.GetBytes(Keysize / 8);
                using (var symmetricKey = new RijndaelManaged())
                {
                    symmetricKey.BlockSize = 256;
                    symmetricKey.Mode = CipherMode.CBC;
                    symmetricKey.Padding = PaddingMode.PKCS7;
                    using (var decryptor = symmetricKey.CreateDecryptor(keyBytes, ivStringBytes))
                    {
                        using (var memoryStream = new MemoryStream(cipherTextBytes))
                        {
                            using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                            {
                                var plainTextBytes = new byte[cipherTextBytes.Length];
                                var decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                                memoryStream.Close();
                                cryptoStream.Close();
                                decString = Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                            }
                        }
                    }
                }
            }

            if (dosave)
                SetConnString(decString, 0);

            return decString;
        }

        private static byte[] Generate256BitsOfRandomEntropy()
        {
            var randomBytes = new byte[32]; // 32 Bytes will give us 256 bits.
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                // Fill the array with cryptographically secure random bytes.
                rngCsp.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        private static string GetConnString()
        {
            try
            {
                XDocument doc = XDocument.Load(configPath);
                var appSettings = doc.Root.Element("appSettings");
                string el = "";
                List<XElement> elements = appSettings.Elements().ToList();
                foreach (XElement element in elements)
                {
                    if (element.Attribute("key").Value == "connection_string")
                    {
                        el = element.Attribute("value").Value;
                    }
                }

                return el;
            }
            catch (Exception ex)
            {
                loggerUtils.writeErrorLog("GetConnString: " + ex.Message);
                return "";
            }
        }

        private static void SetConnString(string input, int is_encrypted)
        {
            try
            {
                XDocument doc = XDocument.Load(configPath);
                var appSettings = doc.Root.Element("appSettings");
                string el = "";
                List<XElement> elements = appSettings.Elements().ToList();
                foreach (XElement element in elements)
                {
                    if (element.Attribute("key").Value == "connection_string")
                    {
                        element.Attribute("value").Value = input;
                    }
                    else if (element.Attribute("key").Value == "is_encrypted")
                    {
                        element.Attribute("value").Value = is_encrypted.ToString();
                    }
                }

                doc.Save(configPath);
            }
            catch (Exception ex)
            {
                loggerUtils.writeErrorLog("SetConnString: " + input + ", " + ex.Message);
                return;
            }
        }
    }
}
