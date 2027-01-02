using App.Buildings.Validators;
using App.Common.Interfaces;
using App.Users.Queries.Extensions;
using App.Utils.FluentValidation;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUser _user;
    private readonly UserManager<ApplicationUser> _userManager;
    public UpdateUserCommandValidator(IApplicationDbContext dbContext, IUser user, UserManager<ApplicationUser> userManager)
    {
        _dbContext = dbContext;
        _user = user;
        _userManager = userManager;
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(v => v.Username)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters long")
            .MaximumLength(20).WithMessage("Username must be at most 20 characters long");

        RuleFor(v => v.DisplayName)
            .SetValidator(new UserDisplayNameValidator());

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(v => v.PhoneNumber)
            .Must(FluentValidationUtils.BeAValidPhoneNumber).WithMessage("Invalid phone number format");

        RuleFor(v => v.UserRole)
            .Must(FluentValidationUtils.BeAValidRole).WithMessage("Invalid role provided");
        
        // Restrict ClusterAdmins to only assigning Resident or LobbyPersonnel roles
        RuleFor(v => v.UserRole)
            .Must(role => role is Roles.Resident or Roles.LobbyPersonnel)
            .WithMessage($"Cluster admins can only assign {Roles.Resident} or {Roles.LobbyPersonnel} roles")
            .When(v => user.Roles?.Contains(Roles.ClusterAdmin) == true);


        // Require BuildingId only if the current user is a ClusterAdmin
        RuleFor(v => v.BuildingId)
            .NotEmpty()
            .WithMessage("Building ID is required for cluster admins")
            .When(v => user.Roles?.Contains(Roles.ClusterAdmin) == true);

        RuleFor(v => v.Password)
                .Equal(v => v.ConfirmPassword).WithMessage("Passwords do not match");

        // Verify the ClusterAdmin has permission to manage the target user (cluster + allowed roles)
        RuleFor(v => v)
            .MustAsync(HaveValidExistingBuildingId)
            .WithMessage("Insufficient permissions to update the user")
            .When(v => user.Roles?.Contains(Roles.ClusterAdmin) == true);

        RuleFor(v => v.BuildingId ?? string.Empty)
            .MustHaveValidBuildingId(dbContext, user)
            .WithMessage("Invalid Building Id or insufficient permissions");
    }

    private async Task<bool> HaveValidExistingBuildingId(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Id))
        {
            return false;
        }

        return await _userManager.Users
            .Where(u => u.Id == command.Id)
            .ApplyUserVisibilityRules(_dbContext, _user)
            .AnyAsync(cancellationToken);
    }
}