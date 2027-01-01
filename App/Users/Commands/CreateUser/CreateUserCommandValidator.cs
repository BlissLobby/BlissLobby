using App.Buildings.Validators;
using App.Common.Interfaces;
using App.Utils.FluentValidation;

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

        RuleFor(v => v.PhoneNumber)
            .Must(FluentValidationUtils.BeAValidPhoneNumber).WithMessage("Invalid phone number format");

        RuleFor(v => v.UserRole)
            .Must(FluentValidationUtils.BeAValidRole).WithMessage("Invalid role provided");

        RuleFor(v => v.BuildingId ?? string.Empty)
            .MustHaveValidBuildingIdForClusterAdmin(dbContext, user)
            .WithMessage("Building Id not present or insufficient permissions");

        RuleFor(v => v.Password)
                .NotEmpty().WithMessage("Password is required")
                .Equal(v => v.ConfirmPassword).WithMessage("Passwords do not match");

    }
}
