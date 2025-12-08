using BookReviewApp.Data;
using BookReviewApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookReviewApp.Controllers
{
    [Authorize]
    public class ReviewVotesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ReviewVotesController> _logger;

        public ReviewVotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<ReviewVotesController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Upvote(int reviewId)
        {
            var userId = _userManager.GetUserId(User);

            var vote = await _context.ReviewVotes.FirstOrDefaultAsync(v => v.ReviewId == reviewId && v.UserId == userId);

            if (vote == null)
            {
                vote = new ReviewVote
                {
                    ReviewId = reviewId,
                    UserId = userId,
                    IsUpvote = true
                };
                _context.ReviewVotes.Add(vote);
            }
            else
            {
                vote.IsUpvote = true;
                _context.ReviewVotes.Update(vote);
            }

            await _context.SaveChangesAsync();

            var bookId = (await _context.Reviews.FindAsync(reviewId))!.BookId;
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        [HttpPost]
        public async Task<IActionResult> Downvote(int reviewId)
        {
            var userId = _userManager.GetUserId(User);

            var vote = await _context.ReviewVotes
                .FirstOrDefaultAsync(v => v.ReviewId == reviewId && v.UserId == userId);

            if (vote == null)
            {
                vote = new ReviewVote
                {
                    ReviewId = reviewId,
                    UserId = userId,
                    IsUpvote = false
                };
                _context.ReviewVotes.Add(vote);
            }
            else
            {
                vote.IsUpvote = false;
                _context.ReviewVotes.Update(vote);
            }

            await _context.SaveChangesAsync();

            var bookId = (await _context.Reviews.FindAsync(reviewId))!.BookId;
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int reviewId)
        {
            var userId = _userManager.GetUserId(User);

            var vote = await _context.ReviewVotes
                .FirstOrDefaultAsync(v => v.ReviewId == reviewId && v.UserId == userId);

            if (vote != null)
            {
                _context.ReviewVotes.Remove(vote);
                await _context.SaveChangesAsync();
            }

            var bookId = (await _context.Reviews.FindAsync(reviewId))!.BookId;
            return RedirectToAction("Details", "Books", new { id = bookId });
        }
    }
}
