using Microsoft.EntityFrameworkCore;
using StockManagAPI.Models;

namespace StockManagAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<StockEntry> StockEntries { get; set; }
        public DbSet<StockExit> StockExit { get; set; }
    }
}
