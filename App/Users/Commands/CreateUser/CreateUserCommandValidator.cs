using App.Buildings.Validators;
using App.Common.Interfaces;
using App.Utils.FluentValidation;
using Domain.Constants;

namespace App.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator(IApplicationDbContext dbContext, IUser user)
    {
        RuleFor(v => v.Username)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters long")
            .MaximumLength(20).WithMessage("Username must be at most 20 characters long");

        RuleFor(v => v.DisplayName)
            .SetValidator(new UserDisplayNameValidator());

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(v => v.BuildingId)
            .NotEmpty().WithMessage("Building ID is required")
            .When(v => user.Roles?.Contains(Roles.ClusterAdmin) == true);

        RuleFor(v => v.PhoneNumber)
            .Must(FluentValidationUtils.BeAValidPhoneNumber).WithMessage("Invalid phone number format");

        RuleFor(v => v.UserRole)
            .Must(FluentValidationUtils.BeAValidRole).WithMessage("Invalid role provided");

        // Restrict ClusterAdmins to only creating Resident or LobbyPersonnel accounts
        RuleFor(v => v.UserRole)
            .Must(role => role is Roles.Resident or Roles.LobbyPersonnel)
            .WithMessage($"Cluster admins can only assign {Roles.Resident} or {Roles.LobbyPersonnel} roles")
            .When(v => user.Roles?.Contains(Roles.ClusterAdmin) == true);

        RuleFor(v => v.BuildingId ?? string.Empty)
            .MustHaveValidBuildingId(dbContext, user)
            .WithMessage("Invalid building id or insufficient permissions for using the building id");

        RuleFor(v => v.Password)
                .NotEmpty().WithMessage("Password is required")
                .Equal(v => v.ConfirmPassword).WithMessage("Passwords do not match");

    }
}
