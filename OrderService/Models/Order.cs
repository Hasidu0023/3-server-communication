using System.ComponentModel.DataAnnotations;

namespace OrderService.Models {
  public class Order {
    [Key] public int Id { get; set; }
    [Required] public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = new();
  }

  public class OrderItem {
    [Key] public int Id { get; set; }
    [Required] public int ProductId { get; set; }
    [Required] public int Quantity { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
  }
}
