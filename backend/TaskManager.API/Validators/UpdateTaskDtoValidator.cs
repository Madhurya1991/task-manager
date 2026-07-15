using FluentValidation;
using TaskManager.API.DTOs;

namespace TaskManager.API.Validators;

public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    private static readonly string[] ValidStatuses = { "Todo", "InProgress", "Done" };

    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().When(x => x.Title is not null)
            .WithMessage("Title cannot be empty if provided.")
            .MaximumLength(200).When(x => x.Title is not null)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).When(x => x.Description is not null)
            .WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.Status)
            .Must(s => ValidStatuses.Contains(s))
            .When(x => x.Status is not null)
            .WithMessage($"Status must be one of: {string.Join(", ", ValidStatuses)}.");
    }
}
