using LMS.Data;
using LMS.Models;
using LMS.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories.implemations
{
    public class BookIssueRepository : IBookIssueRepository
    {
        private readonly AppDbContext _context;
        public BookIssueRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BookIssue bookIssue)
        {
            await _context.BookIssues.AddAsync(bookIssue);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var bs=await _context.BookIssues.FindAsync(id);
            if (bs != null)
            {
                _context.BookIssues.Remove(bs);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BookIssue>> GetAllAsync()
        {
            return await _context.BookIssues.Include(b=>b.Book).Include(b=>b.Member).ToListAsync();
        }

        public async Task<BookIssue?> GetByIdAsync(int id)
        {
            return await _context.BookIssues.Include(b => b.Book).Include(b => b.Member).FirstOrDefaultAsync(b => b.IssueId == id);
        }

        public async Task UpdateAsync(BookIssue bookIssue)
        {
            _context.BookIssues.Remove(bookIssue);
            await _context.SaveChangesAsync();
        }
    }
}
