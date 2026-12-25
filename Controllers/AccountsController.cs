using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Configuration;
using WebBanAcc.Data;
using WebBanAcc.Models;

namespace WebBanAcc.Controllers
{
    public class AccountsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;
        private readonly Cloudinary _cloudinary;

        public AccountsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
            
            var account = new Account(
                _configuration["CloudinarySettings:CloudName"],
                _configuration["CloudinarySettings:ApiKey"],
                _configuration["CloudinarySettings:ApiSecret"]
            );
            _cloudinary = new Cloudinary(account);
        }

        // GET: Accounts
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "User");
            var applicationDbContext = _context.AccountProducts.Include(a => a.Category);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Accounts/Create
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "User");
            if (!_context.Categories.Any())
            {
                _context.Categories.Add(new Category { Name = "Game" });
                _context.Categories.Add(new Category { Name = "Phần mềm" });
                _context.SaveChanges();
            }

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Accounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Price,ImageUrl,ImageUpload,UsernameInfo,PasswordInfo,IsSold,CategoryId")] AccountProduct accountProduct)
        {
            if (!IsAdmin()) return Unauthorized();
            if (ModelState.IsValid)
            {
                if (accountProduct.ImageUpload != null && accountProduct.ImageUpload.Length > 0)
                {
                    using var stream = accountProduct.ImageUpload.OpenReadStream();
                    var uploadParams = new ImageUploadParams()
                    {
                        File = new FileDescription(accountProduct.ImageUpload.FileName, stream),
                        Folder = "shopacc"
                    };
                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                    accountProduct.ImageUrl = uploadResult.SecureUrl.ToString();
                }

                _context.Add(accountProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", accountProduct.CategoryId);
            return View(accountProduct);
        }

        // GET: Accounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "User");
            if (id == null) return NotFound();

            var accountProduct = await _context.AccountProducts.FindAsync(id);
            if (accountProduct == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", accountProduct.CategoryId);
            return View(accountProduct);
        }

        // POST: Accounts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Price,ImageUrl,ImageUpload,UsernameInfo,PasswordInfo,IsSold,CategoryId")] AccountProduct accountProduct)
        {
            if (!IsAdmin()) return Unauthorized();
            if (id != accountProduct.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (accountProduct.ImageUpload != null && accountProduct.ImageUpload.Length > 0)
                    {
                        using var stream = accountProduct.ImageUpload.OpenReadStream();
                        var uploadParams = new ImageUploadParams()
                        {
                            File = new FileDescription(accountProduct.ImageUpload.FileName, stream),
                            Folder = "shopacc"
                        };
                        var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                        accountProduct.ImageUrl = uploadResult.SecureUrl.ToString();
                    }

                    _context.Update(accountProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountProductExists(accountProduct.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", accountProduct.CategoryId);
            return View(accountProduct);
        }

        // GET: Accounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "User");
            if (id == null) return NotFound();

            var accountProduct = await _context.AccountProducts
                .Include(a => a.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (accountProduct == null) return NotFound();

            return View(accountProduct);
        }

        // POST: Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return Unauthorized();
            var accountProduct = await _context.AccountProducts.FindAsync(id);
            if (accountProduct != null)
            {
                _context.AccountProducts.Remove(accountProduct);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            return role == "Admin" || string.Equals(username, "SONADMIN", StringComparison.OrdinalIgnoreCase);
        }

        private bool AccountProductExists(int id)
        {
            return _context.AccountProducts.Any(e => e.Id == id);
        }
    }
}
