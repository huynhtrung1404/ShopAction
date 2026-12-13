using System.Linq;

namespace ShopAction.Application.Features.Roles;

public class RoleService(IRepository<Role, Guid> roleRepository, IUnitOfWork unitOfWork) : IRoleService
{
    private readonly IRepository<Role, Guid> _roleRepository = roleRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<bool> AddRoleAsync(AddRoleRequest request, CancellationToken cancellationToken)
    {
        var data = new Role
        {
            IsSystemRole = request.IsSystemRole,
            Description = request.Description,
            Name = request.Name,
        };
        await _roleRepository.AddAsync(data, cancellationToken);
        await _unitOfWork.CommitChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AdjustSystemRoleAsync(AdjustSystemRoleRequest request, CancellationToken cancellationToken)
    {
        var data = await _roleRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new ArgumentNullException("Data not found");

        data.IsSystemRole = request.IsSystemRole;
        await _unitOfWork.CommitChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteRoleAsync(Guid id, CancellationToken cancellationToken)
    {
        var data = await _roleRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new ArgumentNullException("Data not found");

        _roleRepository.Delete(data);
        await _unitOfWork.CommitChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> EditRoleAsync(EditRoleRequest request, CancellationToken cancellationToken)
    {
        var data = await _roleRepository.FindByIdAsync(request.Id, cancellationToken)
            ?? throw new ArgumentNullException("Data not found");

        data.Name = request.Name;
        data.Description = request.Description;
        await _unitOfWork.CommitChangesAsync(cancellationToken);
        return true;
    }

    public async Task<RoleDetail> GetRoleDetailAsync(Guid id, CancellationToken cancellationToken)
    {
        var data = await _roleRepository.GetItemAsync(new RoleSpecification(id), cancellationToken)
            ?? throw new ArgumentNullException("No data found");

        return new(data.Id, data.Name, data.Description, data.IsSystemRole, data.CreatedDate, data.LastModified, data.CreatedBy, data.LastModifiedBy);
    }

    public async Task<PagedResult<RoleDetail>> GetRolesAsync(int pageSize, int pageNumber, CancellationToken cancellationToken)
    {
        var items = await _roleRepository.GetAllAsync(new RoleSpecification(pageSize, pageNumber), cancellationToken);

        var count = await _roleRepository.CountAllAsync(new RoleSpecification(), cancellationToken);

        var result = items
            .Select(x => new RoleDetail(x.Id, x.Name, x.Description, x.IsSystemRole, x.CreatedDate, x.LastModified, x.CreatedBy, x.LastModifiedBy));

        return new PagedResult<RoleDetail>([.. result], count, pageNumber, pageSize);
    }
}