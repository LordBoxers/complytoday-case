using complytoday_case.Models.Enums;

namespace complytoday_case.models;

public class GroupRole
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required Guid TenantId { get; set; }
    public required Guid UserGroupId { get; set; }
    public List<SystemPermissions> Permissions { get; set; } = [];
}