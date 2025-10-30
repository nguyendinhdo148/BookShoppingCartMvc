using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookShoppingCartMvcUI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Security.Claims;

namespace BookShoppingCartMvcUI.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartRepository _cartRepo;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICustomEmailSender _emailSender;


        public CartController(ICartRepository cartRepo, ApplicationDbContext context, UserManager<ApplicationUser> userManager, ICustomEmailSender emailSender)
        {
            _cartRepo = cartRepo;
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }
        public async Task<IActionResult> AddItem(int bookId, int qty = 1, int redirect = 0)
        {
            var cartCount = await _cartRepo.AddItem(bookId, qty);
            if (redirect == 0)
                return Ok(cartCount);
            return RedirectToAction("GetUserCart");
        }

        public async Task<IActionResult> RemoveItem(int bookId)
        {
            var cartCount = await _cartRepo.RemoveItem(bookId);
            return RedirectToAction("GetUserCart");
        }
        public async Task<IActionResult> GetUserCart()
        {
            var cart = await _cartRepo.GetUserCart();
            return View(cart);
        }

        public  async Task<IActionResult> GetTotalItemInCart()
        {
            int cartItem = await _cartRepo.GetCartItemCount();
            return Ok(cartItem);
        }

        public  IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["errorMessage"] = "Vui lòng nhập email hợp lệ.";
                return View(model);
            }

            // Gọi phương thức DoCheckout để xử lý logic lưu đơn hàng và giảm số lượng trong kho
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["errorMessage"] = "Email không hợp lệ. Vui lòng kiểm tra lại.";
                return View(model);
            }
            var isCheckoutSuccessful = await _cartRepo.DoCheckout(model);

            //if (!isCheckoutSuccessful)
            //{
            //    TempData["errorMessage"] = "Đã xảy ra lỗi khi xử lý đơn hàng. Vui lòng thử lại.";
            //    return View(model);
            //}

            // Kiểm tra email trước khi gửi email xác nhận
            

            var emailSubject = "Hóa đơn mua hàng từ BookShoppingCart";
            var emailBody = $@"
        <div style='font-family: Arial, sans-serif;'>
            <h2>Xin chào {user.UserName},</h2>
            <p>Cảm ơn bạn đã mua hàng tại BookShoppingCart.</p>
            <p>Nếu bạn có bất kỳ câu hỏi nào, vui lòng liên hệ với chúng tôi.</p>
            <p>Trân trọng,</p>
            <p>BookShoppingCart</p>
        </div>";

            await _emailSender.SendEmailAsync(model.Email, emailSubject, emailBody);

            TempData["successMessage"] = "Bạn đã đặt hàng thành công. Cảm ơn vì đã đặt hàng tại WebSite của chúng tôi.";

            return RedirectToAction(nameof(OrderSuccess));
        }

        public IActionResult OrderSuccess()
        {
            return View();
        }

        public IActionResult OrderFailure()
        {
            return View();
        }

    }
}
