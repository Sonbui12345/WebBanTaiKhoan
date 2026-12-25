using Microsoft.AspNetCore.Mvc;
using WebBanAcc.Data;
using WebBanAcc.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace WebBanAcc.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var cart = GetCartItems();
            var accountIds = cart.Select(c => c.AccountId).ToList();
            var products = await _context.AccountProducts
                .Include(a => a.Category)
                .Where(a => accountIds.Contains(a.Id))
                .ToListAsync();

            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _context.AccountProducts.FindAsync(id);
            if (product == null || product.IsSold)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại hoặc đã bán" });
            }

            var cart = GetCartItems();
            if (!cart.Any(c => c.AccountId == id))
            {
                cart.Add(new CartItem { AccountId = id });
                SaveCartItems(cart);
            }

            return Json(new { success = true, count = cart.Count });
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.AccountId == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }

        private List<CartItem> GetCartItems()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCartItems(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }
    }

    public class CartItem
    {
        public int AccountId { get; set; }
    }
}
