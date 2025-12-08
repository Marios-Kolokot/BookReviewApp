using System.ComponentModel.DataAnnotations;

namespace BookReviewApp.Models.ViewModels
{
    public class ReviewEditViewModel
    {
        public int Id { get; set; }
        public int BookId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string Content { get; set; }
    }
}
