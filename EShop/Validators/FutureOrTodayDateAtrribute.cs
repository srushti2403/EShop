using System.ComponentModel.DataAnnotations;

namespace EShop.Validators;

public class FutureOrTodayDateAtrribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        if (value is not DateTime date)
        {
            return new ValidationResult("Invalid date format.");
        }

        if (date.Date < DateTime.Today)
        {
            return new ValidationResult(
                "Purchase date cannot be earlier than today."
            );
        }
        
        return ValidationResult.Success;
    }
}