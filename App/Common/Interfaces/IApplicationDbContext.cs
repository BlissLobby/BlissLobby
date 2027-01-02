using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Building> Buildings { get; }
    DbSet<Cluster> Clusters { get; }

    DbSet<IdentityUserRole<string>> UserRoles { get; }

    DbSet<IdentityRole> Roles { get; }

    // Many-to-many tables
    DbSet<ClusterAdmin> ClusterAdmins { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
