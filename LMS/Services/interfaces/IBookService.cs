using LMS.Common;
using LMS.Models;

namespace LMS.Services.interfaces
{
    public interface IBookService
    {
        Task<ApiResponse<IEnumerable<Book>>> GetAllAsync();
        Task<ApiResponse<Book>> GetByIdAsync(int id);
        Task<ApiResponse<Book>> CreateAsync(Book book);
        Task<ApiResponse<Book>> UpdateAsync(int id, Book book);
        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}
