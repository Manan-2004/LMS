using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
