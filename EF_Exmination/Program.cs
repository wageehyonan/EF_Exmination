using EF_Exmination.context;
using EF_Exmination.Model;

namespace EF_Exmination
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using LibraryMovie_Context context = new LibraryMovie_Context();
            //----------- Members----------
            Member members = new Member()
            {
                Name="ahmed",
                Address="40 ahmed fakhry",
            
            };

            //context.Add(members);
           
            //--------------- Movies ------------------
            Movie movies = new Movie()
            {
                Title="happy Dreams",
                Rating=20,
            };

            //context.Add(movies);

            //-------- supplier -------
            Supplier suppliers = new Supplier()

            {
                SupplierName="Shreef arafa",
                SupplierAddress="Naser City",

            };
            // context.Add(suppliers);
            //-------------- Tape Dvd-----------XXX
            TapeDVD taps = new TapeDVD()
            {
                PurchasedPrice = 20,
                PurchashedPrice=DateTime.Now,
                MovieiD=1,
                SupplierID=1,
                CopyID=1,
                };
            context.Add(taps);
            context.SaveChanges();


            //----------------rent --------------
            Rent rents = new Rent()
            {
                RentedDate = DateTime.Now,
                ReturnDate = DateTime.Now,
                Charge = 50,
                MemberID=1,
                CopyID=1,
            };
         //   context.Add(rents);
             context.SaveChanges();





        }
    }
}
