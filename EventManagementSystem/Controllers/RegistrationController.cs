using EventManagementSystem.Data;
using EventManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManagementSystem.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly AppDbContext _context;

        public RegistrationController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsLoggedIn(out int userId)
        {
            var id = HttpContext.Session.GetInt32("UserId");
            userId = id ?? 0;
            return id != null && id != 0;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        // POST: Registration/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventId)
        {
            if (!IsLoggedIn(out int userId))
            {
                TempData["Error"] = "Please login to register for events.";
                return RedirectToAction("Login", "Account");
            }

            // Check if event exists
            var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
            if (!eventExists)
            {
                TempData["Error"] = "Event not found.";
                return RedirectToAction("Index", "PublicEvents");
            }

            // Prevent duplicate registration
            var alreadyRegistered = await _context.Registrations
                .AnyAsync(r => r.UserId == userId && r.EventId == eventId);

            if (alreadyRegistered)
            {
                TempData["Warning"] = "You are already registered for this event.";
                return RedirectToAction("Details", "PublicEvents", new { id = eventId });
            }

            var registration = new Registration
            {
                UserId = userId,
                EventId = eventId,
                RegisteredAt = DateTime.Now
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Successfully registered for the event!";
            return RedirectToAction("MyEvents");
        }

        // GET: Registration/MyEvents
        public async Task<IActionResult> MyEvents()
        {
            if (!IsLoggedIn(out int userId))
                return RedirectToAction("Login", "Account");

            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RegisteredAt)
                .ToListAsync();

            return View(registrations);
        }

        // POST: Registration/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!IsLoggedIn(out int userId))
                return RedirectToAction("Login", "Account");

            var registration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (registration == null)
            {
                TempData["Error"] = "Registration not found.";
                return RedirectToAction("MyEvents");
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Registration cancelled successfully.";
            return RedirectToAction("MyEvents");
        }

        // GET: Registration/AdminIndex (Admin sees all registrations)
        public async Task<IActionResult> AdminIndex()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var registrations = await _context.Registrations
                .Include(r => r.User)
                .Include(r => r.Event)
                .OrderByDescending(r => r.RegisteredAt)
                .ToListAsync();

            return View(registrations);
        }

        // POST: Registration/AdminDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminDelete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var registration = await _context.Registrations.FindAsync(id);
            if (registration != null)
            {
                _context.Registrations.Remove(registration);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Registration removed.";
            }

            return RedirectToAction("AdminIndex");
        }
    }
}
