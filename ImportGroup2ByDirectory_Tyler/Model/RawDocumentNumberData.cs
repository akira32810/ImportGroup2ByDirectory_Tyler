using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Model
{
    //this table is to compare if a string of the particular document have change, if it does, make the update and flag it accordingly to the last flag. Ignoring all the spaces
    class RawDocumentNumberData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RawDataChangeID { get; set; }

       


        public string RawDatastr { get; set; }

        public DateTime LastUpdated { get; set; }

        public int DocID { get; set; }
        public string DocumentNumber { get; set; }



        [ForeignKey("DocID, DocumentNumber")]

        public virtual DocumentInfo DocInfo { get; set; }

        public RawDocumentNumberData()
        {
            this.LastUpdated = DateTime.Now;
        }

    }
}
