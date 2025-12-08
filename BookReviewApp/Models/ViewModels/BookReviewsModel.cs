namespace BookReviewApp.Models.ViewModels
{
    public class BookReviewsModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public string Genre { get; set; } = string.Empty;

        public double AverageRating => Reviews?.Any() == true ? Reviews.Average(r => r.Rating) : 0;
        public int TotalRatings => Reviews?.Count() ?? 0;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
