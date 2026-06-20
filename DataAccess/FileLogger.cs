using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AlterationRecords.DataAccess
{
    public class FileLogger
    {
        public static void WriteEntry(string entry)
        {
            entry += Environment.NewLine;
            entry += "------------------------------------------------------------------------";
            entry += Environment.NewLine;
            try
            {
                Assembly executingAssembly = Assembly.GetExecutingAssembly();
                string directoryName = Path.GetDirectoryName(executingAssembly.CodeBase);
                directoryName = directoryName.Replace("file:\\", "");
                directoryName = Path.Combine(directoryName, "Logs");
                if (!Directory.Exists(directoryName))
                {
                    Directory.CreateDirectory(directoryName);
                }
                string path = string.Format("{0}\\Sonabend_{1}.Log", directoryName, DateTime.Today.ToString("MMddyyyy"));
                FileStream fileStream = null;
                try
                {
                    fileStream = new FileStream(path, FileMode.Append, FileAccess.Write);
                    fileStream.Write(Encoding.ASCII.GetBytes(entry), 0, entry.Length);
                    fileStream.Flush();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (fileStream != null)
                    {
                        fileStream.Close();
                        fileStream = null;
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}