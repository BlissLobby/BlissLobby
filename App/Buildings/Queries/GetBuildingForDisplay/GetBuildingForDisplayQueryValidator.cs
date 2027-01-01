using App.Buildings.Validators;
using App.Common.Interfaces;

namespace App.Buildings.Queries.GetBuildingForDisplay;

public class GetBuildingForDisplayQueryValidator : AbstractValidator<GetBuildingForDisplayQuery>
{
    public GetBuildingForDisplayQueryValidator(IApplicationDbContext dbContext, IUser user)
    {
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("Building ID is required")
            .MustHaveValidBuildingIdForClusterAdmin(dbContext, user)
            .WithMessage("Invalid building ID or insufficient permissions");
    }
}