using AutoParts.Models;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace AutoParts.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AutoPartsDb")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<AppDbContext>());
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<CarPart> CarParts { get; set; }
    }
}
