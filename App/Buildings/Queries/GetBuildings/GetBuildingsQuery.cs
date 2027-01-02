using App.Common.Interfaces;
using App.Common.Security;
using Domain.Constants;
using Domain.Entities;

namespace App.Buildings.Queries.GetBuildings;

[Authorize(Roles = $"{Roles.Administrator},{Roles.ClusterAdmin}")]
public record GetBuildingsQuery : IRequest<List<Building>>;

public class GetBuildingsQueryHandler(IApplicationDbContext dbContext, IUser user) : IRequestHandler<GetBuildingsQuery, List<Building>>
{
    public async Task<List<Building>> Handle(GetBuildingsQuery req, CancellationToken cancellationToken)
    {
        var buildings = dbContext.Buildings.AsNoTracking();

        // For cluster admins, filter buildings for which they are cluster admins
        if (user.Roles?.Contains(Roles.ClusterAdmin) == true)
        {
            buildings = buildings.Where(b => dbContext.ClusterAdmins
                .Any(ca => ca.ClusterId == b.ClusterId && ca.AdminId == user.Id));
        }

        return await buildings.ToListAsync(cancellationToken);
    }
}