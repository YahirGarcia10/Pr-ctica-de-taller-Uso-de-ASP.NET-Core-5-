using System.ComponentModel.DataAnnotations;

namespace Taller_ASP.NET_Core.Models
{
    public class Loan
    {
        public int Id { get; set; }
        
        [Required] public int BookId { get; set; }
        public Book? Book { get; set; }
        
        [Required] public string UserId { get; set; } = string.Empty;
        
        [Required] public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime? ReturnDate { get; set; }
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
        
        [StringLength(500)] public string? Notes { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Active;
    }

    public enum LoanStatus
    {
        Active,
        Returned,
        Overdue,
        Lost
    }
}