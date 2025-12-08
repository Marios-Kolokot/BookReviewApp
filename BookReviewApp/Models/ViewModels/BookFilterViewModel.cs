namespace BookReviewApp.Models.ViewModels
{
    public class BookFilterViewModel
    {
        public string? Genre { get; set; }
        public int? PublishedYear { get; set; }
        public int? MinRating { get; set; }

        public int Page { get; set; }
        public int TotalPages { get; set; }

        public string SortField { get; set; }
        public string SortOrder { get; set; }  // "asc" ή "desc"

        // List of books returned after filtering
        public List<Book> Books { get; set; } = new();
    }
}
