using App.Buildings.Validators;
using App.Common.Interfaces;

namespace App.Buildings.Commands.DeleteBuilding;

public class DeleteBuildingCommandValidator : AbstractValidator<DeleteBuildingCommand>
{
    public DeleteBuildingCommandValidator(IApplicationDbContext dbContext, IUser user)
    {
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("Building ID is required")
            .MustHaveValidBuildingId(dbContext, user)
            .WithMessage("Invalid building ID or insufficient permissions");
    }
}
