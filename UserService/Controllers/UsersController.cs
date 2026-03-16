using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Models;

namespace UserService.Controllers {
  [Route("api/[controller]")]
  [ApiController]
  public class UsersController : ControllerBase {
    private readonly UserServiceContext _ctx;
    public UsersController(UserServiceContext ctx) { _ctx = ctx; }

    [HttpGet]
    public async Task<IEnumerable<User>> Get() => await _ctx.Users.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> Get(int id) {
      var user = await _ctx.Users.FindAsync(id);
      if (user == null) return NotFound();
      return user;
    }

    [HttpPost]
    public async Task<ActionResult<User>> Post(User u) {
      _ctx.Users.Add(u);
      await _ctx.SaveChangesAsync();
      return CreatedAtAction(nameof(Get), new { id = u.Id }, u);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, User u) {
      if (id != u.Id) return BadRequest();
      _ctx.Entry(u).State = EntityState.Modified;
      try {
        await _ctx.SaveChangesAsync();
      } catch (DbUpdateConcurrencyException) {
        if (!_ctx.Users.Any(e => e.Id == id)) return NotFound();
        else throw;
      }
      return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
      var user = await _ctx.Users.FindAsync(id);
      if (user == null) return NotFound();
      _ctx.Users.Remove(user);
      await _ctx.SaveChangesAsync();
      return NoContent();
    }
  }
}
