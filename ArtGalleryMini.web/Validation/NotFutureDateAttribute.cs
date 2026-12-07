using System.ComponentModel.DataAnnotations;

namespace ArtGalleryMini.Web.Validation;

public sealed class NotFutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateOnly date && date > DateOnly.FromDateTime(DateTime.Today))
        {
            return new ValidationResult(
                "Датата на създаване не може да бъде след днешната.");
        }

        return ValidationResult.Success;

    }
}
