using LMS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS.Models
{
    public class BookIssue
    {
        [Key]
        public int IssueId { get; set; }

        [ForeignKey("Book")]
        public int BookId { get; set; }

        [ForeignKey("Member")]
        public int MemberId { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        // Navigation Properties
        public Book? Book { get; set; }

        public Member? Member { get; set; }
    }
}
