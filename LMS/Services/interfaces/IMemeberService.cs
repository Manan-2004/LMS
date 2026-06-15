using LMS.Common;
using LMS.Models;

namespace LMS.Services.interfaces
{
    public interface IMemeberService
    {
        Task<ApiResponse<IEnumerable<Member>>> GetAllAsync();
        Task<ApiResponse<Member>> GetByIdAsync(int id);
        Task<ApiResponse<Member>> CreateAsync(Member member);
        Task<ApiResponse<Member>> UpdateAsync(int id, Member member);
        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}
