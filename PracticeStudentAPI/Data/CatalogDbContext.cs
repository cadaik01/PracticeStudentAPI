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
    }
}
