namespace BookShoppingCartMvcUI.Models
{
    public class BookDisplayModel
    {
        public IEnumerable<Book> Books { get; set; }
        public IEnumerable<Genre> Genres { get; set; }
        public string STerm { get; set; }
        public int GenreId { get; set; }

        // Add these properties for price filtering
        public double MinPrice { get; set; }
        public double MaxPrice { get; set; }
        public List<int> FavoriteBookIds { get; set; }
    }

}
