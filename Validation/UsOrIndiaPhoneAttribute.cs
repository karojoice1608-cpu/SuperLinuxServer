using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using PhoneNumbers;

namespace SuperLinuxServers.Validation;

/// <summary>
/// Validates that a phone number string is in strict E.164 format, passes
/// libphonenumber validation, and belongs strictly to the United States ("US")
/// or India ("IN") region. Null/whitespace values return success so [Required]
/// cleanly handles missing values.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class UsOrIndiaPhoneAttribute : ValidationAttribute
{
    private static readonly PhoneNumberUtil PhoneUtil = PhoneNumberUtil.GetInstance();
    private static readonly HashSet<string> AllowedRegions = new(StringComparer.OrdinalIgnoreCase) { "US", "IN" };
    private static readonly Regex E164Pattern = new(@"^\+[1-9]\d{6,14}$", RegexOptions.Compiled);

    public UsOrIndiaPhoneAttribute()
        : base("Please enter a valid US (+1) or India (+91) phone number in E.164 format.")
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
                "Phone number must be in valid E.164 format (e.g., +12133734253 or +919876543210).",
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
                "Phone number could not be parsed. Please enter a valid US (+1) or India (+91) number.",
                GetMemberNames(validationContext));
        }

        if (!PhoneUtil.IsValidNumber(parsedNumber))
        {
            return new ValidationResult(
                "Please enter a valid US (+1) or India (+91) phone number.",
                GetMemberNames(validationContext));
        }

        var regionCode = PhoneUtil.GetRegionCodeForNumber(parsedNumber);
        if (string.IsNullOrEmpty(regionCode) || !AllowedRegions.Contains(regionCode))
        {
            return new ValidationResult(
                "Only United States (+1) and India (+91) phone numbers are accepted.",
                GetMemberNames(validationContext));
        }

        var normalizedE164 = PhoneUtil.Format(parsedNumber, PhoneNumberFormat.E164);
        if (!string.Equals(phone, normalizedE164, StringComparison.Ordinal))
        {
            return new ValidationResult(
                "Phone number must be in canonical E.164 format (e.g., +12133734253 or +919876543210).",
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
