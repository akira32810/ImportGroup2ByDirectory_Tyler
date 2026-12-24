using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Model
{
    class RelatedBookInfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RelatedBookID { get; set; }

        public string RelatedBook { get; set; }

        public DateTime LastUpdated { get; set; }

        public int DocID { get; set; }
        public string DocumentNumber { get; set; }



        [ForeignKey("DocID, DocumentNumber")]

        public virtual DocumentInfo DocInfo { get; set; }

        public RelatedBookInfo()
        {
            this.LastUpdated = DateTime.Now;
        }
    }
}
