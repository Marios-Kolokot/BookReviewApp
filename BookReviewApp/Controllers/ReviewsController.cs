using BookReviewApp.Data;
using BookReviewApp.Models;
using BookReviewApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookReviewApp.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ReviewsController> _logger;

        public ReviewsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<ReviewsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Reviews/Create?bookId=3
        public IActionResult Create(int bookId)
        {
            var vm = new ReviewEditViewModel
            {
                BookId = bookId
            };
            return View(vm);
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewEditViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var review = new Review
            {
                BookId = vm.BookId,
                Rating = vm.Rating,
                Content = vm.Content,
                DateCreated = DateTime.UtcNow,
                UserId = _userManager.GetUserId(User)
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Books", new { id = vm.BookId });
        }

        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            if (review.UserId != _userManager.GetUserId(User))
                return Forbid();

            var vm = new ReviewEditViewModel
            {
                Id = review.Id,
                BookId = review.BookId,
                Rating = review.Rating,
                Content = review.Content
            };

            return View(vm);
        }

        // POST: Reviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ReviewEditViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var review = await _context.Reviews.FindAsync(vm.Id);
            if (review == null) return NotFound();

            if (review.UserId != _userManager.GetUserId(User))
                return Forbid();

            review.Rating = vm.Rating;
            review.Content = vm.Content;
            review.DateCreated = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Books", new { id = vm.BookId });
        }
    }
}