using ImportGroup2ByDirectory_Tyler.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Context
{
    class ImportGroupTwoTylerContext: DbContext
    {
        public DbSet<DocumentInfo> DocumentInfos { get; set; }

        public DbSet<Grantor> Grantors { get; set; }

        public DbSet<Grantee> Grantees { get; set; }
        public DbSet<GrantorCorp> GrantorCorps { get; set; }
        public DbSet<GranteeCorp> GranteeCorps { get; set; }

        public DbSet<LegalInfo> LegalInfos { get; set; }
        public DbSet<CaseInfo> CaseInfos { get; set; }
        public DbSet<RelatedDocInfo> RelatedDocInfos { get; set; }
        public DbSet<RelatedBookInfo> RelatedBookInfos { get; set; }
        public DbSet<RawDocumentNumberData> RawDocumentNumberDatas { get; set; }

    }
}
