using LMS.Common;
using LMS.Models;

namespace LMS.Services.interfaces
{
    public interface IBookIssueService
    {
        Task<ApiResponse<IEnumerable<BookIssue>>> GetAllAsync();
        Task<ApiResponse<BookIssue>> GetByIdAsync(int id);
        Task<ApiResponse<BookIssue>> CreateAsync(BookIssue issue);
        Task<ApiResponse<BookIssue>> UpdateAsync(int id, BookIssue issue);
        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}
