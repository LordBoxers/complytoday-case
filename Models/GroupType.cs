namespace complytoday_case.models;

public class GroupType
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required Guid TenantId { get; set; }
    public required string Name { get; set; }
    public bool IsDefault { get; set; } = false;
}