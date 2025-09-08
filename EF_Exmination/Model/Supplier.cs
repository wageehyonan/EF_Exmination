using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Model
{
    public class Supplier
    {
        public int Supplierid { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public virtual TapeDVD has {  get; set; }
    }
}
