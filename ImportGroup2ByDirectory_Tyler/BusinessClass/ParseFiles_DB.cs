using ImportGroup2ByDirectory_Tyler.Context;
using ImportGroup2ByDirectory_Tyler.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.BusinessClass
{
    class ParseFiles_DB
    {
        #region orignal function
        public static void ParseTextFile(string InputPathOfFile)
        {

            try
            {
                List<string> errorDocumentNumber = new List<string>();

                var dbInfo = new ImportGroupTwoTylerContext();


                //   return File.ReadLines(PathOfFile).First();
                using (StreamReader sr = File.OpenText(InputPathOfFile))
                {
                    string s = string.Empty;

                    var tempDocumentNumber = string.Empty;

                    //remember to ignore when blank, on the foreach loop.
                    while ((s = sr.ReadLine()) != null)
                    {

                        DocumentInfo docinfo = new DocumentInfo();
                        List<Grantor> mgrantor = new List<Grantor>();
                        List<GrantorCorp> mGrantorCorp = new List<GrantorCorp>();
                        List<Grantee> mGrantee = new List<Grantee>();
                        List<GranteeCorp> mGranteeCorp = new List<GranteeCorp>();
                        List<LegalInfo> mLegaInfo = new List<LegalInfo>();
                        List<CaseInfo> mCaseInfo = new List<CaseInfo>();
                        List<RelatedDocInfo> mRelatedDocInfo = new List<RelatedDocInfo>();
                        List<RelatedBookInfo> mRelatedBookInfo = new List<RelatedBookInfo>();

                        RawDocumentNumberData mRawDocumentNumberData = new RawDocumentNumberData();


                        string[] LineData = s.Split('|');
                        //  MessageBox.Show(s.Count(x => x == '|').ToString());

                        //   if (s.Count(x => x == '|') >= 9)
                        if (s.Count(x => x == '|') >= 17)
                        {
                            tempDocumentNumber = s;


                            var DocID = LineData[0].ToString();
                            var itemsFound = dbInfo.DocumentInfos.SingleOrDefault(x => x.DocumentNumber == DocID);
                            if (!string.IsNullOrEmpty(LineData[0].ToString()) && itemsFound == null)
                            {
                                docinfo.DocumentNumber = LineData[0].ToString();
                                docinfo.RecordingDate_Time = DateTime.Parse(LineData[1].ToString());
                                docinfo.Pages = Convert.ToInt32(LineData[2].ToString().Trim());
                                docinfo.DocumentType = LineData[3].ToString();
                                docinfo.BookPage = LineData[4].ToString();

                                var Grantors = LineData[5].Split(',').ToList();

                                foreach (var item in Grantors)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mgrantor.Add(new Grantor
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            GrantorName = item.Trim()
                                        });
                                    }
                                }

                                var GrantorCorp = LineData[6].Split(',').ToList();

                                foreach (var item in GrantorCorp)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mGrantorCorp.Add(new GrantorCorp
                                        {

                                            DocumentNumber = docinfo.DocumentNumber,
                                            GrantorCorpName = item.Trim()
                                        });
                                    }
                                }

                                var Grantee = LineData[7].Split(',').ToList();

                                foreach (var item in Grantee)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mGrantee.Add(new Grantee
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            GranteeName = item.Trim()
                                        });
                                    }
                                }

                                var GranteeCorps = LineData[8].Split(',').ToList();

                                foreach (var item in GranteeCorps)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mGranteeCorp.Add(new GranteeCorp
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            GranteeCorpName = item.Trim()
                                        });
                                    }
                                }

                                var Legals = LineData[9].Split(',').ToList();

                                foreach (var item in Legals)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mLegaInfo.Add(new LegalInfo
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            Legal = item.Trim()
                                        });
                                    }
                                }

                                docinfo.ConsiderationSaleAmnt = string.IsNullOrEmpty(LineData[10].ToString().Trim()) ? 0 : Convert.ToDecimal(LineData[10].ToString().Trim());
                                docinfo.DeedDocTax = string.IsNullOrEmpty(LineData[11].ToString().Trim()) ? 0 : Convert.ToDecimal(LineData[11].ToString().Trim());
                                docinfo.MortgageAmnt = string.IsNullOrEmpty(LineData[12].ToString().Trim()) ? 0 : Convert.ToDecimal(LineData[12].ToString().Trim());
                                docinfo.MortageDocTax = string.IsNullOrEmpty(LineData[13].ToString().Trim()) ? 0 : Convert.ToDecimal(LineData[13].ToString().Trim());
                                docinfo.IntangibleTax = string.IsNullOrEmpty(LineData[14].ToString().Trim()) ? 0 : Convert.ToDecimal(LineData[14].ToString().Trim());

                                var CaseNumbers = LineData[15].Split(',').ToList();

                                foreach (var item in CaseNumbers)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mCaseInfo.Add(new CaseInfo
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            CaseNum = item.Trim()
                                        });
                                    }
                                }

                                var RelatedDocNumbers = LineData[16].Split(',').ToList();

                                foreach (var item in RelatedDocNumbers)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {
                                        mRelatedDocInfo.Add(new RelatedDocInfo
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            RelatedDocNumber = item.Trim()
                                        });
                                    }
                                }

                                var RelatedBookNum = LineData[17].Split(',').ToList();

                                foreach (var item in RelatedBookNum)
                                {
                                    if (!string.IsNullOrEmpty(item.Trim()))
                                    {

                                        mRelatedBookInfo.Add(new RelatedBookInfo
                                        {
                                            DocumentNumber = docinfo.DocumentNumber,
                                            RelatedBook = item.Trim()

                                        });
                                    }
                                }

                            }
                            dbInfo.DocumentInfos.Add(docinfo);

                            foreach (var item in mgrantor)
                            {
                                dbInfo.Grantors.Add(item);
                            }

                            foreach (var item in mGrantorCorp)
                            {
                                dbInfo.GrantorCorps.Add(item);

                            }

                            foreach (var item in mGrantee)
                            {
                                dbInfo.Grantees.Add(item);
                            }

                            foreach (var item in mGranteeCorp)
                            {
                                dbInfo.GranteeCorps.Add(item);
                            }

                            foreach (var item in mLegaInfo)
                            {
                                dbInfo.LegalInfos.Add(item);
                            }

                            foreach (var item in mCaseInfo)
                            {
                                dbInfo.CaseInfos.Add(item);
                            }

                            foreach (var item in mRelatedDocInfo)
                            {
                                dbInfo.RelatedDocInfos.Add(item);
                            }

                            foreach (var item in mRelatedBookInfo)
                            {
                                dbInfo.RelatedBookInfos.Add(item);
                            }

                            mRawDocumentNumberData.DocumentNumber = docinfo.DocumentNumber;
                            mRawDocumentNumberData.RawDatastr = s;

                            dbInfo.RawDocumentNumberDatas.Add(mRawDocumentNumberData);
                            // dbInfo.GrantorCorps.Add(mymodel.GrantorCorps);

                            dbInfo.SaveChanges();

                        }

                        else
                        {
                            if (!errorDocumentNumber.Contains(tempDocumentNumber))
                            {
                                errorDocumentNumber.Add(tempDocumentNumber);
                            }
                        }


                        Form1.TotalFileCounter++;
                        //   File.AppendAllText("C:\\temp\\testdata.txt", s);
                        //do your thing here...

                    }

                }

                if (errorDocumentNumber.Count > 0)
                {
                    string erorNumbers = string.Empty;

                    foreach (var str in errorDocumentNumber)
                    {
                        erorNumbers += str + System.Environment.NewLine;
                    }

                    File.WriteAllText(InputPathOfFile.Replace(".txt", "_errorDocumentNumbers.txt"), erorNumbers);

                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            // StringBuilder sb = new StringBuilder();




        }

        #endregion

        public static Tuple<int, List<string>> Return_num_ofLines_and_AddStr_ForTextFile(string InputFilePath)
        {
            var linecount = 0;
            //string result;
            StringBuilder sb = new StringBuilder();
            List<string> WorkingDatasStr = new List<string>();
            List<string> LineTofix = new List<string>();
            using (StreamReader sr = File.OpenText(InputFilePath))
            {
                string s = string.Empty;


                //remember to ignore when blank, on the foreach loop.
                while ((s = sr.ReadLine()) != null)
                {
                    if (s.Count(x => x == '|') >= 17)
                    {
                        //      result = await reader.ReadLineAsync();
                        // Form1.StringToParse.Add(s);
                        WorkingDatasStr.Add(s);
                        linecount++;
                    }

                    if (s.Count(x=> x == '|') < 16)
                    {
                        LineTofix.Add(s);
                    }
                 
                }


            }
             if (LineTofix.Count>0)
            {
                var DataTofixInfo = FixEntries.FixLessthan_16_pipes(LineTofix);
                linecount += DataTofixInfo.Item1;
                // sb.AppendLine(DataTofixInfo.Item2.ToString());
                WorkingDatasStr.AddRange(DataTofixInfo.Item2);
            }
            

            return Tuple.Create(linecount, WorkingDatasStr);



        }


        public static void ParseString(string Inputstr)
        {

            try
            {
                
                //   return File.ReadLines(PathOfFile).First();

                //remember to ignore when blank, on the foreach loop.

                //  MessageBox.Show(s.Count(x => x == '|').ToString());

                //   if (s.Count(x => x == '|') >= 9)
             //   List<string> errorDocumentNumber = new List<string>();

                //if (Inputstr.Count(x => x == '|') >= 17)
                //{
                    DBWork.AddDataStr(Inputstr);
                //}

                //else
                //{
                //   Form1.errorDocumentNumber.Add(Inputstr);
                    
                //}




                //   File.AppendAllText("C:\\temp\\testdata.txt", s);
                //do your thing here...


  
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            // StringBuilder sb = new StringBuilder();




        }



        #region not in use with main program

        public static int TotalNumOfLinestxt(string InputFilePath)
        {
            var linecount = 0;
            //string result;
            using (StreamReader sr = File.OpenText(InputFilePath))
            {
                string s = string.Empty;


                //remember to ignore when blank, on the foreach loop.
                while ((s = sr.ReadLine()) != null)
                {

                    //      result = await reader.ReadLineAsync();
                   // Form1.StringToParse.Add(s);
                    linecount++;
                }
            }

            return linecount;
           // Form1.TotalFileCounter = linecount;



        }


        public static void writeLinesToTextFile(string InputTextFile)
        {
            using (StreamReader sr = File.OpenText(InputTextFile))
            {
                string s = string.Empty;

                StringBuilder sb16 = new StringBuilder();
                StringBuilder sb17 = new StringBuilder();
                StringBuilder sb_morethan_17 = new StringBuilder();
                StringBuilder sb_less16 = new StringBuilder();

                //remember to ignore when blank, on the foreach loop.
                while ((s = sr.ReadLine()) != null)
                {
                    if (s.Count(x => x == '|') > 17)
                    {
                        sb_morethan_17.AppendLine(s);
                        Form1.pipe_morethan17++;
                    }
                    if (s.Count(x => x == '|') == 17)
                    {
                        sb17.AppendLine(s);
                        Form1.pipe_17++;
                    }

                    if (s.Count(x=>x== '|')==16)
                    {
                        sb16.AppendLine(s);
                        Form1.pipe_16++;
                    }

                    if (s.Count(x => x == '|') < 16)
                    {
                        sb_less16.AppendLine(s);
                        Form1.pipe_lessthan_16++;
                    }
                    //      result = await reader.ReadLineAsync();

                }
                File.AppendAllText(@"X:\group2_data\Group2_AllText\2019\pipes_morethan17.txt", sb_morethan_17.ToString());

                File.AppendAllText(@"X:\group2_data\Group2_AllText\2019\pipes_17.txt", sb17.ToString());

                File.AppendAllText(@"X:\group2_data\Group2_AllText\2019\pipes_16.txt", sb16.ToString());

                File.AppendAllText(@"X:\group2_data\Group2_AllText\2019\pipes_lessThan16.txt", sb_less16.ToString());
            }


        }


        #endregion

    }
}
