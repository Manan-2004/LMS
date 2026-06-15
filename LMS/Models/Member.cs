using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }

        [Required]
        [StringLength(100)]
        public string MemberName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string MobileNo { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
    }
}
