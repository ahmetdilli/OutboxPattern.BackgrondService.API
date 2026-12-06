using Microsoft.EntityFrameworkCore;
using OutboxPattern.BackgrondService.API.Models;

namespace OutboxPattern.BackgrondService.API.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Order> GetOrders { get; set; }
        public DbSet<OrderOutbox> GetOrderOutboxes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(builder =>
            {
                builder.Property(p => p.ProductName).HasColumnType("varchar(50)");
                builder.Property(p => p.CustomerEmail).HasColumnType("varchar(150)");
                builder.Property(p => p.Price).HasColumnType("money");
            });
        }
    }
}
