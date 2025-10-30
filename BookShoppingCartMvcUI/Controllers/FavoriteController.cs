using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BookShoppingCartMvcUI.Models; // Thêm namespace chứa các model
using BookShoppingCartMvcUI.Data; // Thêm namespace chứa ApplicationDbContext
using Microsoft.AspNetCore.Authorization;

namespace BookShoppingCartMvcUI.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoriteController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddToFavorites(int bookId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId hiện tại

            if (userId == null)
            {
                TempData["errorMessage"] = "Bạn cần đăng nhập để thêm vào mục yêu thích.";
                return RedirectToAction("Details", "Home", new { id = bookId });
            }

            // Kiểm tra xem sách đã tồn tại trong mục yêu thích chưa
            var favoriteExists = await _context.Favorites
                .AnyAsync(f => f.BookId == bookId && f.UserId == userId);

            if (favoriteExists)
            {
                TempData["errorMessage"] = "Sản phẩm này đã có trong mục yêu thích của bạn.";
                return RedirectToAction("Details", "Home", new { id = bookId });
            }

            // Thêm sách vào mục yêu thích
            var favorite = new Favorite
            {
                BookId = bookId,
                UserId = userId,
                CreatedAt = DateTime.Now
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            TempData["successMessage"] = "Sản phẩm đã được thêm vào mục yêu thích!";
            return RedirectToAction("Details", "Home", new { id = bookId });
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId hiện tại

            if (userId == null)
            {
                TempData["errorMessage"] = "Bạn cần đăng nhập để xem mục yêu thích.";
                return RedirectToAction("Index", "Home");
            }

            // Lấy danh sách mục yêu thích của người dùng
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Book) // Bao gồm thông tin sách
                .ToListAsync();

            return View(favorites); // Trả về View với danh sách yêu thích
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFavorite(int favoriteId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy UserId hiện tại

            if (userId == null)
            {
                TempData["errorMessage"] = "Bạn cần đăng nhập để thực hiện thao tác này.";
                return RedirectToAction("Index");
            }

            // Tìm mục yêu thích cần xóa
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.Id == favoriteId && f.UserId == userId);

            if (favorite == null)
            {
                TempData["errorMessage"] = "Không tìm thấy mục yêu thích.";
                return RedirectToAction("Index");
            }

            // Xóa mục yêu thích
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            TempData["successMessage"] = "Đã xóa khỏi danh sách yêu thích.";
            return RedirectToAction("Index");
        }

    }
}
