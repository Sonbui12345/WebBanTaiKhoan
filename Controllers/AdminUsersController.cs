using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanAcc.Data;
using WebBanAcc.Models;

namespace WebBanAcc.Controllers
{
    public class AdminUsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminUsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AdminUsers
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            if (role != "Admin" && username != "SONADMIN")
            {
                return RedirectToAction("Index", "Home");
            }

            // Seed a dummy user if empty for testing the UI
            if (!_context.Users.Any())
            {
                _context.Users.Add(new AppUser { Username = "HackerBoy99", Email = "hacker@test.com", PasswordHash = "123", Role = "Customer", IsBanned = false });
                _context.Users.Add(new AppUser { Username = "NormalUser", Email = "user@test.com", PasswordHash = "123", Role = "Customer", IsBanned = false });
                await _context.SaveChangesAsync();
            }

            return View(await _context.Users.ToListAsync());
        }

        // POST: AdminUsers/ToggleBan/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleBan(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            if (role != "Admin" && username != "SONADMIN")
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsBanned = !user.IsBanned; // Toggle ban status
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
