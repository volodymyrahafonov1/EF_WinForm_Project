using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ_2_NET
{
    internal class WeaponContext : DbContext
    {
        public DbSet<Weapon> Weapons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Weapons;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Weapon>().HasData(
                new Weapon { WeaponID = 1, WeaponName = "AK-74M", WeaponCaliber = "5.45" },
                new Weapon { WeaponID = 2, WeaponName = "AR-15", WeaponCaliber = "5.56 NATO" },
                new Weapon { WeaponID = 3, WeaponName = "Glock 26", WeaponCaliber = "9X19 Luger" }
                );
        }
    }
}
