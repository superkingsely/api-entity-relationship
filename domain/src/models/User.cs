

public class User:BaseAuditableEntity
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? HashPassword { get; set; }
    public ICollection<UserRole> userRoles{get;set;}=new List<UserRole>();

}