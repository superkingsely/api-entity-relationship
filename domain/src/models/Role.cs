

public class Role:BaseAuditableEntity
{
    public string? Name{get;set;}
    public ICollection<UserRole> userRoles{get;set;}=new List<UserRole>();
}