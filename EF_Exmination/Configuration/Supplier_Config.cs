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
    public class Supplier_Config : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> S)
        {
            S.HasOne(e => e.has)
                .WithOne(e => e.supplied)
                .HasForeignKey<TapeDVD>(d => d.SupplierID);

                
        }
    }
}
