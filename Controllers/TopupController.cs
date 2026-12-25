using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using WebBanAcc.Data;
using WebBanAcc.Models;
using System.Threading.Tasks;

namespace WebBanAcc.Controllers
{
    public class TopupController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TopupController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitRequest(TopupRequest request)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thực hiện nạp game!" });
            }

            request.UserId = userId.Value;
            request.CreatedAt = DateTime.Now;
            request.Status = "Pending";

            if (ModelState.IsValid)
            {
                _context.TopupRequests.Add(request);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Gửi yêu cầu nạp thành công! Vui lòng đợi Shop xử lý." });
            }

            return Json(new { success = false, message = "Thông tin không hợp lệ, vui lòng kiểm tra lại." });
        }

        // Admin Inbox
        public async Task<IActionResult> Inbox()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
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
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin") return Unauthorized();

            var request = await _context.TopupRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = status;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Inbox");
        }
    }
}
