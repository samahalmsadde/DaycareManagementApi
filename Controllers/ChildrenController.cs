using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DaycareManagementApi.Data;
using DaycareManagementApi.Models;

namespace DaycareManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChildrenController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChildrenController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Child>>> GetChildren()
        {
            return await _context.Children.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Child>> GetChild(int id)
        {
            var child = await _context.Children.FindAsync(id);

            if (child == null)
                return NotFound();

            return child;
        }

        [HttpPost]
        public async Task<ActionResult<Child>> CreateChild(Child child)
        {
            _context.Children.Add(child);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetChild), new { id = child.ChildId }, child);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChild(int id, Child child)
        {
            if (id != child.ChildId)
                return BadRequest();

            _context.Entry(child).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChild(int id)
        {
            var child = await _context.Children.FindAsync(id);

            if (child == null)
                return NotFound();

            _context.Children.Remove(child);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}