using EF_Exmination.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Configuration
{
    public class Tape_Config : IEntityTypeConfiguration<TapeDVD>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TapeDVD> TP)
        {
            TP.HasKey(e => e.CopyID);
            TP.HasOne(e => e.Record_tape)
               .WithOne(r => r.RecordedByTaps)
                .HasForeignKey<TapeDVD>(r => r.CopyID);


        }
    }
}
