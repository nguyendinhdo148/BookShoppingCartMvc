using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BookShoppingCartMvcUI.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
    }
}
