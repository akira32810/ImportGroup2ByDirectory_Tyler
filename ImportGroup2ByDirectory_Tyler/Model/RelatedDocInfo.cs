using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Model
{
    class RelatedDocInfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RelatedDocNID { get; set; }

        public string RelatedDocNumber { get; set; }

        public DateTime LastUpdated { get; set; }

        public int DocID { get; set; }
        public string DocumentNumber { get; set; }



        [ForeignKey("DocID, DocumentNumber")]

        public virtual DocumentInfo DocInfo { get; set; }

        public RelatedDocInfo()
        {
            this.LastUpdated = DateTime.Now;
        }
    }
}
