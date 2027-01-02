using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using PhoneNumbers;

namespace SuperLinuxServers.Validation;

/// <summary>
/// Validates that a phone number string is in canonical E.164 format and passes
/// libphonenumber validation for any valid international region. Null/whitespace
/// values return success so [Required] cleanly handles missing values.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class InternationalPhoneAttribute : ValidationAttribute
{
    private static readonly PhoneNumberUtil PhoneUtil = PhoneNumberUtil.GetInstance();
    private static readonly Regex E164Pattern = new(@"^\+[1-9]\d{6,14}$", RegexOptions.Compiled);

    public InternationalPhoneAttribute()
        : base("Please enter a valid phone number in E.164 format.")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Let [Required] handle null / empty / whitespace values.
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not string rawPhone)
        {
            return new ValidationResult("Phone number must be a valid string.", GetMemberNames(validationContext));
        }

        if (string.IsNullOrWhiteSpace(rawPhone))
        {
            return ValidationResult.Success;
        }

        var phone = rawPhone.Trim();

        if (!E164Pattern.IsMatch(phone))
        {
            return new ValidationResult(
                "Phone number must be in valid E.164 format (e.g., +919876543210, +12133734253, or +442079460958).",
                GetMemberNames(validationContext));
        }

        PhoneNumber parsedNumber;
        try
        {
            parsedNumber = PhoneUtil.Parse(phone, defaultRegion: null);
        }
        catch (NumberParseException)
        {
            return new ValidationResult(
                "Phone number could not be parsed. Please enter a valid international phone number.",
                GetMemberNames(validationContext));
        }

        if (!PhoneUtil.IsValidNumber(parsedNumber))
        {
            return new ValidationResult(
                "Please enter a valid phone number for the selected country.",
                GetMemberNames(validationContext));
        }

        var regionCode = PhoneUtil.GetRegionCodeForNumber(parsedNumber);
        if (string.IsNullOrEmpty(regionCode) || string.Equals(regionCode, "ZZ", StringComparison.OrdinalIgnoreCase))
        {
            return new ValidationResult(
                "Please enter a phone number from a valid country or region.",
                GetMemberNames(validationContext));
        }

        var normalizedE164 = PhoneUtil.Format(parsedNumber, PhoneNumberFormat.E164);
        if (!string.Equals(phone, normalizedE164, StringComparison.Ordinal))
        {
            return new ValidationResult(
                "Phone number must be in canonical E.164 format (e.g., +919876543210 or +12133734253).",
                GetMemberNames(validationContext));
        }

        return ValidationResult.Success;
    }

    private static IEnumerable<string>? GetMemberNames(ValidationContext validationContext)
    {
        return string.IsNullOrEmpty(validationContext.MemberName)
            ? null
            : new[] { validationContext.MemberName };
    }
}
