using EF_Exmination.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.Configuration
{
    public class Movie_Config : IEntityTypeConfiguration<Movie>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Movie> M)
        {
            M.HasOne(e => e.has_tape)
                .WithOne(r => r.taped)
                .HasForeignKey<TapeDVD>(e => e.MovieiD);

        }
    }
}
