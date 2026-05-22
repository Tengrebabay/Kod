using BookTracker.Mobile.Models;

namespace BookTracker.Mobile.Services
{
    public interface IApiService
    {
        Task<List<BookModel>> GetUserBooksAsync(int userId);
        Task<BookModel> AddBookAsync(int userId, string title, string author, int totalPages, string coverImageUrl);
        Task<bool> AddReadingProgressAsync(int userId, int bookId, int pagesRead);
    }
}