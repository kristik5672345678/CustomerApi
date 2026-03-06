using Dongauzer.Models;
using Microsoft.EntityFrameworkCore;

namespace Dongauzer.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<AppUser> Users { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }
    }
}