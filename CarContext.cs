using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3
{
    public enum CarMake
    {
        Toyota,
        Honda,
        Ford,
        Chevrolet,
        Nissan,
        BMW,
        Mercedes,
        Audi,
        Volkswagen,
        Hyundai,
        Kia,
        Subaru,
        Mazda,
        Lexus,
        Jeep,
        Dodge,
        Ram,
        GMC,
        Tesla,
        Volvo
    }
    public static class Data
    {
        public static CarContext context;
    }
    public class CarContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "data source=DESKTOP\\MSSQLSERVER01;initial catalog=CarDatabase;integrated security=True;encrypt=False;trustservercertificate=True;MultipleActiveResultSets=True");
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>()
                        .Property(c => c.Make)
                        .HasConversion<string>();

            modelBuilder.Entity<Car>().HasData(
                new Car { Id = 1, VIN = "VINT4P3", Make = CarMake.Tesla, Model = "Model 3", Year = 2025, Price = 48000 }

                );
        }
    }
}
