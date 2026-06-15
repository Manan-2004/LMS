using LMS.Common;
using LMS.Models;
using LMS.Repositories.Interfaces;
using LMS.Services.interfaces;

namespace LMS.Services.implemations
{
    public class MemberService:IMemeberService
    {
        private readonly IMemberRepository _repo;
        public MemberService(IMemberRepository repo)
        {
            _repo = repo;
        }
        public async Task<ApiResponse<IEnumerable<Member>>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return new ApiResponse<IEnumerable<Member>>
            {
                Success = true,
                Message = "Members fetched successfully",
                Data = data
            };
        }
        public async Task<ApiResponse<Member>> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);

            if (data == null)
                return new ApiResponse<Member>
                {
                    Success = false,
                    Message = "Member not found"
                };

            return new ApiResponse<Member>
            {
                Success = true,
                Message = "Member fetched successfully",
                Data = data
            };
        }

        public async Task<ApiResponse<Member>> CreateAsync(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.MemberName))
                return new ApiResponse<Member> { Success = false, Message = "Member name is required" };

            if (string.IsNullOrWhiteSpace(member.Email))
                return new ApiResponse<Member> { Success = false, Message = "Email is required" };

            if (string.IsNullOrWhiteSpace(member.MobileNo))
                return new ApiResponse<Member> { Success = false, Message = "Mobile number is required" };

            await _repo.AddAsync(member);

            return new ApiResponse<Member>
            {
                Success = true,
                Message = "Member created successfully",
                Data = member
            };
        }

        public async Task<ApiResponse<Member>> UpdateAsync(int id, Member member)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return new ApiResponse<Member>
                {
                    Success = false,
                    Message = "Member not found"
                };

            existing.MemberName = member.MemberName;
            existing.Email = member.Email;
            existing.MobileNo = member.MobileNo;

            await _repo.UpdateAsync(existing);

            return new ApiResponse<Member>
            {
                Success = true,
                Message = "Member updated successfully",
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
                    Message = "Member not found"
                };

            await _repo.DeleteAsync(id);

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Member deleted successfully"
            };
        }
    }
}
