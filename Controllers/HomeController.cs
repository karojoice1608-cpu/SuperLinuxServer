using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SuperLinuxServers.Models;

namespace SuperLinuxServers.Controllers;

public class InquirySubmissionRequest
{
    public string? FormType { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Message { get; set; }
    public Dictionary<string, string>? ExtraFields { get; set; }
}

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public HomeController(ILogger<HomeController> logger, IConfiguration config, IWebHostEnvironment env)
    {
        _logger = logger;
        _config = config;
        _env = env;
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
    public async Task<IActionResult> SubmitInquiry([FromBody] InquirySubmissionRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new { success = false, error = "Full name and email are required." });
        }

        var companyEmail = _config["EmailSettings:CompanyEmail"] ?? "contact@superlinuxservers.com";
        var formLabel = string.IsNullOrWhiteSpace(request.FormType) ? "Website Inquiry" : request.FormType;

        var bodyBuilder = new StringBuilder();
        bodyBuilder.AppendLine($"New {formLabel} from SuperLinuxServers");
        bodyBuilder.AppendLine("----------------------------------------");
        bodyBuilder.AppendLine($"Full Name: {request.FullName}");
        bodyBuilder.AppendLine($"Email:     {request.Email}");
        if (!string.IsNullOrWhiteSpace(request.Phone))
            bodyBuilder.AppendLine($"Phone:     {request.Phone}");
        if (!string.IsNullOrWhiteSpace(request.Company))
            bodyBuilder.AppendLine($"Company:   {request.Company}");
        if (request.ExtraFields != null)
        {
            foreach (var kv in request.ExtraFields)
            {
                if (!string.IsNullOrWhiteSpace(kv.Value))
                    bodyBuilder.AppendLine($"{kv.Key}: {kv.Value}");
            }
        }
        if (!string.IsNullOrWhiteSpace(request.Message))
        {
            bodyBuilder.AppendLine();
            bodyBuilder.AppendLine("Details / Message:");
            bodyBuilder.AppendLine(request.Message);
        }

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
                request.ExtraFields,
                request.Message
            });
            await System.IO.File.AppendAllTextAsync(Path.Combine(dataDir, "inquiries.jsonl"), logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not write inquiry log file.");
        }

        // Send via SMTP if configured in appsettings.json -> EmailSettings
        var smtpSent = false;
        var smtpHost = _config["EmailSettings:SmtpHost"];
        if (!string.IsNullOrWhiteSpace(smtpHost))
        {
            try
            {
                var smtpPort = _config.GetValue<int?>("EmailSettings:SmtpPort") ?? 587;
                var enableSsl = _config.GetValue<bool?>("EmailSettings:EnableSsl") ?? true;
                var smtpUser = _config["EmailSettings:SmtpUsername"] ?? "";
                var smtpPass = _config["EmailSettings:SmtpPassword"] ?? "";
                var fromEmail = _config["EmailSettings:FromEmail"] ?? companyEmail;
                var fromName = _config["EmailSettings:FromName"] ?? "SuperLinuxServers";

                using var mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, fromName);
                mail.To.Add(companyEmail);
                mail.ReplyToList.Add(new MailAddress(request.Email, request.FullName));
                mail.Subject = $"[SuperLinuxServers] {formLabel} - {request.FullName}";
                mail.Body = bodyBuilder.ToString();

                using var client = new SmtpClient(smtpHost, smtpPort);
                client.EnableSsl = enableSsl;
                if (!string.IsNullOrWhiteSpace(smtpUser))
                {
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass);
                }
                await client.SendMailAsync(mail);
                smtpSent = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SMTP delivery failed for inquiry from {Email}", request.Email);
            }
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
}
