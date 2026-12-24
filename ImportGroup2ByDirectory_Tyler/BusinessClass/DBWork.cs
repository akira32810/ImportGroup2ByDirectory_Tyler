using ImportGroup2ByDirectory_Tyler.Context;
using ImportGroup2ByDirectory_Tyler.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.BusinessClass
{
    class DBWork
    {
        public static void AddDataStr (string Inputstr)
        {
            var dbInfo = new ImportGroupTwoTylerContext();

            var tempDocumentNumber = string.Empty;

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

            tempDocumentNumber = Inputstr;

            string[] LineData = Inputstr.Split('|');

            var DocID = LineData[0].ToString();
            // var itemsFound = a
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
                mRawDocumentNumberData.RawDatastr = Inputstr;

                dbInfo.RawDocumentNumberDatas.Add(mRawDocumentNumberData);
                // dbInfo.GrantorCorps.Add(mymodel.GrantorCorps);

                dbInfo.SaveChanges();
            }

            Form1.FileParseCompleteCounter++;
        }
    }
}
