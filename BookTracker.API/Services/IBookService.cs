using BookTracker.API.Models;

namespace BookTracker.API.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetUserBooksAsync(int userId);
        Task<Book> AddBookAsync(int userId, Book book);
        Task<bool> AddReadingProgressAsync(int userId, int bookId, int pagesRead);
    }
}