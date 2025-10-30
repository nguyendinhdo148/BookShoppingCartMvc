using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookShoppingCartMvcUI.Models
{
    [Table("Book")]
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(40)]
        public string? BookName { get; set; }

        [Required]
        [MaxLength(40)]
        public string? AuthorName { get; set; }

        [Required]
        public double Price { get; set; }

        public string? Image { get; set; }

        [Required]
        public int GenreId { get; set; }

        public Genre Genre { get; set; } // Navigation property for Genre

        public List<OrderDetail> OrderDetail { get; set; }

        public List<CartDetail> CartDetail { get; set; }

        public Stock Stock { get; set; } // Stock information

        [NotMapped]
        public string GenreName { get; set; } // For UI display, not mapped to the database

        [NotMapped]
        public int Quantity { get; set; } // For stock quantity display, not mapped to the database

        public List<Comment> Comments { get; set; } // List of user comments

        public double AverageRating { get; set; } // Average rating of the book

        public int SoldQuantity { get; set; } // Total quantity sold

        public bool IsFavorite { get; set; } // Indicates if the book is in the user's favorites

        // Added properties for price filtering
        [NotMapped]
        public double MinPrice { get; set; } // Minimum price (not mapped to database)

        [NotMapped]
        public double MaxPrice { get; set; } // Maximum price (not mapped to database)
    }

    public class Comment
    {
        public int Id { get; set; }

        public string UserId { get; set; } // User who made the comment

        public string UserName { get; set; } // User's display name

        public string Content { get; set; } // Comment content

        public int Rating { get; set; } // Rating out of 5

        public DateTime CreatedAt { get; set; } // Timestamp of the comment
    }
}
