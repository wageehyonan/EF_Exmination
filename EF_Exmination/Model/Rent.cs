using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Model
{
    public class Rent
    {
        public int RentID { get; set; }
        public DateTime RentedDate { get; set; }
        public DateTime ReturnDate  { get; set; }
        public decimal Charge { get; set; }
        /////Forignkey-----------------
        [ForeignKey(nameof(RentedByMember))]
        public int MemberID { get; set; }

        [ForeignKey(nameof(RecordedByTaps))]
        public int CopyID { get; set; }
        //---------------------------

        public virtual Member RentedByMember { get; set; }

        public virtual TapeDVD RecordedByTaps { get; set; }

    }
}
