using LMS.Common;
using LMS.Models;
using LMS.Repositories.Interfaces;
using LMS.Services.interfaces;

namespace LMS.Services.implemations
{
    public class AuthorService:IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<ApiResponse<IEnumerable<Author>>> GetAllAsync()
        {
            var authors = await _authorRepository.GetAllAsync();

            return new ApiResponse<IEnumerable<Author>>
            {
                Success = true,
                Message = "Authors fetched successfully.",
                Data = authors
            };
        }

        public async Task<ApiResponse<Author>> GetByIdAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);

            if (author == null)
            {
                return new ApiResponse<Author>
                {
                    Success = false,
                    Message = "Author not found."
                };
            }

            return new ApiResponse<Author>
            {
                Success = true,
                Message = "Author fetched successfully.",
                Data = author
            };
        }

        public async Task<ApiResponse<Author>> CreateAsync(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.AuthorName))
            {
                return new ApiResponse<Author>
                {
                    Success = false,
                    Message = "Author name is required."
                };
            }

            if (string.IsNullOrWhiteSpace(author.Email))
            {
                return new ApiResponse<Author>
                {
                    Success = false,
                    Message = "Email is required."
                };
            }

            await _authorRepository.AddAsync(author);

            return new ApiResponse<Author>
            {
                Success = true,
                Message = "Author created successfully.",
                Data = author
            };
        }

        public async Task<ApiResponse<Author>> UpdateAsync(int id, Author author)
        {
            var existingAuthor = await _authorRepository.GetByIdAsync(id);

            if (existingAuthor == null)
            {
                return new ApiResponse<Author>
                {
                    Success = false,
                    Message = "Author not found."
                };
            }

            existingAuthor.AuthorName = author.AuthorName;
            existingAuthor.Email = author.Email;

            await _authorRepository.UpdateAsync(existingAuthor);

            return new ApiResponse<Author>
            {
                Success = true,
                Message = "Author updated successfully.",
                Data = existingAuthor
            };
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);

            if (author == null)
            {
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Author not found."
                };
            }

            await _authorRepository.DeleteAsync(id);

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Author deleted successfully."
            };
        }

    }
}
