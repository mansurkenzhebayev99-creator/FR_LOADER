using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FR_SANCTION_LIST
{
    class LoggerUtils
    {
        public static Logger logger;
        public LoggerUtils()
        {
            try
            {
                logger = LogManager.GetCurrentClassLogger();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        public void writeInfoLog(string text)
        {
            logger.Info(text);
            Console.WriteLine(text);
        }

        public void writeErrorLog(string text)
        {
            logger.Error(text);
            Console.WriteLine(text);
        }

        public void writeInfoLog(string process, string text, DB db, string fileHash, string fileName)
        {
            logger.Info(text);
            Console.WriteLine(text);
            db.InsertLog(process, fileHash, fileName, text);
        }

        public void writeErrorLog(string text, DB db)
        {
            logger.Error(text);
            Console.WriteLine(text);
        }
    }
}
