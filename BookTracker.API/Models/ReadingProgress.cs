using System.ComponentModel.DataAnnotations.Schema;

namespace BookTracker.API.Models
{
    public class ReadingProgress
    {
        public int Id { get; set; }
        public int PagesRead { get; set; }
        public DateTime DateRecorded { get; set; } = DateTime.UtcNow;
        
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public Book Book { get; set; }
        
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}