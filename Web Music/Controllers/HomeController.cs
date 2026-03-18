using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Music.Models;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Web_Music.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. TRANG CHỦ & LỌC THỂ LOẠI
        public async Task<IActionResult> Index(string? genre)
        {
            var query = _context.MusicEvents.AsQueryable();
            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(x => x.Category.ToLower() == genre.ToLower());
            }
            var musicEvents = await query.ToListAsync();
            ViewBag.CurrentGenre = genre;
            return View(musicEvents);
        }

        // 2. LOGIC THÊM VÀO GIỎ (Dùng chung)
        private void AddToCartLogic(int id)
        {
            var musicEvent = _context.MusicEvents.Find(id);
            if (musicEvent == null) return;

            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.MusicEventId == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MusicEventId = id,
                    Name = musicEvent.Name ?? "Sự kiện không tên",
                    Price = musicEvent.Price,
                    ImageUrl = musicEvent.ImageUrl ?? "",
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCartToSession(cart);
        }

        // 3. NÚT THÊM VÀO GIỎ -> Chuyển đến trang Cart
        public IActionResult AddToCart(int id)
        {
            AddToCartLogic(id);
            return RedirectToAction("Cart");
        }

        // 4. NÚT MUA NGAY -> Chuyển đến trang Checkout
        public IActionResult BuyNow(int id)
        {
            AddToCartLogic(id);
            return RedirectToAction("Checkout", new { id = id });
        }

        // 5. TRANG GIỎ HÀNG
        public IActionResult Cart()
        {
            return View(GetCartFromSession());
        }

        // 6. XÓA KHỎI GIỎ
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.MusicEventId == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartToSession(cart);
            }
            return RedirectToAction("Cart");
        }

        // ==========================================================
        // CÁC HÀM TRỢ GIÚP (FIX LỖI NULL)
        // ==========================================================

        private List<CartItem> GetCartFromSession()
        {
            var json = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(json)) return new List<CartItem>();

            return JsonConvert.DeserializeObject<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
            HttpContext.Session.SetString("CartCount", cart.Sum(x => x.Quantity).ToString());
        }

        // ==========================================================

        public IActionResult Checkout(int id)
        {
            var ev = _context.MusicEvents.Find(id);
            if (ev == null) return RedirectToAction("Index");
            return View(ev);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}