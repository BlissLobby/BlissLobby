using App.Common.Interfaces;
using App.Common.Security;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Users.Queries.GetUserForDisplay;

[Authorize(Roles = $"{Roles.Administrator},{Roles.ClusterAdmin}")]
public record GetUserForDisplayQuery(string Id) : IRequest<UserDto?>;

public class GetUserForDisplayQueryHandler(UserManager<ApplicationUser> userManager, IApplicationDbContext dbContext, IUser loggedInUser) : IRequestHandler<GetUserForDisplayQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetUserForDisplayQuery usersQuery, CancellationToken cancellationToken)
    {
        var query = userManager.Users.Where(u => u.Id == usersQuery.Id);

        if (loggedInUser.Roles?.Contains(Roles.ClusterAdmin) == true)
        {
            query = query.Where(u => u.BuildingId != null &&
                dbContext.Buildings.Any(b => b.Id == u.BuildingId &&
                    dbContext.ClusterAdmins.Any(ca => ca.ClusterId == b.ClusterId && ca.AdminId == loggedInUser.Id)));
        }

        var user = await query.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return null;
        }

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName ?? "",
            DisplayName = user.DisplayName,
            Email = user.Email ?? "",
            EmailConfirmed = user.EmailConfirmed,
            Phone = user.PhoneNumber ?? "",
            PhoneConfirmed = user.PhoneNumberConfirmed,
            TwoFactorEnabled = user.TwoFactorEnabled,
            BuildingId = user.BuildingId,
            Roles = [.. await userManager.GetRolesAsync(user)]
        };
    }
}
