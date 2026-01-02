using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ_2_NET
{
    internal class CustomersContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=CustomersShootingRange;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerID = 1, CustomerName = "John", FavoriteWeaponID = 1, LocationID = 1, NumberOfSessions = 5},
                new Customer { CustomerID = 2, CustomerName = "Eugene", FavoriteWeaponID = 3, LocationID = 1, NumberOfSessions = 3 },
                new Customer { CustomerID = 3, CustomerName = "Alexandr", FavoriteWeaponID = 1, LocationID = 2, NumberOfSessions = 10 },
                new Customer { CustomerID = 4, CustomerName = "Danylo", FavoriteWeaponID = 1, LocationID = 1, NumberOfSessions = 14 },
                new Customer { CustomerID = 5, CustomerName = "Igor", FavoriteWeaponID = 2, LocationID = 1, NumberOfSessions = 1 }
                );
        }
    }
}
