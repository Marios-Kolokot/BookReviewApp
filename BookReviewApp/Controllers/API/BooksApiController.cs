using BookReviewApp.Data;
using BookReviewApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookReviewApp.Controllers.API
{
    public class BooksApiController : Controller
    {
        [Route("api/[controller]")]
        [ApiController]
        public class BooksController : ControllerBase
        {
            private readonly ApplicationDbContext _context;

            public BooksController(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: api/books?genre=Fantasy&year=2020
            [HttpGet]
            public async Task<IActionResult> GetBooks([FromQuery] string? genre, [FromQuery] int? year)
            {
                var query = _context.Books.AsQueryable();

                if (!string.IsNullOrEmpty(genre))
                    query = query.Where(b => b.Genre == genre);

                if (year.HasValue)
                    query = query.Where(b => b.PublishedYear == year.Value);

                return Ok(await query.ToListAsync());
            }

            // GET: api/books/5
            [HttpGet("{id}")]
            public async Task<IActionResult> GetBook(int id)
            {
                var book = await _context.Books
                    .Include(b => b.Reviews)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book == null)
                    return NotFound();

                return Ok(book);
            }

            // POST: api/books
            [HttpPost]
            public async Task<IActionResult> CreateBook(Book book)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
            }

            // GET: api/books/5/reviews
            [HttpGet("{id}/reviews")]
            public async Task<IActionResult> GetBookReviews(int id)
            {
                var bookExists = await _context.Books.AnyAsync(b => b.Id == id);
                if (!bookExists)
                    return NotFound();

                var reviews = await _context.Reviews
                    .Where(r => r.BookId == id).ToListAsync();

                return Ok(reviews);
            }
        }
    }
}
