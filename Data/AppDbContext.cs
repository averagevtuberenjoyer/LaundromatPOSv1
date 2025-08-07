
using Microsoft.EntityFrameworkCore;
using LaundromatPOS.Models; // Adjust to your actual Models namespace

namespace LaundromatPOS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Add other DbSets here as needed (e.g., Users, Products, Orders, etc.)

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>().ToTable("transactions");
            modelBuilder.Entity<Service>().ToTable("services");

            // optional: configure keys, relationships, etc.
        }

    }
}