using System.ComponentModel.DataAnnotations.Schema;

namespace BookTracker.API.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int TotalPages { get; set; }
        public string CoverImageUrl { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
        public bool IsCompleted { get; set; } = false;
        
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
        
        public ICollection<ReadingProgress> ReadingProgress { get; set; } = new List<ReadingProgress>();
    }
}