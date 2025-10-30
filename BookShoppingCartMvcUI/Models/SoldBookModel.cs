namespace BookShoppingCartMvcUI.Models
{
    public class SoldBookModel
    {
        public int Id { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public string GenreName { get; set; }
        public decimal Price { get; set; }
        public int SoldQuantity { get; set; }
    }
}
