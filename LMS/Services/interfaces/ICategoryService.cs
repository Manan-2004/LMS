using LMS.Common;
using LMS.Models;

namespace LMS.Services.interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<IEnumerable<Category>>> GetAllAsync();
        Task<ApiResponse<Category>> GetByIdAsync(int id);
        Task<ApiResponse<Category>> CreateAsync(Category category);
        Task<ApiResponse<Category>> UpdateAsync(int id, Category category);
        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}
