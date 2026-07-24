using FluentValidation;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Validators;

public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
{
    public ProductCreateDtoValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product Name is required.")
            .MaximumLength(255).WithMessage("Product Name must not exceed 255 characters.");

        RuleFor(x => x.CreatedBy)
            .NotEmpty().WithMessage("Created By is required.")
            .MaximumLength(100).WithMessage("Created By must not exceed 100 characters.");
    }
}

public class ProductUpdateDtoValidator : AbstractValidator<ProductUpdateDto>
{
    public ProductUpdateDtoValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product Name is required.")
            .MaximumLength(255).WithMessage("Product Name must not exceed 255 characters.");

        RuleFor(x => x.ModifiedBy)
            .NotEmpty().WithMessage("Modified By is required.")
            .MaximumLength(100).WithMessage("Modified By must not exceed 100 characters.");
    }
}
