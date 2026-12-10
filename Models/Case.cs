namespace complytoday_case.models;

public class Case
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required Guid TenantId { get; set; }
    
    public Guid? AssignedUserId { get; set; }
    public Guid? AssignedGroupId { get; set; }
    
    // Andet indhold til case
}