namespace BookShoppingCartMvcUI.Models
{
    public class SoldBooksVm
    {
        public IEnumerable<SoldBookModel> SoldBooks { get; set; }
        public string SortOrder { get; set; }

        public SoldBooksVm(IEnumerable<SoldBookModel> soldBooks, string sortOrder)
        {
            SoldBooks = soldBooks;
            SortOrder = sortOrder;
        }
    }
}
