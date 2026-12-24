using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Model
{
    class Grantor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GrantorID { get; set; }

        public string GrantorName { get; set; }
       
        public DateTime LastUpdated { get; set; }
        

       public int DocID { get; set; }
        public string DocumentNumber { get; set; }



        [ForeignKey("DocID, DocumentNumber")]
        public virtual DocumentInfo DocInfo { get; set; }

        public Grantor()
        {
            this.LastUpdated = DateTime.Now;
        }

    }
}
