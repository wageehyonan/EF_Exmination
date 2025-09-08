using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Model
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public decimal Rating {  get; set; }

        
        public virtual TapeDVD has_tape { get; set; }

       
    }
}
