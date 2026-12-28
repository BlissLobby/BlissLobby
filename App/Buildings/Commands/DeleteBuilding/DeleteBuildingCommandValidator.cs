using App.Common.Interfaces;
using Domain.Constants;

namespace App.Buildings.Commands.DeleteBuilding;

public class DeleteBuildingCommandValidator : AbstractValidator<DeleteBuildingCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUser _user;

    public DeleteBuildingCommandValidator(IApplicationDbContext dbContext, IUser user)
    {
        _dbContext = dbContext;
        _user = user;

        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("Building ID is required")
            .MustAsync(MustBeAValidBuildinginCluster).WithMessage("Invalid building ID or insufficient permissions");
    }

    private async Task<bool> MustBeAValidBuildinginCluster(string buildingId, CancellationToken cancellationToken)
    {
        // for a clusterAdmin check if they have permission to delete this building
        if (_user.Roles?.Contains(Roles.ClusterAdmin) != true)
            return true;

        return await _dbContext.Buildings
            .AnyAsync(b => b.Id == buildingId
                        && _dbContext.ClusterAdmins.Any(ca => ca.ClusterId == b.ClusterId
                                                           && ca.AdminId == _user.Id),
                      cancellationToken);
    }
}
