using complytoday_case.Models.Enums;

namespace complytoday_case.models;

public class UserGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string GroupName { get; set; }
    public required Guid TenantId { get; set; }
    public required GroupType GroupType { get; set; }
    public List<GroupRole> AvailableGroupRoles { get; set; } = [];
    public List<SystemPermissions> Permissions { get; set; } = [];
}