using Microsoft.AspNetCore.Mvc;
using BookTracker.API.Services;
using BookTracker.API.Models;

namespace BookTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserBooks(int userId)
        {
            var books = await _bookService.GetUserBooksAsync(userId);
            return Ok(books);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddBook([FromBody] BookRequest request)
        {
            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                TotalPages = request.TotalPages,
                CoverImageUrl = request.CoverImageUrl
            };

            var result = await _bookService.AddBookAsync(request.UserId, book);
            return Ok(result);
        }
    }

    public class BookRequest
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int TotalPages { get; set; }
        public string CoverImageUrl { get; set; }
    }
}