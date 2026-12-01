using Microsoft.EntityFrameworkCore;
using PracticeStudentAPI.Models;

namespace PracticeStudentAPI.Data
{
    public class CatalogDbContext: DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
        {
        }
        //Dbset này sẽ là product table
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample data (Id must be set explicitly for HasData)
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop Dell Inspiron", Price = 15000000, Stock = 10 },
                new Product { Id = 2, Name = "Chuot Logitech M331", Price = 350000, Stock = 50 },
                new Product { Id = 3, Name = "Ban phim co Keychron K2", Price = 2100000, Stock = 20 },
                new Product { Id = 4, Name = "Man hinh LG 24 inch", Price = 3500000, Stock = 15 },
                new Product { Id = 5, Name = "Tai nghe Sony WH-1000XM5", Price = 8000000, Stock = 8 }
            );
        }
    }
}
