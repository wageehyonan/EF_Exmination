using EF_Exmination.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Configuration
{
    public class Member_Config : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> M)
        {
           
        }
    }
}
