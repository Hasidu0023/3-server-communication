using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data {
  public class UserServiceContext : DbContext {
    public UserServiceContext(DbContextOptions<UserServiceContext> opts) : base(opts) {}
    public DbSet<User> Users { get; set; } = default!;
  }
}
