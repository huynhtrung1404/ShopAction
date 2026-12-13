using System.Linq.Expressions;
using ShopAction.Application.Specifications;

namespace ShopAction.Application.Features.Roles;

public class RoleSpecification : BaseSpecification<Role>
{
    public RoleSpecification(Guid id) : base(x => x.Id == id)
    {
    }

    public RoleSpecification(int pageSize, int pageNumber) : base(default)
    {
        ApplyPaging(pageNumber, pageSize);
        ApplyOrderBy(x => x.CreatedDate);
    }

    public RoleSpecification() : base(default)
    {

    }
}