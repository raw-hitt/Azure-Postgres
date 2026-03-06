using AzurePG.Models;
using Microsoft.EntityFrameworkCore;

namespace AzurePG
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql(
                "your con string");
    }
}
