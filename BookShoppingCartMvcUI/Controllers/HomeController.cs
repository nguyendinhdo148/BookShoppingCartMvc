using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace BookShoppingCartMvcUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeRepository _homeRepository;
        private readonly IBookRepository _bookRepo;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, IHomeRepository homeRepository, IBookRepository bookRepo, ApplicationDbContext context)
        {
            _homeRepository = homeRepository;
            _logger = logger;
            _bookRepo = bookRepo;
            _context = context;
        }

        public async Task<IActionResult> Index(string sterm = "", int genreId = 0, double minPrice = 0, double maxPrice = double.MaxValue)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favoriteBookIds = new List<int>();

            if (userId != null)
            {
                favoriteBookIds = await _context.Favorites
                    .Where(f => f.UserId == userId)
                    .Select(f => f.BookId)
                    .ToListAsync();
            }

            var books = await _homeRepository.GetBooks(sterm, genreId);

            // Apply price filtering
            books = books.Where(b => b.Price >= minPrice && b.Price <= maxPrice).ToList();

            var genres = await _homeRepository.Genres();

            var bookModel = new Models.BookDisplayModel
            {
                Books = books,
                Genres = genres,
                STerm = sterm,
                GenreId = genreId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                FavoriteBookIds = favoriteBookIds
            };
            return View(bookModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Comments)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                TempData["errorMessage"] = $"Không tìm thấy sách với mã: {id}.";
                return RedirectToAction(nameof(Index));
            }

            // Lấy số lượng đã bán
            var soldQuantity = await GetSoldQuantity(id);
            ViewBag.SoldQuantity = soldQuantity;

            return View(book);
        }

        [HttpPost]
        public IActionResult AddComment(int BookId, int Rating, string Content)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name;

            if (userId == null || userName == null)
            {
                TempData["errorMessage"] = "Bạn cần đăng nhập để thêm bình luận.";
                return RedirectToAction("Details", new { id = BookId });
            }

            // Kiểm tra nếu người dùng đã mua sách
            var hasPurchased = _context.OrderDetails
                .Include(od => od.Order)
                .Any(od => od.BookId == BookId && od.Order.UserId == userId && od.Order.IsPaid);

            if (!hasPurchased)
            {
                TempData["errorMessage"] = "Bạn chỉ có thể bình luận về các sách đã mua.";
                return RedirectToAction("Details", new { id = BookId });
            }

            var book = _context.Books.Include(b => b.Comments).FirstOrDefault(b => b.Id == BookId);
            if (book == null)
            {
                TempData["errorMessage"] = "Không tìm thấy sách.";
                return RedirectToAction("Index");
            }

            var comment = new Comment
            {
                UserId = userId,
                UserName = userName,
                Content = Content,
                Rating = Rating,
                CreatedAt = DateTime.Now
            };

            if (book.Comments == null)
            {
                book.Comments = new List<Comment>();
            }

            book.Comments.Add(comment);
            book.AverageRating = book.Comments.Average(c => c.Rating);

            _context.SaveChanges();

            TempData["successMessage"] = "Cảm ơn bạn đã đóng góp ý kiến!";
            return RedirectToAction("Details", new { id = BookId });
        }

        [HttpPost]
        public IActionResult DeleteComment(int commentId, int bookId)
        {
            // Kiểm tra nếu người dùng là Admin
            if (!User.IsInRole("Admin"))
            {
                TempData["errorMessage"] = "Chỉ có quản trị viên mới có thể xóa bình luận.";
                return RedirectToAction("Details", new { id = bookId });
            }

            // Lấy bình luận từ cơ sở dữ liệu
            var comment = _context.Comments.FirstOrDefault(c => c.Id == commentId);
            if (comment == null)
            {
                TempData["errorMessage"] = "Không tìm thấy bình luận.";
                return RedirectToAction("Details", new { id = bookId });
            }

            // Xóa bình luận
            _context.Comments.Remove(comment);

            // Lấy thông tin sách và cập nhật điểm trung bình
            var book = _context.Books.Include(b => b.Comments).FirstOrDefault(b => b.Id == bookId);
            if (book != null && book.Comments != null && book.Comments.Count > 0)
            {
                book.AverageRating = Math.Round(book.Comments.Average(c => c.Rating), 1); // Làm tròn đến 1 chữ số thập phân
            }
            else
            {
                book.AverageRating = 0; // Nếu không có bình luận nào, đặt điểm trung bình bằng 0
            }

            // Lưu thay đổi vào cơ sở dữ liệu
            _context.SaveChanges();

            TempData["successMessage"] = "Bình luận đã được xóa và điểm đánh giá đã được cập nhật.";
            return RedirectToAction("Details", new { id = bookId });
        }

        // Phương thức mới để lấy số lượng đã bán
        public async Task<int> GetSoldQuantity(int bookId)
        {
            var soldQuantity = await _context.OrderDetails
                .Where(o => o.BookId == bookId)
                .SumAsync(o => o.Quantity);
            return soldQuantity;
        }
    }
}
