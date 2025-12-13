using Microsoft.EntityFrameworkCore;
using StockFlowAPI.Domain.Entities;
using System.Reflection;

namespace StockFlowAPI.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderedItem> OrderedItems => Set<OrderedItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                Assembly.GetExecutingAssembly()
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
