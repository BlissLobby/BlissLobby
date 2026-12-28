using App.Common.Interfaces;
using App.Common.Security;
using Domain.Constants;

namespace App.Buildings.Commands.DeleteBuilding;

[Authorize(Roles = $"{Roles.Administrator},{Roles.ClusterAdmin}")]
public record DeleteBuildingCommand(string Id) : IRequest<bool>;

public class DeleteBuildingCommandHandler(IApplicationDbContext dbContext, IUser user) : IRequestHandler<DeleteBuildingCommand, bool>
{
    public async Task<bool> Handle(DeleteBuildingCommand request, CancellationToken cancellationToken)
    {
        var building = await dbContext.Buildings.FindAsync([request.Id], cancellationToken);

        if (building == null)
            return false;

        // for a clusterAdmin check if they have permission to delete this building
        if (user.Roles?.Contains(Roles.ClusterAdmin) == true)
        {
            var isClusterAdmin = await dbContext.ClusterAdmins
                                    .AnyAsync(c => c.ClusterId == building.ClusterId
                                                && c.AdminId == user.Id, cancellationToken);
            if (!isClusterAdmin)
            {
                return false;
            }
        }
        dbContext.Buildings.Remove(building);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
