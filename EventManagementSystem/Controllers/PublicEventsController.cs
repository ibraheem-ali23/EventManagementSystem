using EventManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManagementSystem.Controllers
{
    public class PublicEventsController : Controller
    {
        private readonly AppDbContext _context;

        public PublicEventsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PublicEvents/Index
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .OrderBy(e => e.Date)
                .ToListAsync();

            return View(events);
        }

        // GET: PublicEvents/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            bool isRegistered = false;

            if (userId != null && userId != 0)
            {
                isRegistered = await _context.Registrations
                    .AnyAsync(r => r.UserId == userId && r.EventId == id);
            }

            ViewBag.IsRegistered = isRegistered;
            ViewBag.IsLoggedIn = userId != null && userId != 0;

            return View(ev);
        }
    }
}
