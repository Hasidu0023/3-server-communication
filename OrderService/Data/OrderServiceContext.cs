using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data {
  public class OrderServiceContext : DbContext {
    public OrderServiceContext(DbContextOptions<OrderServiceContext> opts) : base(opts) {}
    public DbSet<Order> Orders { get; set; } = default!;
    public DbSet<OrderItem> OrderItems { get; set; } = default!;
    protected override void OnModelCreating(ModelBuilder modelBuilder) {
      modelBuilder.Entity<Order>()
        .HasMany(o => o.Items)
        .WithOne(i => i.Order!)
        .HasForeignKey(i => i.OrderId);
    }
  }
}
