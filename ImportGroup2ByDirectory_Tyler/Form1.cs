using ImportGroup2ByDirectory_Tyler.BusinessClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//2000 is 17 pipes
//1985 is fine = 17 pipes
//1900 is 16 pipes
//1950 is 16 pipes
//1970 is 17 pipes
//1960 is 17 pipes
//1955 is 17 pipes
//1952 is 16 pipes
//1953 is 16 pipes
//1954 is 16 pipes

namespace ImportGroup2ByDirectory_Tyler
{
    public partial class Form1 : Form
    {
        public static string BrowseFolderPath;

        public static int TotalFileCounter;
        public static int FileParseCompleteCounter = 0;

        public static List<string> StringToParse = new List<string>();

        Timer DurationTimer;
        int hours = 0;
        int minutes = 0;
        int seconds = 0;

        public static int Num_of_lines = 0;
        public static int pipe_lessthan_16 = 0;
        public static int pipe_16 = 0;
        public static int pipe_17 = 0;
        public static int pipe_morethan17 = 0;

        public static string TimerNow;
        BackgroundWorker worker;
        public Form1()
        {
            InitializeComponent();

            lblTimer.Text = hours + ":" + minutes + ":" + seconds + " (hr:min:sec)";

 

        }

        private void DurationTimer_Tick(object sender, EventArgs e)
        {
            seconds++;
            if (seconds>=60)
            {
                minutes++;
                seconds = 0;
            }
            if (minutes>=60)
            {
                hours++;
                minutes = 0;
            }
            lblTimer.Text = hours + ":" + minutes + ":" + seconds + " (hr:min:sec)";
        }

        private void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowseGroup2Data.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = folderBrowseGroup2Data.SelectedPath;
                BrowseFolderPath = folderBrowseGroup2Data.SelectedPath;
            }
        }

        private void btnExportData_Click(object sender, EventArgs e)
        {
            lblTimer.Text = 0 + ":" + 0 + ":" + 0 + " (hr:min:sec)";
            DurationTimer = new Timer();
            DurationTimer.Tick += DurationTimer_Tick;
            DurationTimer.Interval = 1000;
            DurationTimer.Start();

            worker = new BackgroundWorker();
            worker.DoWork += Worker_DoWork;
            worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
            worker.RunWorkerAsync();
            worker.Dispose();

            btnExportData.Enabled = false;

        }

        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

            lblCounterFilesComplete.Text = "Import to DB completed";
            btnExportData.Enabled = true;

            pipe_lessthan_16 = 0;
            pipe_16 = 0;
            pipe_17 = 0;
            pipe_morethan17 = 0;
            Num_of_lines = 0;


            TotalFileCounter = 0;
            FileParseCompleteCounter = 0;
            StringToParse.Clear();
            DurationTimer.Stop();
            DurationTimer.Dispose();
         
          //  worker.Dispose();

        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {

            try
            {

                //unzip all files

                ZipFileJob.unzipAllFiles(BrowseFolderPath, BrowseFolderPath);

                List<string> allTextFiles = new List<string>();

                allTextFiles = ZipFileJob.CheckForExistingTextFile(BrowseFolderPath);

                //go through each text file and count number of lines total and add to string

                foreach (var file in allTextFiles)
                {
                    var lineCount_addstr = ParseFiles_DB.Return_num_ofLines_and_AddStr_ForTextFile(file);
                    //get total number of lines from each text file
                    Num_of_lines += lineCount_addstr.Item1;

                    //add string to stringbuild from each text file
                    StringToParse.AddRange(lineCount_addstr.Item2);
                    //  ParseFiles_DB.writeLinesToTextFile(file);
                }


                foreach (var item in StringToParse)
                {
                    ParseFiles_DB.ParseString(item);
                    string text = FileParseCompleteCounter.ToString() + "/" + Num_of_lines.ToString();

                    var Percentage = (int)Math.Round((double)(100 * FileParseCompleteCounter) / Num_of_lines);


                    this.Invoke(new MethodInvoker(delegate { lblCounterFilesComplete.Text = text; lblPercentDone.Text = Percentage + "% Completed"; }));

                }

            }
            catch
            {

            }

          
        }


    }
}
