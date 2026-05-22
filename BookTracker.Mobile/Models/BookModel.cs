namespace BookTracker.Mobile.Models
{
    public class BookModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int TotalPages { get; set; }
        public string CoverImageUrl { get; set; }
        public bool IsCompleted { get; set; }
        public int CurrentPages { get; set; }
    }
}