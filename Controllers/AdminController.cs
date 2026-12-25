using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanAcc.Data;
using WebBanAcc.Models;

namespace WebBanAcc.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Kiểm tra quyền Admin (Không phân biệt chữ hoa chữ thường)
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            if (role != "Admin" && !string.Equals(username, "SONADMIN", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.TotalAccounts = await _context.AccountProducts.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalTopups = await _context.TopupRequests.CountAsync();
            ViewBag.PendingTopups = await _context.TopupRequests.CountAsync(r => r.Status == "Pending");

            return View();
        }

        public async Task<IActionResult> Inbox()
        {
            // Kiểm tra quyền Admin (Không phân biệt chữ hoa chữ thường)
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            if (role != "Admin" && !string.Equals(username, "SONADMIN", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Home");
            }

            var requests = await _context.TopupRequests
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            // Kiểm tra quyền Admin (Không phân biệt chữ hoa chữ thường)
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            if (role != "Admin" && !string.Equals(username, "SONADMIN", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Lỗi bảo mật: Bạn không có quyền duyệt đơn!" });
            }

            var request = await _context.TopupRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Inbox));
        }
    }
}
