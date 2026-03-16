using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data {
  public class ProductServiceContext : DbContext {
    public ProductServiceContext(DbContextOptions<ProductServiceContext> opts) : base(opts) {}
    public DbSet<Product> Products { get; set; } = default!;
  }
}
