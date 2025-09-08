using EF_Exmination.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Configuration
{
    public class Rent_config:IEntityTypeConfiguration<Rent>
    {
        
public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Rent> R)
        {
            R.HasOne(e => e.RentedByMember)
                    .WithMany(r => r.Members_Rent)
                     .HasForeignKey(M => M.MemberID);
        }
    }
}
