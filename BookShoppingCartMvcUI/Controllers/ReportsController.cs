using BookShoppingCartMvcUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookShoppingCartMvcUI.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    public class ReportsController : Controller
    {
        private readonly IReportRepository _reportRepository;
        private readonly ILogger<ReportsController> _logger;
        private readonly HomeController _homeController;

        public ReportsController(IReportRepository reportRepository, ILogger<ReportsController> logger, HomeController homeController)
        {
            _reportRepository = reportRepository;
            _logger = logger;
            _homeController = homeController;
        }

        // GET: ReportsController
        public async Task<ActionResult> SoldBooks(string sortOrder = "asc")
        {
            try
            {
                var books = await _reportRepository.GetSoldBooks();

                // Lấy số lượng đã bán cho từng sách
                foreach (var book in books)
                {
                    book.SoldQuantity = await _homeController.GetSoldQuantity(book.Id);
                }

                // Apply sorting
                books = sortOrder.ToLower() == "desc"
                    ? books.OrderByDescending(b => b.SoldQuantity).ToList()
                    : books.OrderBy(b => b.SoldQuantity).ToList();

                var vm = new SoldBooksVm(books, sortOrder);
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the sold books.");
                TempData["errorMessage"] = "Something went wrong";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}

