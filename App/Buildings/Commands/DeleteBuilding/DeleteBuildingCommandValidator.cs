using App.Buildings.Validators;
using App.Common.Interfaces;
using Domain.Constants;

namespace App.Buildings.Commands.DeleteBuilding;

public class DeleteBuildingCommandValidator : AbstractValidator<DeleteBuildingCommand>
{
    public DeleteBuildingCommandValidator(IApplicationDbContext dbContext, IUser user)
    {
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("Building ID is required")
            .MustHaveValidBuildingIdForClusterAdmin(dbContext, user)
            .WithMessage("Invalid building ID or insufficient permissions");
    }
}
