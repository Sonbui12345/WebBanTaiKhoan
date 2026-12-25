using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanAcc.Data;
using WebBanAcc.Models;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

using WebBanAcc.Services;

namespace WebBanAcc.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IEmailSender _emailSender;

        public UserController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment, IEmailSender emailSender)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
            _emailSender = emailSender;
        }

        // GET: User/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: User/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(AppUser user, string confirmPassword, bool isRobot)
        {
            if (!isRobot)
            {
                ModelState.AddModelError("", "Vui lòng xác nhận bạn không phải là người máy");
            }

            if (user.PasswordHash != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không khớp");
            }

            if (ModelState.IsValid)
            {
                if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
                    return View(user);
                }

                user.PasswordHash = HashPassword(user.PasswordHash);
                user.CreatedAt = DateTime.Now;
                user.Role = "Customer";

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // GET: User/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: User/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, bool isRobot)
        {
            if (!isRobot)
            {
                ModelState.AddModelError("", "Vui lòng xác nhận bạn không phải là người máy");
                return View();
            }

            var hashedPassword = HashPassword(password);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hashedPassword);

            if (user != null)
            {
                if (user.IsBanned)
                {
                    ModelState.AddModelError("", "Tài khoản của bạn đã bị khóa");
                    return View();
                }

                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role);
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("AvatarUrl", user.AvatarUrl ?? "");

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không chính xác");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> TopupHistory()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var requests = await _context.TopupRequests
                .Where(r => r.UserId == userId.Value)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string fullName, IFormFile avatarFile, IFormFile coverFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.FullName = fullName;

                // Xử lý upload Avatar
                if (avatarFile != null && avatarFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "profiles");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + avatarFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await avatarFile.CopyToAsync(fileStream);
                    }
                    user.AvatarUrl = "/uploads/profiles/" + uniqueFileName;
                    HttpContext.Session.SetString("AvatarUrl", user.AvatarUrl);
                }

                // Xử lý upload Cover
                if (coverFile != null && coverFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "profiles");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + coverFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await coverFile.CopyToAsync(fileStream);
                    }
                    user.CoverUrl = "/uploads/profiles/" + uniqueFileName;
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Cập nhật thông tin thành công!" });
            }

            return Json(new { success = false, message = "Không tìm thấy người dùng." });
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }

        // GET: User/ForgotPassword
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: User/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Vui lòng nhập địa chỉ email");
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                // Vẫn báo thành công để tránh hacker dò email
                ViewBag.Message = "Nếu email hợp lệ, hệ thống sẽ gửi liên kết khôi phục mật khẩu.";
                return View();
            }

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            token = token.Replace("+", "-").Replace("/", "_").Replace("=", "");

            user.ResetToken = token;
            user.ResetTokenExpiry = DateTime.Now.AddHours(1);
            await _context.SaveChangesAsync();

            var resetLink = Url.Action("ResetPassword", "User", new { token = token }, Request.Scheme);

            var subject = "Khôi phục mật khẩu - ShopSuiBon";
            var body = $@"
                <h3>Yêu cầu khôi phục mật khẩu</h3>
                <p>Xin chào {user.FullName},</p>
                <p>Bạn đã yêu cầu khôi phục mật khẩu tại ShopSuiBon. Vui lòng click vào đường dẫn bên dưới để đặt lại mật khẩu:</p>
                <p><a href='{resetLink}' style='padding: 10px 20px; background: #2563eb; color: #fff; text-decoration: none; border-radius: 5px; display: inline-block;'>Đặt lại mật khẩu</a></p>
                <p>Hoặc copy link này dán vào trình duyệt: {resetLink}</p>
                <p>Đường link này chỉ có hiệu lực trong vòng 1 giờ.</p>
                <p>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này.</p>
            ";

            await _emailSender.SendEmailAsync(user.Email, subject, body);

            ViewBag.Message = "Nếu email hợp lệ, hệ thống sẽ gửi liên kết khôi phục mật khẩu.";
            return View();
        }

        // GET: User/ResetPassword
        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token)) return RedirectToAction("Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Đường dẫn không hợp lệ hoặc đã hết hạn!";
                return RedirectToAction("Login");
            }

            ViewBag.Token = token;
            return View();
        }

        // POST: User/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string token, string newPassword, string confirmPassword)
        {
            ViewBag.Token = token;

            if (string.IsNullOrEmpty(newPassword) || newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu không khớp hoặc bị bỏ trống!");
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Đường dẫn không hợp lệ hoặc đã hết hạn!";
                return RedirectToAction("Login");
            }

            user.PasswordHash = HashPassword(newPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
            return RedirectToAction("Login");
        }
    }
}
