using BookReviewApp.Data;
using BookReviewApp.Models;
using BookReviewApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BookReviewApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BooksController> _logger;

        public BooksController(ApplicationDbContext context, ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger;
        }


        #region Public Actions
        // GET: Books
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? genre, int? publishedYear, int? minRating, int page = 1, string sortField = "Title", string sortOrder = "asc")
        {
            int pageSize = 10;

            // βασικό query (θέλω τα reviews για να υπολογίσω το rating)
            var query = _context.Books
                .Include(b => b.Reviews)
                .AsQueryable();

            // filters
            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(b => b.Genre.Contains(genre));

            if (publishedYear.HasValue)
                query = query.Where(b => b.PublishedYear == publishedYear.Value);

            // Υπολογισμός μέσου όρου reviews. 
            if (minRating.HasValue)
            {
                query = query
                    .Where(b => b.Reviews.Any() && b.Reviews.Average(r => r.Rating) >= minRating.Value);
            }

            // sorting
            // default ordering 
            sortField = string.IsNullOrWhiteSpace(sortField) ? "Title" : sortField;
            sortOrder = (sortOrder == "desc") ? "desc" : "asc";

            query = sortField switch
            {
                "Title" => sortOrder == "asc" ? query.OrderBy(b => b.Title) : query.OrderByDescending(b => b.Title),
                "Author" => sortOrder == "asc" ? query.OrderBy(b => b.Author) : query.OrderByDescending(b => b.Author),
                "PublishedYear" => sortOrder == "asc" ? query.OrderBy(b => b.PublishedYear) : query.OrderByDescending(b => b.PublishedYear),
                "Genre" => sortOrder == "asc" ? query.OrderBy(b => b.Genre) : query.OrderByDescending(b => b.Genre),
                _ => query.OrderBy(b => b.Title)
            };

            var totalBooks = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(totalBooks / (double)pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            // fetch page
            var booksPage = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new BookFilterViewModel
            {
                Genre = genre,
                PublishedYear = publishedYear,
                MinRating = minRating,
                SortField = sortField,
                SortOrder = sortOrder,
                Page = page,
                TotalPages = totalPages,
                Books = booksPage
            };

            return View(vm);
        }

        // GET: Books/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.User)
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.Votes)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            var viewModel = new BookReviewsModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                PublishedYear = book.PublishedYear,
                Reviews = book.Reviews,

            };

            return View(viewModel);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Reviews(int id, int page = 1)
        {
            const int PageSize = 5;

            var book = await _context.Books
                .Include(b => b.Reviews)
                .ThenInclude(r => r.User)
                .Include(b => b.Reviews)
                .ThenInclude(r => r.Votes)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();

            var reviews = book.Reviews.OrderByDescending(r => r.DateCreated).Skip((page - 1) * PageSize).Take(PageSize).ToList();

            var viewRModel = new BookReviewsModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                PublishedYear = book.PublishedYear,
                Reviews = book.Reviews,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(book.Reviews.Count / (double)PageSize)
            };

            return View(viewRModel);
        }
        #endregion

        #region Admin Actions

        // GET: Books/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);

            _context.Add(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{book.Title} created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            if (!ModelState.IsValid) return View(book);

            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{book.Title} book updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Books.Any(e => e.Id == book.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{book.Title} deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
