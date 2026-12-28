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
                    var isClusterAdmin = await dbContext.ClusterAdmins
                                            .AnyAsync(c => c.ClusterId == clusterId
                                                        && c.AdminId == user.Id, cancellationToken);
                    if (!isClusterAdmin)
                    {
                        return false;
                    }
                }
                return true;
            });
    }
}

