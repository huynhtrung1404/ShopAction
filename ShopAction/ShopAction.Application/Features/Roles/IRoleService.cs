namespace ShopAction.Application.Features.Roles;

public interface IRoleService
{
    Task<RoleDetail> GetRoleDetailAsync(Guid id, CancellationToken cancellationToken);
    Task<PagedResult<RoleDetail>> GetRolesAsync(int pageSize, int pageNumber, CancellationToken cancellationToken);
    Task<bool> AddRoleAsync(AddRoleRequest request, CancellationToken cancellationToken);
    Task<bool> EditRoleAsync(EditRoleRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteRoleAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> AdjustSystemRoleAsync(AdjustSystemRoleRequest request, CancellationToken cancellationToken);
}