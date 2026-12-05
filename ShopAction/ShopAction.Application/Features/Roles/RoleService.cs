namespace ShopAction.Application.Features.Roles;

public class RoleService : IRoleService
{
    public Task<bool> AddRoleAsync(AddRoleRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AdjustSystemRoleAsync(AdjustSystemRoleRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteRoleAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> EditRoleAsync(EditRoleRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RoleDetail> GetRoleDetailAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<RoleDetail>> GetRolesAsync(int pageSize, int pageNumber, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}