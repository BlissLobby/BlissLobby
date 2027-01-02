using App.Common.Interfaces;
using Domain.Constants;
using Domain.Entities;

namespace App.Users.Queries.Extensions;

public static class UserQueryExtensions
{
    /// <summary>
    /// Restricts user visibility based on the logged-in user's role:
    /// - ClusterAdmins only see Residents and LobbyPersonnel within their managed clusters.
    /// - Other authorized roles (e.g., Administrators) see all non-Administrator users.
    /// </summary>
    public static IQueryable<ApplicationUser> ApplyUserVisibilityRules(
        this IQueryable<ApplicationUser> query,
        IApplicationDbContext dbContext,
        IUser loggedInUser,
        bool excludeAdministrators = true)
    {
        if (loggedInUser.Roles?.Contains(Roles.ClusterAdmin) == true)
        {
            var adminClusterIds = dbContext.ClusterAdmins
                .Where(ca => ca.AdminId == loggedInUser.Id)
                .Select(ca => ca.ClusterId);

            var allowedRoleIds = dbContext.Roles
                .Where(r => r.Name == Roles.Resident || r.Name == Roles.LobbyPersonnel)
                .Select(r => r.Id);

            var allowedUserIds = dbContext.UserRoles
                .Where(ur => allowedRoleIds.Contains(ur.RoleId))
                .Select(ur => ur.UserId);

            return query.Where(u =>
                allowedUserIds.Contains(u.Id) &&
                u.BuildingId != null &&
                dbContext.Buildings.Any(b => b.Id == u.BuildingId && adminClusterIds.Contains(b.ClusterId)));
        }

        if (excludeAdministrators)
        {
            var adminRoleId = dbContext.Roles
                .Where(r => r.Name == Roles.Administrator)
                .Select(r => r.Id);

            var adminUserIds = dbContext.UserRoles
                .Where(ur => adminRoleId.Contains(ur.RoleId))
                .Select(ur => ur.UserId);

            return query.Where(u => !adminUserIds.Contains(u.Id));
        }

        return query;
    }
}

