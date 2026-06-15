using LMS.Common;
using LMS.Models;

namespace LMS.Services.interfaces
{
    public interface IAuthorService
    {
        Task<ApiResponse<IEnumerable<Author>>> GetAllAsync();
        Task<ApiResponse<Author>> GetByIdAsync(int id);
        Task<ApiResponse<Author>> CreateAsync(Author author);
        Task<ApiResponse<Author>> UpdateAsync(int id, Author author);
        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}
