using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Taller_ASP.NET_Core.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "El autor es obligatorio")]
        [StringLength(100, ErrorMessage = "El autor no puede exceder 100 caracteres")]
        public string Author { get; set; } = string.Empty;

        [StringLength(13, ErrorMessage = "El ISBN debe tener 13 caracteres")]
        public string? ISBN { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public string Category { get; set; } = "General";

        public BookStatus Status { get; set; } = BookStatus.Available;

        [Range(1, int.MaxValue, ErrorMessage = "El año debe ser mayor a 0")]
        public int? PublicationYear { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? Description { get; set; }

        public byte[]? CoverImage { get; set; }
        public string? CoverImageContentType { get; set; }

        [NotMapped]
        public IFormFile? CoverImageFile { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public string? AddedByUserId { get; set; }
        public ICollection<Loan>? Loans { get; set; }
    }

    public enum BookStatus
    {
        Available,
        Borrowed,
        Reserved,
        Maintenance
    }
}