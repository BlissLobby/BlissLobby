using App.Common.Pagination;
using App.Common.Security;
using Domain.Constants;

namespace App.Users.Queries.GetUsersForDisplay;

[Authorize(Roles = $"{Roles.Administrator},{Roles.ClusterAdmin}")]
public record GetUsersForDisplayQuery(PaginationQuery Query) : IRequest<PaginationResponse<UserListDto>>;
