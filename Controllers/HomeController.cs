using Celexsa.Utilities.Integrations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SuperLinuxServers.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using SuperLinuxServers.Validation;

namespace SuperLinuxServers.Controllers;

public class InquirySubmissionRequest
{
    public string? FormType { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    [Required(ErrorMessage = "Phone number is required.")]
    [UsOrIndiaPhone]
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Message { get; set; }
    public bool? MarketingConsent { get; set; }
    public Dictionary<string, string>? ExtraFields { get; set; }
}

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;
    private readonly IEmailService _emailService;

    private bool smtpSent = false;
    private string companyEmail = AppConstants.DefaultCompanyEmail;
    private string formLabel = "Website Inquiry";

	  public HomeController(
        ILogger<HomeController> logger,
        IConfiguration config,
        IWebHostEnvironment env,
        IEmailService emailService)
    {
        _logger = logger;
        _config = config;
        _env = env;
        _emailService = emailService;
    }

    public IActionResult Index()
    {
        return View("DedicatedServers");
    }

    [Route("Contact")]
    [Route("Contact.aspx")]
    public IActionResult Contact(string? service = null, string? specs = null, string? price = null, string? currency = null, string? billing = null)
    {
        if (!string.IsNullOrWhiteSpace(specs))
        {
            var cur = string.Equals(currency, "USD", StringComparison.OrdinalIgnoreCase) ? "USD" : "INR";
            var sym = cur == "USD" ? "$" : "₹";
            var periodWord = string.Equals(billing, "yearly", StringComparison.OrdinalIgnoreCase) ? "year" : "month";
            var rateLine = string.Empty;

            if (!string.IsNullOrWhiteSpace(price) &&
                decimal.TryParse(price, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var parsedPrice))
            {
                var formatted = cur == "USD"
                    ? parsedPrice.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("en-US"))
                    : Math.Round(parsedPrice).ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("en-IN"));
                rateLine = $"\nEstimated Rate: {sym}{formatted}/{periodWord} ({cur})";
            }

