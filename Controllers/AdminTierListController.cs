using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanAcc.Data;
using WebBanAcc.Models;
using System.Threading.Tasks;
using System.Linq;

namespace WebBanAcc.Controllers
{
    public class AdminTierListController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminTierListController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("Username");
            return role == "Admin" || string.Equals(username, "SONADMIN", System.StringComparison.OrdinalIgnoreCase);
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var characters = await _context.GameCharacters.Include(c => c.Tier).ToListAsync();
            var tiers = await _context.Tiers.ToListAsync();
            ViewBag.Tiers = tiers;
            return View(characters);
        }

        public async Task<IActionResult> ManageTiers()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            var tiers = await _context.Tiers.ToListAsync();
            return View(tiers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTier(Tier tier)
        {
            if (!IsAdmin()) return Unauthorized();
            _context.Tiers.Add(tier);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageTiers));
        }

        public async Task<IActionResult> AddCharacter()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            ViewBag.Tiers = await _context.Tiers.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCharacter(GameCharacter character)
        {
            if (!IsAdmin()) return Unauthorized();
            _context.GameCharacters.Add(character);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteCharacter(int id)
        {
            if (!IsAdmin()) return Unauthorized();
            var character = await _context.GameCharacters.FindAsync(id);
            if (character != null)
            {
                _context.GameCharacters.Remove(character);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCharacters()
        {
            var characters = await _context.GameCharacters
                .Select(c => new { c.Id, c.Name, c.IconUrl, c.ImageUrl, c.Rarity, c.Element, c.Path })
                .ToListAsync();
            return Json(characters);
        }
    }
}
