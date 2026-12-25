using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanAcc.Data;
using System.Threading.Tasks;
using System.Linq;

namespace WebBanAcc.Controllers
{
    public class TierListController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TierListController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tiers = await _context.Tiers
                .Include(t => t.Characters)
                .OrderBy(t => t.Name) // You might want a specific order
                .ToListAsync();
            return View(tiers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var character = await _context.GameCharacters
                .Include(c => c.Tier)
                .FirstOrDefaultAsync(c => c.Id == id);
            
            if (character == null) return NotFound();
            
            return View(character);
        }
    }
}
