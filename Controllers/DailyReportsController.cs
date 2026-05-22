using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DaycareManagementApi.Data;
using DaycareManagementApi.Models;

namespace DaycareManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DailyReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DailyReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DailyReport>>> GetDailyReports()
        {
            return await _context.DailyReports.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<DailyReport>> CreateDailyReport(DailyReport report)
        {
            _context.DailyReports.Add(report);
            await _context.SaveChangesAsync();

            return Ok(report);
        }
    }
}