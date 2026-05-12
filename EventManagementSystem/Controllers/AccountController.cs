using EventManagementSystem.Data;
using EventManagementSystem.Models;
using EventManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        // Fixed admin credentials
        private const string AdminEmail = "admin@test.com";
        private const string AdminPassword = "123456";

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check admin login
            if (model.Email == AdminEmail && model.Password == AdminPassword)
            {
                HttpContext.Session.SetString("UserEmail", AdminEmail);
                HttpContext.Session.SetString("UserName", "Admin");
                HttpContext.Session.SetString("IsAdmin", "true");
                HttpContext.Session.SetInt32("UserId", 0);
                return RedirectToAction("Index", "Event");
            }

            // Check regular user
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetString("IsAdmin", "false");
                HttpContext.Session.SetInt32("UserId", user.Id);
                return RedirectToAction("Index", "PublicEvents");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check if email already exists
            var existingUser = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (existingUser)
            {
                ModelState.AddModelError("Email", "An account with this email already exists.");
                return View(model);
            }

            // Prevent registering with admin email
            if (model.Email == AdminEmail)
            {
                ModelState.AddModelError("Email", "This email is not allowed.");
                return View(model);
            }

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password = model.Password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Account created successfully! Please login.";
            return RedirectToAction("Login");
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
                return RedirectToAction("Login");

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        // POST: Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(User model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId == 0)
                return RedirectToAction("Login");

            // Remove password validation for profile update
            ModelState.Remove("Password");
            ModelState.Remove("Registrations");

            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return RedirectToAction("Login");

            // Check email uniqueness
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == model.Email && u.Id != userId);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "Email already in use by another account.");
                return View(model);
            }

            user.Name = model.Name;
            user.Email = model.Email;

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);

            TempData["Success"] = "Profile updated successfully!";
            return View(user);
        }
    }
}
