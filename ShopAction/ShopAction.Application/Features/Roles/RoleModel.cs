namespace ShopAction.Application.Features.Roles;

public record RoleDetail(Guid Id,
    string Name,
    string Description,
    bool IsSystemRole,
    DateTimeOffset CreatedDate,
    DateTimeOffset? UpdatedDate,
    string CreatedBy,
    string UpdatedBy);
public record AddRoleRequest(string Name, string Description, bool IsSystemRole);

public record EditRoleRequest(Guid Id, string Name, string Description);

public record AdjustSystemRoleRequest(Guid Id, bool IsSystemRole);


