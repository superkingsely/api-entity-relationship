
public class Studentresdto
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Navigation property
    public StudentProfileDtores? StudentProfile { get; set; }
}