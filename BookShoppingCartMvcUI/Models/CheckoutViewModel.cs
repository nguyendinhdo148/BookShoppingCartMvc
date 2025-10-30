using System.ComponentModel.DataAnnotations;

namespace BookShoppingCartMvcUI.Models
{
    public class CheckoutViewModel
    {
        public List<CartDetail> CartItems { get; set; }
        public decimal TotalPrice { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

    }
}
