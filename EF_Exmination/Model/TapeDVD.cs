using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Model
{
    public class TapeDVD
    {
        public int CopyID { get; set; }
        public decimal PurchasedPrice { get; set; }
        public DateTime PurchashedPrice { get; set; }
        //Foriegn-------------
        [ForeignKey(nameof(taped))]
        public int MovieiD { get; set; }

        [ForeignKey(nameof(supplied))]
        public int SupplierID { get; set; }
        //--------------
       
        public virtual Movie taped { get; set; }

        public virtual Supplier supplied { get; set; }

        public virtual Rent Record_tape { get; set; }
    }
}
