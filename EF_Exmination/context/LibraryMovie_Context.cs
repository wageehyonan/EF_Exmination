using EF_Exmination.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF_Exmination.context
{
    public class LibraryMovie_Context:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Movie_Library;Trusted_Connection=true;TrustServerCertificate=true;").UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        DbSet<Member> members ;
        DbSet<Movie> movies ;
        DbSet<Rent>rents ;
        DbSet<TapeDVD> taps_dvd;
        DbSet<Supplier> suppliers ;


    }
}
