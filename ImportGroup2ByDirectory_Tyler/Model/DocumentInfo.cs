using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportGroup2ByDirectory_Tyler.Model
{
    class DocumentInfo
    {
        [Key, Column(Order =1)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DocID { get; set; }

        [Key, Column(Order =2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string DocumentNumber { get; set; }

        public DateTime RecordingDate_Time { get; set; }
        public int Pages { get; set; }

        public string DocumentType { get; set; }

        public string BookPage { get; set; }

        /*
         Consideration/SaleAmt 	(format = $999.99, no set limit of characters)
DeedDocTax 		(format = $999.99, no set limit of characters)
Obligation/Mortgage Amt (format = $999.99, no set limit of characters)
MortgageDocTax 		(format = $999.99, no set limit of characters)
IntangibleTax 		(format = $999.99, no set limit of characters)

             */
        public decimal ConsiderationSaleAmnt { get; set; }

        public decimal DeedDocTax { get; set; }
        public decimal MortgageAmnt { get; set; }

        public decimal MortageDocTax { get; set; }
        public decimal IntangibleTax { get; set; }

        //new or imported to group 0 yet, unredacted. Once transfer to group 0, put this to group 1. or been fix or purge when flag is greater than 1 
        public int flag { get; set; }
        public DateTime LastUpdated { get; set; }

        public DocumentInfo()
        {
            this.LastUpdated = DateTime.Now;
            //if id doesn't exist, set flag 0;
            this.flag = 0;
        }

    }
}
