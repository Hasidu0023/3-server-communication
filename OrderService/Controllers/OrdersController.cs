using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using System.Text.Json;

namespace OrderService.Controllers {
  public class CreateOrderDto {
    public int UserId { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
  }
  public class OrderItemDto {
    public int ProductId { get; set; }
    public int Quantity { get; set; }
  }
  public class UserDto {
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
  }

  [Route("api/[controller]")]
  [ApiController]
  public class OrdersController : ControllerBase {
    private readonly OrderServiceContext _ctx;
    private readonly IHttpClientFactory _httpFactory;
    public OrdersController(OrderServiceContext ctx, IHttpClientFactory httpFactory) {
      _ctx = ctx;
      _httpFactory = httpFactory;
    }

    [HttpGet]
    public async Task<IEnumerable<Order>> Get() => await _ctx.Orders.Include(o => o.Items).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> Get(int id) {
      var order = await _ctx.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
      if (order == null) return NotFound();
      return order;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(CreateOrderDto dto) {
      var client = _httpFactory.CreateClient("users");
      var resp = await client.GetAsync($"/api/Users/{dto.UserId}");
      if (!resp.IsSuccessStatusCode) return BadRequest("User not found");
      var userJson = await resp.Content.ReadAsStringAsync();
      var user = JsonSerializer.Deserialize<UserDto>(userJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
      if (user == null) return BadRequest("User not found");
      var order = new Order {
        UserId = dto.UserId,
        Items = dto.Items.Select(i => new OrderItem { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
      };
      _ctx.Orders.Add(order);
      await _ctx.SaveChangesAsync();
      return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
      var order = await _ctx.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
      if (order == null) return NotFound();
      _ctx.Orders.Remove(order);
      await _ctx.SaveChangesAsync();
      return NoContent();
    }
  }
}
