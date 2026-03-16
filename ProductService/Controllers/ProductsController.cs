using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers {
  [Route("api/[controller]")]
  [ApiController]
  public class ProductsController : ControllerBase {
    private readonly ProductServiceContext _ctx;
    public ProductsController(ProductServiceContext ctx) { _ctx = ctx; }

    [HttpGet]
    public async Task<IEnumerable<Product>> Get() => await _ctx.Products.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> Get(int id) {
      var product = await _ctx.Products.FindAsync(id);
      if (product == null) return NotFound();
      return product;
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Post(Product p) {
      _ctx.Products.Add(p);
      await _ctx.SaveChangesAsync();
      return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Product p) {
      if (id != p.Id) return BadRequest();
      _ctx.Entry(p).State = EntityState.Modified;
      try {
        await _ctx.SaveChangesAsync();
      } catch (DbUpdateConcurrencyException) {
        if (!_ctx.Products.Any(e => e.Id == id)) return NotFound();
        else throw;
      }
      return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
      var product = await _ctx.Products.FindAsync(id);
      if (product == null) return NotFound();
      _ctx.Products.Remove(product);
      await _ctx.SaveChangesAsync();
      return NoContent();
    }
  }
}