            ViewBag.PrefilledService = service ?? "Dedicated";
            ViewBag.PrefilledMessage = $"Hello SuperLinuxServers team,\n\nI configured/selected: {specs}.{rateLine}\nPlease share provisioning details and deployment quote.";
        }
        return View();
    }

    [Route("DedicatedServers")]
    [Route("dedicated-servers")]
    [Route("DedicatedServers.aspx")]
    public IActionResult DedicatedServers()
    {
        return View();
    }

    [Route("ServerManagement")]
    [Route("server-management")]
    [Route("ServerManagement.aspx")]
    public IActionResult ServerManagement()
    {
        return View();
    }

    [Route("ServerMigration")]
    [Route("server-migration")]
    [Route("ServerMigration.aspx")]
    public IActionResult ServerMigration()
    {
        return View();
    }

    [Route("Privacy")]
    public IActionResult Privacy()
    {
        return View();
    }

    [Route("Terms")]
    public IActionResult Terms()
    {
        return View();
    }

    [HttpPost]
    [Route("Home/SubmitInquiry")]
	  [ValidateAntiForgeryToken]
	  [EnableRateLimiting("InquiryLimit")]
	  public async Task<IActionResult> SubmitInquiry([FromBody] InquirySubmissionRequest request)
    {
        if (request == null)
        {
            return BadRequest(new { success = false, error = "Invalid request payload." });
        }

        // Validate each form field to ensure they are properly formatted and not maliciously crafted
        var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        static bool HasControlChars(string value, bool allowNewLines = false)
        {
            foreach (var ch in value)
            {
                if (ch == '\0') return true;
                if (allowNewLines && (ch == '\r' || ch == '\n' || ch == '\t')) continue;
                if (char.IsControl(ch)) return true;
            }
            return false;
        }

        static bool ContainsDangerousContent(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(
                value,
                @"<\s*/?\s*(script|iframe|object|embed|svg|style|link|meta|img|form)\b|javascript\s*:|vbscript\s*:|data\s*:\s*text/html|on(error|load|click|mouseover|focus|submit)\s*=",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        // Trim top-level fields
        var formType = string.IsNullOrWhiteSpace(request.FormType) ? "Website Inquiry" : request.FormType.Trim();
        var fullName = request.FullName?.Trim() ?? string.Empty;
        var email = request.Email?.Trim() ?? string.Empty;
        var phone = request.Phone?.Trim() ?? string.Empty;
        var company = request.Company?.Trim() ?? string.Empty;
        var message = request.Message?.Trim() ?? string.Empty;

        // 1. FormType validation
        var allowedFormTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Website Inquiry",
            "Linux Server Contact Enquiry",
            "Linux Server Direct Setup Enquiry",
            "Server Management Callback Request",
            "Server Migration Request"
        };
        if (formType.Length > 100 || HasControlChars(formType) || !allowedFormTypes.Contains(formType))
        {
            errors["FormType"] = "Invalid form type.";
        }

        // 2. FullName validation (required on all forms) — uses CommonFuncs.CheckValidTextEntry
        if (!CommonFuncs.CheckValidTextEntry(fullName, "Full Name", out var fullNameErr))
        {
            errors["FullName"] = fullNameErr;
        }
        else if (fullName.Length < 2 || fullName.Length > 100)
        {
            errors["FullName"] = "Full name must be between 2 and 100 characters.";
        }
        else if (HasControlChars(fullName) || ContainsDangerousContent(fullName) ||
                 fullName.Contains('<') || fullName.Contains('>') ||
                 !System.Text.RegularExpressions.Regex.IsMatch(fullName, @"^[\p{L}\p{M} .,'’-]+$"))
        {
            errors["FullName"] = "Full name contains invalid characters.";
        }

        // 3. Email validation (required on all forms) — uses CommonFuncs.CheckValidTextEntry + CommonFuncs.EmailValidation
        if (!CommonFuncs.CheckValidTextEntry(email, "Email", out var emailErr))
        {
            errors["Email"] = emailErr;
        }
        else if (email.Length > 150 || HasControlChars(email) || ContainsDangerousContent(email) ||
                 (!CommonFuncs.EmailValidation(email) &&
                  (!MailAddress.TryCreate(email, out var parsedEmail) ||
                   !string.Equals(parsedEmail.Address, email, StringComparison.OrdinalIgnoreCase) ||
                   !System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))))
        {
            errors["Email"] = "Please enter a valid email address.";
        }

        // 4. Phone validation (required on all forms) — driven by [Required] and [UsOrIndiaPhone] DataAnnotations
        if (ModelState.TryGetValue(nameof(InquirySubmissionRequest.Phone), out var phoneState) &&
            phoneState.Errors.Count > 0)
        {
            var firstPhoneError = phoneState.Errors
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(msg => !string.IsNullOrWhiteSpace(msg));
            errors["Phone"] = firstPhoneError ?? "Please enter a valid US (+1) or India (+91) phone number in E.164 format.";
        }
        else if (HasControlChars(phone))
        {
            errors["Phone"] = "Phone number contains invalid characters.";
        }

        // 5. Company validation (optional)
        if (!string.IsNullOrEmpty(company))
        {
            if (company.Length < 2 || company.Length > 150)
            {
                errors["Company"] = "Company name must be between 2 and 150 characters.";
            }
            else if (HasControlChars(company) || ContainsDangerousContent(company) ||
                     company.Contains('<') || company.Contains('>'))
            {
                errors["Company"] = "Company name contains invalid characters.";
            }
        }

        // 6. Message validation (required for Contact and Server Management forms) — uses CommonFuncs.CheckValidTextEntry
        var messageRequired =
            string.Equals(formType, "Linux Server Contact Enquiry", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(formType, "Server Management Callback Request", StringComparison.OrdinalIgnoreCase);

        if (messageRequired && !CommonFuncs.CheckValidTextEntry(message, "Message", out var messageErr))
        {
            errors["Message"] = messageErr;
        }
        else if (!string.IsNullOrEmpty(message))
        {
            if (message.Length > 4000)
            {
                errors["Message"] = "Message must not exceed 4000 characters.";
            }
            else if (HasControlChars(message, allowNewLines: true) || ContainsDangerousContent(message))
            {
                errors["Message"] = "Message contains invalid or unsafe content.";
            }
        }

        // 7. ExtraFields validation (Server Management & Server Migration specific fields)
        var normalizedExtraFields = new Dictionary<string, string>(StringComparer.Ordinal);
        if (request.ExtraFields != null)
        {
            if (request.ExtraFields.Count > 20)
            {
                errors["ExtraFields"] = "Too many additional fields submitted.";
            }
            else
            {
                var allowedHostedOn = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "SuperLinuxServer", "AWS", "DigitalOcean", "Hetzner", "Linode / Akamai", "Other / On-Premise"
                };
                var allowedSupportLevels = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Essential", "Business", "Complete", "Custom"
                };
                var allowedServerTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Shared hosting", "VPS", "Cloud Server", "Dedicated Server", "Other"
                };
                var allowedPlatforms = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Linux", "Windows", "Not sure"
                };
                var allowedEmailMoved = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Yes", "No", "Not sure"
                };

                foreach (var kv in request.ExtraFields)
                {
                    var key = kv.Key?.Trim() ?? string.Empty;
                    var val = kv.Value?.Trim() ?? string.Empty;

                    if (string.IsNullOrEmpty(key) || key.Length > 60 || HasControlChars(key) ||
                        key.Contains('<') || key.Contains('>') || ContainsDangerousContent(key))
                    {
                        errors["ExtraFields"] = "Invalid additional field name.";
                        break;
                    }

                    if (string.IsNullOrEmpty(val))
                    {
                        continue;
                    }

                    if (val.Length > 500 || HasControlChars(val) ||
                        val.Contains('<') || val.Contains('>') || ContainsDangerousContent(val))
                    {
                        errors[key] = $"{key} contains invalid or unsafe content.";
                        continue;
                    }

                    switch (key)
                    {
                        case "Server Hosted On":
                            if (!allowedHostedOn.Contains(val))
                                errors[key] = "Please select a valid hosting provider.";
                            break;
                        case "Support Level":
                            if (!allowedSupportLevels.Contains(val))
                                errors[key] = "Please select a valid support level.";
                            break;
                        case "Current Host / Provider":
                            if (val.Length > 150)
                                errors[key] = "Current host or provider must not exceed 150 characters.";
                            break;
                        case "Current Server Type":
                            if (!allowedServerTypes.Contains(val))
                                errors[key] = "Please select a valid current server type.";
                            break;
                        case "Platform":
                            if (!allowedPlatforms.Contains(val))
                                errors[key] = "Please select a valid platform.";
                            break;
                        case "Number of Websites":
                            if (!System.Text.RegularExpressions.Regex.IsMatch(val, @"^\d+$") ||
                                val.Length > 6 ||
                                CommonFuncs.ConvertintNumber(val) < 1 ||
                                CommonFuncs.ConvertintNumber(val) > 100000)
                                errors[key] = "Number of websites must be a whole number between 1 and 100,000.";
                            break;
                        case "Approximate Data Size (GB)":
                            if (!System.Text.RegularExpressions.Regex.IsMatch(val, @"^\d+(\.\d{1,2})?\s*(MB|GB|TB)?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase) ||
                                (decimal.TryParse(System.Text.RegularExpressions.Regex.Match(val, @"^\d+(\.\d{1,2})?").Value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var sizeVal) && sizeVal <= 0))
                                errors[key] = "Approximate data size must be a positive number (e.g. 15 or 15 GB).";
                            break;
                        case "Need Email Moved":
                            if (!allowedEmailMoved.Contains(val))
                                errors[key] = "Please select Yes, No, or Not sure for email migration.";
                            break;
                        case "Preferred Switch Date":
                            if (!CommonFuncs.IsValidDate(val) ||
                                !DateOnly.TryParseExact(val, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var switchDate))
                                errors[key] = "Please provide a valid preferred switch date (YYYY-MM-DD).";
                            else if (switchDate < DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)) || switchDate > DateOnly.FromDateTime(DateTime.UtcNow.AddYears(5)))
                                errors[key] = "Preferred switch date must be today or within the next 5 years.";
                            break;
                    }

                    normalizedExtraFields[key] = val;
                }
            }
        }

        // Enforce form-specific required ExtraFields
        if (string.Equals(formType, "Server Management Callback Request", StringComparison.OrdinalIgnoreCase))
        {
            if (!normalizedExtraFields.ContainsKey("Server Hosted On") && !errors.ContainsKey("Server Hosted On"))
                errors["Server Hosted On"] = "Please specify where your server is hosted.";
        }
        else if (string.Equals(formType, "Server Migration Request", StringComparison.OrdinalIgnoreCase))
        {
            if (!normalizedExtraFields.ContainsKey("Current Server Type") && !errors.ContainsKey("Current Server Type"))
                errors["Current Server Type"] = "Please select your current server type.";
            if (!normalizedExtraFields.ContainsKey("Platform") && !errors.ContainsKey("Platform"))
                errors["Platform"] = "Please select your platform.";
            if (!normalizedExtraFields.ContainsKey("Need Email Moved") && !errors.ContainsKey("Need Email Moved"))
                errors["Need Email Moved"] = "Please specify whether you need email moved.";
        }

        if (errors.Count > 0)
        {
            return BadRequest(new
            {
                success = false,
                error = errors.Values.First(),
                errors
            });
        }

        // Persist sanitized/trimmed values
        request.FormType = formType;
        request.FullName = fullName;
        request.Email = email;
        request.Phone = phone;
        request.Company = company;
        request.Message = message;
        request.ExtraFields = normalizedExtraFields;

        // Call Email code (sends company inquiry email + customer thank-you email)
        await SendInquiryEmailFromForm(request);

        // Persist inquiry record locally in App_Data/inquiries.jsonl
        try
        {
            var dataDir = Path.Combine(_env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataDir);
            var logEntry = JsonSerializer.Serialize(new
            {
                timestampUtc = DateTime.UtcNow,
                targetEmail = companyEmail,
                request.FormType,
                request.FullName,
                request.Email,
                request.Phone,
                request.Company,
                marketingConsent = request.MarketingConsent == true ? "Yes" : "No",
                request.ExtraFields,
                request.Message
            });
            await System.IO.File.AppendAllTextAsync(Path.Combine(dataDir, "inquiries.jsonl"), logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not write inquiry log file.");
        }


        _logger.LogInformation("Inquiry ({FormType}) from {Name} <{Email}> processed for {CompanyEmail} (SMTP sent: {SmtpSent})",
            formLabel, request.FullName, request.Email, companyEmail, smtpSent);

        return Ok(new
        {
            success = true,
            companyEmail,
            smtpSent
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task SendInquiryEmailFromForm(InquirySubmissionRequest request)
    {
        companyEmail = _config["EmailSettings:CompanyEmail"] ?? AppConstants.DefaultCompanyEmail;
        var salesEmail = _config["EmailSettings:SalesEmail"];
        var supportPhone = "+91 7401 6666 33";
        var baseUrl = _config["App:BaseUrl"] ?? "https://www.SuperLinuxServers.com";

        var fullName = request.FullName ?? string.Empty;
        var customerEmail = request.Email ?? string.Empty;
        var phone = string.IsNullOrWhiteSpace(request.Phone) ? "Not provided" : request.Phone;
        var company = string.IsNullOrWhiteSpace(request.Company) ? "Not provided" : request.Company;
        var rawMessage = string.IsNullOrWhiteSpace(request.Message) ? "No additional message provided." : request.Message;
        var marketingConsentText = request.MarketingConsent == true ? "Yes" : "No";

        formLabel = string.IsNullOrWhiteSpace(request.FormType) ? "Website Inquiry" : request.FormType;
        var submittedOn = DateTime.UtcNow.ToString("dd MMM yyyy, HH:mm") + " UTC";

        // Build encoded ExtraFields HTML rows
        var extraRowsBuilder = new StringBuilder();
        if (request.ExtraFields != null)
        {
            foreach (var kv in request.ExtraFields)
            {
                if (string.IsNullOrWhiteSpace(kv.Value)) continue;
                var encodedKey = System.Net.WebUtility.HtmlEncode(kv.Key);
                var encodedVal = System.Net.WebUtility.HtmlEncode(kv.Value);
                extraRowsBuilder.AppendLine(
                    $"<tr>" +
                    $"<td valign=\"top\" style=\"padding: 10px 14px; font-size: 13px; font-weight: 600; color: #553B40; background-color: #FAF6F7; border-bottom: 1px solid #E2E8F0;\">{encodedKey}</td>" +
                    $"<td valign=\"top\" style=\"padding: 10px 14px; font-size: 13px; color: #0F172A; border-bottom: 1px solid #E2E8F0;\">{encodedVal}</td>" +
                    $"</tr>");
            }
        }

        string ApplyTemplate(string templateContent)
        {
            return templateContent
                .Replace("{FormType}", System.Net.WebUtility.HtmlEncode(formLabel))
                .Replace("{FullName}", System.Net.WebUtility.HtmlEncode(fullName))
                .Replace("{Email}", System.Net.WebUtility.HtmlEncode(customerEmail))
                .Replace("{Phone}", System.Net.WebUtility.HtmlEncode(phone))
                .Replace("{Company}", System.Net.WebUtility.HtmlEncode(company))
                .Replace("{Message}", System.Net.WebUtility.HtmlEncode(rawMessage).Replace("\r\n", "<br />").Replace("\n", "<br />"))
                .Replace("{MarketingConsent}", System.Net.WebUtility.HtmlEncode(marketingConsentText))
                .Replace("{ExtraFieldsHtml}", extraRowsBuilder.ToString())
                .Replace("{SubmittedOn}", System.Net.WebUtility.HtmlEncode(submittedOn))
                .Replace("{CompanyEmail}", System.Net.WebUtility.HtmlEncode(companyEmail))
                .Replace("{SupportPhone}", System.Net.WebUtility.HtmlEncode(supportPhone))
                .Replace("{BaseUrl}", System.Net.WebUtility.HtmlEncode(baseUrl));
        }

        // 1. Send Company Inquiry Email
        var companyTemplatePath = Path.Combine(_env.ContentRootPath, AppConstants.HTML_Email_Inquiry_Company);
        var companyTemplate = CommonFuncs.ReadFileContent(companyTemplatePath);
        string companyHtmlBody;
        if (!string.IsNullOrWhiteSpace(companyTemplate))
        {
            companyHtmlBody = ApplyTemplate(companyTemplate);
        }
        else
        {
            var bodyBuilder = new StringBuilder();
            bodyBuilder.AppendLine($"New {formLabel} from SuperLinuxServers");
            bodyBuilder.AppendLine("----------------------------------------");
            bodyBuilder.AppendLine($"Full Name: {fullName}");
            bodyBuilder.AppendLine($"Email:     {customerEmail}");
            bodyBuilder.AppendLine($"Phone:     {phone}");
            bodyBuilder.AppendLine($"Company:   {company}");
            if (request.ExtraFields != null)
            {
                foreach (var kv in request.ExtraFields)
                {
                    if (!string.IsNullOrWhiteSpace(kv.Value))
                        bodyBuilder.AppendLine($"{kv.Key}: {kv.Value}");
                }
            }
            bodyBuilder.AppendLine();
            bodyBuilder.AppendLine("Details / Message:");
            bodyBuilder.AppendLine(rawMessage);
            companyHtmlBody = System.Net.WebUtility.HtmlEncode(bodyBuilder.ToString())
                .Replace("\r\n", "<br />").Replace("\n", "<br />");
        }

        var nowText = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var companySubject = (_config["EmailSettings:Subject_Company"] ?? AppConstants.DefaultEmailSubjectCompany)
            .Replace("{now}", nowText)
            .Replace("{formLabel}", formLabel)
            .Replace("{FullName}", fullName)
            .Replace("{fullName}", fullName);

        smtpSent = await _emailService.SendAsync(
            fullName,
            [companyEmail],
            companySubject,
            companyHtmlBody,
            bcc: !string.IsNullOrWhiteSpace(salesEmail) ? [salesEmail] : null,
            replyToList: [new MailAddress(customerEmail, fullName)]);

        // 2. Send Customer Thank-You Email
        var thankYouTemplatePath = Path.Combine(_env.ContentRootPath, AppConstants.HTML_Email_ThankYou_Customer);
        var thankYouTemplate = CommonFuncs.ReadFileContent(thankYouTemplatePath);
        if (!string.IsNullOrWhiteSpace(thankYouTemplate))
        {
            var customerHtmlBody = ApplyTemplate(thankYouTemplate);
            var customerSubject = (_config["EmailSettings:Subject_User"] ?? AppConstants.DefaultEmailSubjectUser)
                .Replace("{FullName}", fullName)
                .Replace("{fullName}", fullName)
                .Replace("{formLabel}", formLabel)
                .Replace("{now}", nowText);

            await _emailService.SendAsync(
                _config["Smtp:FromName"] ?? "Super Linux Servers",
                [customerEmail],
                customerSubject,
                customerHtmlBody);
        }
        else
        {
            _logger.LogWarning("Customer thank-you email template not found at {Path}.", thankYouTemplatePath);
        }
    }
}
