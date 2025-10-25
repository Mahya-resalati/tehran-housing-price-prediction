using Advertisements.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Advertisements.Web.Models.Contexts
{
    public class DatabaseContext:DbContext
    {
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<Location> Locations { get; set; }

        public DatabaseContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // تنظیمات اولیه و رابطه‌های میان جداول
            modelBuilder.Entity<Location>()
                .HasMany(l => l.Advertisements)
                .WithOne(a => a.Location)
                .HasForeignKey(a => a.LocationId);

            // درج مقادیر پیش‌فرض برای جدول Location
            modelBuilder.Entity<Location>().HasData(
                new Location { Id = 1, Name = "جردن" },
                new Location { Id = 2, Name = "جیحون" }
            );
        }

       
    }
}
