using LMS.Models;

namespace LMS.Repositories.Interfaces
{
    public interface IBookIssueRepository
    {
        Task<IEnumerable<BookIssue>> GetAllAsync();
        Task AddAsync(BookIssue bookIssue);
        Task UpdateAsync(BookIssue bookIssue);
        Task DeleteAsync(int id);
        Task<BookIssue?> GetByIdAsync(int id);
    }
}
