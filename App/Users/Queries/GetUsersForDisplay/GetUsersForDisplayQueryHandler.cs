using App.Common.Interfaces;
using App.Common.Pagination;
using App.Users.Queries.Extensions;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Users.Queries.GetUsersForDisplay;

public class GetUsersForDisplayQueryHandler(UserManager<ApplicationUser> userManager, IApplicationDbContext dbContext, IUser loggedInUser) : IRequestHandler<GetUsersForDisplayQuery, PaginationResponse<UserListDto>>
{
    public async Task<PaginationResponse<UserListDto>> Handle(GetUsersForDisplayQuery usersQuery, CancellationToken cancellationToken)
    {
        var req = usersQuery.Query;
        var users = userManager.Users
            .ApplyUserVisibilityRules(dbContext, loggedInUser)
            .ApplyFilters(req.Filters)
            .ApplySort($"{req.SortBy} {(req.SortDesc ? "desc" : "asc")}");

        int totalCount = -1;
        if (req.RequestNewCount)
        {
            totalCount = await users.CountAsync(cancellationToken);
        }

        // 1. Fetch ONLY the paginated users (no correlated collection inside Select)
        var pagedUsers = await users
            .ApplyPagination(req.Page, req.PageSize)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.DisplayName,
                u.Email,
                u.EmailConfirmed
            })
            .ToListAsync(cancellationToken);

        // 2. Batch-fetch roles for ONLY the users on this page (1 query, max ~50 IDs)
        var pageUserIds = pagedUsers.Select(u => u.Id).ToList();

        var userRolesLookup = await dbContext.UserRoles
            .Where(ur => pageUserIds.Contains(ur.UserId))
            .Join(
                dbContext.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur.UserId, RoleName = r.Name! })
            .GroupBy(x => x.UserId)
            .ToDictionaryAsync(
                g => g.Key,
                g => g.Select(x => x.RoleName).ToList(),
                cancellationToken);

        // 3. Assemble DTOs in memory
        var userDtos = pagedUsers.Select(u => new UserListDto
        {
            Id = u.Id,
            UserName = u.UserName ?? "",
            DisplayName = u.DisplayName,
            Email = u.Email ?? "",
            EmailConfirmed = u.EmailConfirmed,
            Roles = userRolesLookup.GetValueOrDefault(u.Id, [])
        }).ToList();

        return new PaginationResponse<UserListDto>(userDtos, totalCount);
    }
}
