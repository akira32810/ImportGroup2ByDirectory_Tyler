using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Model
{
    class MainViewModel
    {
        public DocumentInfo DocInfo { get; set; }

        public List<CaseInfo> CaseInfos { get; set; }
        public List<Grantee> Grantees { get; set; }
        public List<GranteeCorp> GranteeCorps { get; set; }
        public List<Grantor> Grantors { get; set; }
        public List<GrantorCorp> GrantorCorps { get; set; }
        public List<LegalInfo> LegalInfos { get; set; }
        public List<RelatedDocInfo> RelatedDocInfos { get; set; }
        public List<RelatedBookInfo> RelatedBookInfos { get; set; }

        public RawDocumentNumberData RawDocumentNumber { get; set; }


    }
}
