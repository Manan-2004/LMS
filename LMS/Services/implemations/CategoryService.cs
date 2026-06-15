using LMS.Common;
using LMS.Models;
using LMS.Repositories.Interfaces;
using LMS.Services.interfaces;

namespace LMS.Services.implemations
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<ApiResponse<IEnumerable<Category>>> GetAllAsync()
        {
            return new ApiResponse<IEnumerable<Category>>
            {
                Success = true,
                Message = "Categories fetched",
                Data = await _repo.GetAllAsync()
            };
        }

        public async Task<ApiResponse<Category>> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);

            if (data == null)
                return new ApiResponse<Category> { Success = false, Message = "Not found" };

            return new ApiResponse<Category>
            {
                Success = true,
                Message = "Category fetched",
                Data = data
            };
        }

        public async Task<ApiResponse<Category>> CreateAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                return new ApiResponse<Category> { Success = false, Message = "Name required" };

            await _repo.AddAsync(category);

            return new ApiResponse<Category>
            {
                Success = true,
                Message = "Category created",
                Data = category
            };
        }

        public async Task<ApiResponse<Category>> UpdateAsync(int id, Category category)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<Category> { Success = false, Message = "Not found" };

            existing.CategoryName = category.CategoryName;

            await _repo.UpdateAsync(existing);

            return new ApiResponse<Category>
            {
                Success = true,
                Message = "Updated",
                Data = existing
            };
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<string> { Success = false, Message = "Not found" };

            await _repo.DeleteAsync(id);

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Deleted"
            };
        }

    }
}
