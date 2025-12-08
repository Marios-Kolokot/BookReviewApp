using BookReviewApp.Data;
using BookReviewApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookReviewApp.Controllers.API
{
    public class ReviewsApiController : Controller
    {
        [Route("api/[controller]")]
        [ApiController]
        public class ReviewsController : ControllerBase
        {
            private readonly ApplicationDbContext _context;

            public ReviewsController(ApplicationDbContext context)
            {
                _context = context;
            }

            // POST: api/reviews
            [HttpPost]
            [Authorize]
            public async Task<IActionResult> CreateReview(Review review)
            {
                review.UserId = User.FindFirst("sub")?.Value;
                review.DateCreated = DateTime.UtcNow;

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                return Ok(review);
            }

            // POST: api/reviews/5/vote
            [HttpPost("{id}/vote")]
            [Authorize]
            public async Task<IActionResult> Vote(int id, [FromQuery] bool isUpvote)
            {
                var userId = User.FindFirst("sub")?.Value;
                var review = await _context.Reviews.FindAsync(id);

                if (review == null)
                    return NotFound();

                var existingVote = await _context.ReviewVotes
                    .FirstOrDefaultAsync(v => v.ReviewId == id && v.UserId == userId);

                if (existingVote != null)
                {
                    existingVote.IsUpvote = isUpvote;
                }
                else
                {
                    _context.ReviewVotes.Add(new ReviewVote
                    {
                        ReviewId = id,
                        UserId = userId,
                        IsUpvote = isUpvote
                    });
                }

                await _context.SaveChangesAsync();
                return Ok();
            }
        }
    }
}
