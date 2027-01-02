using App.Common.Interfaces;
using App.Common.Security;
using App.Users.Queries.Extensions;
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
        var user = await userManager.Users
        .Where(u => u.Id == usersQuery.Id)
        .ApplyUserVisibilityRules(dbContext, loggedInUser)
        .AsNoTracking()
        .Select(u => new
        {
            u.Id,
            u.UserName,
            u.DisplayName,
            u.Email,
            u.EmailConfirmed,
            u.PhoneNumber,
            u.PhoneNumberConfirmed,
            u.TwoFactorEnabled,
            u.BuildingId
        })
        .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        var roles = await dbContext.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Join(dbContext.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
            .ToListAsync(cancellationToken);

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
            Roles = roles
        };
    }
}
