using LMS.Common;
using LMS.Models;
using LMS.Repositories.Interfaces;
using LMS.Services.interfaces;

namespace LMS.Services.implemations
{
    public class BookService: IBookService
    {
        private readonly IBookRepository _bookRepo;
        private readonly IAuthorRepository _authorRepo;
        public BookService(IBookRepository bookRepo, IAuthorRepository authorRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
        }

        public async Task<ApiResponse<IEnumerable<Book>>> GetAllAsync()
        {
            var data = await _bookRepo.GetAllAsync();

            return new ApiResponse<IEnumerable<Book>>
            {
                Success = true,
                Message = "Books fetched successfully",
                Data = data
            };
        }

        public async Task<ApiResponse<Book>> GetByIdAsync(int id)
        {
            var data = await _bookRepo.GetByIdAsync(id);

            if (data == null)
                return new ApiResponse<Book> { Success = false, Message = "Book not found" };

            return new ApiResponse<Book>
            {
                Success = true,
                Message = "Book fetched successfully",
                Data = data
            };
        }

        public async Task<ApiResponse<Book>> CreateAsync(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                return new ApiResponse<Book> { Success = false, Message = "Title required" };

            if (book.Price <= 0)
                return new ApiResponse<Book> { Success = false, Message = "Invalid price" };

            var author = await _authorRepo.GetByIdAsync(book.AuthorId);

            if (author == null)
                return new ApiResponse<Book> { Success = false, Message = "Invalid AuthorId" };

            await _bookRepo.AddAsync(book);

            return new ApiResponse<Book>
            {
                Success = true,
                Message = "Book created successfully",
                Data = book
            };
        }

        public async Task<ApiResponse<Book>> UpdateAsync(int id, Book book)
        {
            var existing = await _bookRepo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<Book> { Success = false, Message = "Book not found" };

            existing.Title = book.Title;
            existing.Price = book.Price;
            existing.PublishDate = book.PublishDate;
            existing.AuthorId = book.AuthorId;

            await _bookRepo.UpdateAsync(existing);

            return new ApiResponse<Book>
            {
                Success = true,
                Message = "Book updated successfully",
                Data = existing
            };
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var existing = await _bookRepo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<string> { Success = false, Message = "Book not found" };

            await _bookRepo.DeleteAsync(id);

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Book deleted successfully"
            };
        }
    }
}
