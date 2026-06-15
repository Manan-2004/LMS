using LMS.Common;
using LMS.Models;
using LMS.Repositories.Interfaces;
using LMS.Services.interfaces;

namespace LMS.Services.implemations
{
    public class BookIssueService:IBookIssueService
    {
        private readonly IBookIssueRepository _repo;
        private readonly IBookRepository _bookRepo;
        private readonly IMemberRepository _memberRepo;

        public BookIssueService(IBookIssueRepository repo,IBookRepository bookRepo,IMemberRepository memberRepo)
        {
            _repo = repo;
            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
        }


        public async Task<ApiResponse<IEnumerable<BookIssue>>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return new ApiResponse<IEnumerable<BookIssue>>
            {
                Success = true,
                Message = "Book issues fetched successfully",
                Data = data
            };
        }


        public async Task<ApiResponse<BookIssue>> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);

            if (data == null)
                return new ApiResponse<BookIssue>
                {
                    Success = false,
                    Message = "Book issue not found"
                };

            return new ApiResponse<BookIssue>
            {
                Success = true,
                Message = "Book issue fetched successfully",
                Data = data
            };
        }

   
        public async Task<ApiResponse<BookIssue>> CreateAsync(BookIssue issue)
        {
            if (issue.BookId <= 0)
                return new ApiResponse<BookIssue> { Success = false, Message = "Invalid BookId" };

            if (issue.MemberId <= 0)
                return new ApiResponse<BookIssue> { Success = false, Message = "Invalid MemberId" };

            var book = await _bookRepo.GetByIdAsync(issue.BookId);
            if (book == null)
                return new ApiResponse<BookIssue>
                {
                    Success = false,
                    Message = "Book not found"
                };

            var member = await _memberRepo.GetByIdAsync(issue.MemberId);
            if (member == null)
                return new ApiResponse<BookIssue>
                {
                    Success = false,
                    Message = "Member not found"
                };

            if (issue.IssueDate == default)
                issue.IssueDate = DateTime.Now;

            await _repo.AddAsync(issue);

            return new ApiResponse<BookIssue>
            {
                Success = true,
                Message = "Book issued successfully",
                Data = issue
            };
        }


        public async Task<ApiResponse<BookIssue>> UpdateAsync(int id, BookIssue issue)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<BookIssue>
                {
                    Success = false,
                    Message = "Book issue not found"
                };

            var book = await _bookRepo.GetByIdAsync(issue.BookId);
            if (book == null)
                return new ApiResponse<BookIssue>
                {
                    Success = false,
                    Message = "Book not found"
                };

            var member = await _memberRepo.GetByIdAsync(issue.MemberId);
            if (member == null)
                return new ApiResponse<BookIssue>
                {
                    Success = false,
                    Message = "Member not found"
                };

            existing.BookId = issue.BookId;
            existing.MemberId = issue.MemberId;
            existing.IssueDate = issue.IssueDate;
            existing.ReturnDate = issue.ReturnDate;

            await _repo.UpdateAsync(existing);

            return new ApiResponse<BookIssue>
            {
                Success = true,
                Message = "Book issue updated successfully",
                Data = existing
            };
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Book issue not found"
                };

            await _repo.DeleteAsync(id);

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Book issue deleted successfully"
            };
        }

    }
}
