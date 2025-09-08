using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Model
{
    public class Member
    {
        public int Memberid {  get; set; }  
        public string Name { get; set; }
        public string Address { get; set; }

        public virtual ICollection<Rent> Members_Rent { get; set; } = new HashSet<Rent>();
    }
}
