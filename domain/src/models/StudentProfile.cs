


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace domain.src.models;

// [Index(nameof(StudentId), IsUnique = true)]
public class StudentProfile : BaseAuditableEntity
{
    public string Address { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Bio { get; set; } = string.Empty;

    // Foreign Key
    [Required]
    public Guid StudentId { get; set; }

    // Navigation property
    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;
}
