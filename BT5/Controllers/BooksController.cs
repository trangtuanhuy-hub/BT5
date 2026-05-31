using BT5.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BT5.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? categoryId)
        {
            var books = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (categoryId != null)
            {
                books = books.Where(b => b.CategoryId == categoryId);
            }

            var categories = _context.Categories
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    BookCount = c.Books.Count()
                })
                .ToList();

            ViewBag.Categories = categories;

            return View(books.ToList());
        }

        public IActionResult Details(int id)
        {
            var book = _context.Books
                .Include(b => b.Category)
                .FirstOrDefault(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    BookCount = c.Books.Count()
                })
                .ToList();

            return View(book);
        }
    }
}