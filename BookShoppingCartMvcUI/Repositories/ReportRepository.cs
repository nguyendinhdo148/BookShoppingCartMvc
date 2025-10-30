using BookShoppingCartMvcUI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SoldBookModel>> GetSoldBooks()
    {
        var soldBooks = await _context.Books
            .Include(b => b.Genre)
            .Select(b => new SoldBookModel
            {
                Id = b.Id,
                BookName = b.BookName,
                AuthorName = b.AuthorName,
                GenreName = b.Genre.GenreName,
                Price = (decimal)b.Price
            })
            .ToListAsync();

        return soldBooks;
    }
}


public interface IReportRepository
{
    Task<IEnumerable<SoldBookModel>> GetSoldBooks();
}