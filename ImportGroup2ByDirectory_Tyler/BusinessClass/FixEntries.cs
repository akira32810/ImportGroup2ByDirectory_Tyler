using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.BusinessClass
{
    class FixEntries
    {
        public static Tuple<int,List<string>> FixLessthan_16_pipes(List<string> lineData)
        {

       
                string s = string.Empty;
                string temp = string.Empty;
                
                StringBuilder sb = new StringBuilder();

                List<string> AddCorrectstr = new List<string>();
         
                int countCorrectStr = 0;
            
                for (var i = 0; i < lineData.Count; i++)
                {
                    var splitData = lineData[i].Split('|');

                    if (splitData[0].Length == 11)
                    {
                        AddCorrectstr.Add(lineData[i]);
                        countCorrectStr++;

                    }

                    if (splitData[0].Length != 11)
                    {
                        AddCorrectstr[countCorrectStr - 1].Replace("\r\n", "");

                  
                        AddCorrectstr[countCorrectStr - 1] = AddCorrectstr[countCorrectStr - 1] + lineData[i];
                    }
                }
                //foreach (var line in AddCorrectstr)
                //{
                //    sb.AppendLine(line);
                //}

                return Tuple.Create(AddCorrectstr.Count,AddCorrectstr);

  

            
        }

        /*orginal
                     //string[] DocKey =new string[]{ "Document Number", "Recording Date & Time", "Pages", "DocumentType",
            //                                "Grantor","GrantorCorp","Grantee","GranteeCorp","Legal","SaleAmount",
            //                                "DeedDocTax","MortgageAmnt","MortgageDocTax","IntangibleTax","Case number",
            //                                "Related Document Number", "Related Page Number"};

            //File.WriteAllText(@"X:\group2_data\Group2_AllText\2019\pipeDataCount.txt", "Total rows: " + Num_of_lines + " \r\n less than 16 pipe total: " + pipe_lessthan_16 + " \r\n 16 pipe total: " + pipe_16 + " \r\n  17 pipe total: " + pipe_17 + " \r\n more than 17 pipe total: " + pipe_morethan17 + " ");


            //using (StreamReader sr = File.OpenText(@"X:\group2_data\Group2_AllText\2019\pipes_lessThan16.txt"))
            //{
            //    string s = string.Empty;
            //    string temp = string.Empty;
            //    List<String> lineData = new List<string>();
            //    StringBuilder sb = new StringBuilder();


            //    List<string> AddCorrectstr = new List<string>();

            //    List<string> WhichFieldsBroken = new List<string>();
            //    int countCorrectStr = 0;
            //    //remember to ignore when blank, on the foreach loop.
            //    while ((s = sr.ReadLine()) != null)
            //    {

            //        lineData.Add(s);

            //    }

            //    for (var i = 0; i < lineData.Count; i++)
            //    {
            //        var splitData = lineData[i].Split('|');

            //        if (splitData[0].Length == 11)
            //        {
            //            AddCorrectstr.Add(lineData[i]);
            //            countCorrectStr++;

            //        }


            //        if (splitData[0].Length != 11)
            //        {
            //            AddCorrectstr[countCorrectStr - 1].Replace("\r\n", "");

            //            //which field is broken
            //            var brokeAt = DocKey[((AddCorrectstr[countCorrectStr - 1].Count(x => x == '|')) - 1)];
            //            WhichFieldsBroken.Add(AddCorrectstr[countCorrectStr - 1].Split('|')[0].ToString() +"(break at):  "+brokeAt+ "\r\n");
                        
            //            //fix field
            //            AddCorrectstr[countCorrectStr - 1] = AddCorrectstr[countCorrectStr - 1] + lineData[i];
            //        }
            //    }
            //    foreach (var line in AddCorrectstr)
            //    {
            //        sb.AppendLine(line);
            //    }
            

            //    File.WriteAllText(@"X:\group2_data\Group2_AllText\2019\pipes_lessThan16_fixit.txt", sb.ToString());

            //    sb.Clear();
            //    foreach (var line in WhichFieldsBroken)
            //    {
            //        sb.AppendLine(line);
            //    }
            //    File.WriteAllText(@"X:\group2_data\Group2_AllText\2019\Broken_Fields.txt", sb.ToString());
            //}*/
    }
}
