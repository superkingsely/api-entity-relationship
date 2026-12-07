

public class BaseAuditableEntity
{
    public Guid Id {get;set;}=Guid.NewGuid();
    public string CreatedBy {get;set;}="system";
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
    public string? ModifyBy {get;set;}
    public DateTime LastModifyAt {get;set;}
}