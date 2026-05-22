using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DaycareManagementApi.Data;
using DaycareManagementApi.Models;

namespace DaycareManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EducatorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EducatorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Educator>>> GetEducators()
        {
            return await _context.Educators.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Educator>> CreateEducator(Educator educator)
        {
            _context.Educators.Add(educator);
            await _context.SaveChangesAsync();

            return Ok(educator);
        }
    }
}