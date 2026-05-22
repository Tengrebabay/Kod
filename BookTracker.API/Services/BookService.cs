using BookTracker.API.Data;
using BookTracker.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.API.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetUserBooksAsync(int userId)
        {
            return await _context.Books
                .Where(b => b.UserId == userId)
                .Include(b => b.ReadingProgress)
                .ToListAsync();
        }

        public async Task<Book> AddBookAsync(int userId, Book book)
        {
            book.UserId = userId;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> AddReadingProgressAsync(int userId, int bookId, int pagesRead)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.UserId != userId)
                return false;

            var progress = new ReadingProgress
            {
                BookId = bookId,
                UserId = userId,
                PagesRead = pagesRead
            };

            _context.ReadingProgress.Add(progress);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}