using App.Common.Interfaces;
using Domain.Constants;

namespace App.Buildings.Validators;

public static class BuildingValidationExtensions
{
    public static IRuleBuilderOptions<T, string> MustHaveValidClusterIdForClusterAdmin<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IApplicationDbContext dbContext,
        IUser user)
    {
        return ruleBuilder
            .MustAsync(async (command, clusterId, cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(clusterId)) return false;

                // For a clusteradmin, check if the clusterid belongs to clusteradmin
                if (user.Roles?.Contains(Roles.ClusterAdmin) == true)
                {
                    // Implementation for clusteradmin validation
                    return await dbContext.ClusterAdmins
                                            .AnyAsync(c => c.ClusterId == clusterId
                                                        && c.AdminId == user.Id, cancellationToken);
                }
                return true;
            });
    }

    public static IRuleBuilderOptions<T, string> MustHaveValidBuildingId<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IApplicationDbContext dbContext,
        IUser user,
        bool isBuildingIdOptional = true)
    {
        return ruleBuilder
            .MustAsync(async (command, buildingId, cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(buildingId)) return isBuildingIdOptional;

                var buildingQuery = dbContext.Buildings.AsNoTracking();
                
                if (user.Roles?.Contains(Roles.ClusterAdmin) == true)
                {
                    // check if the building belongs to a cluster that the clusteradmin manages
                    return await buildingQuery
                                    .AnyAsync(b => b.Id == buildingId
                                    && dbContext.ClusterAdmins.Any(ca => ca.ClusterId == b.ClusterId
                                                                        && ca.AdminId == user.Id),
                                    cancellationToken);
                }
                else
                {
                    // For other roles, just check if the building exists
                    return await buildingQuery.AnyAsync(b => b.Id == buildingId, cancellationToken);
                }
            });
    }
}
