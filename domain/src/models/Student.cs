




namespace domain.src.models;

public class Student : BaseAuditableEntity
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Navigation property
    public StudentProfile? StudentProfile { get; set; }
}
