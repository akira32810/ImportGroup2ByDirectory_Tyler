using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Compression;
using System.IO;

namespace ImportGroup2ByDirectory_Tyler.BusinessClass
{
    class ZipFileJob
    {
        public static void unzipAllFiles(string zipFilePath, string PathToUnzip)
        {
          
                DirectoryInfo d = new DirectoryInfo(zipFilePath);
                FileInfo[] Files = d.GetFiles("*.zip");

                foreach (FileInfo file in Files)
                {
                   try
                    {
                        ZipFile.ExtractToDirectory(file.FullName, PathToUnzip);
                    }

                    catch (IOException ex)
                    {
                    Console.Write(ex.Message);
                    }
                }

        }

        public static List<string> CheckForExistingTextFile(string zipFilePath)
        {
            DirectoryInfo d = new DirectoryInfo(zipFilePath);
            FileInfo[] Files = d.GetFiles("*.txt");

            List<string> textFiletoParse = new List<string>();

            foreach(FileInfo file in Files)
            {
                textFiletoParse.Add(file.FullName);
            }

            return textFiletoParse;

        }
    }
}
