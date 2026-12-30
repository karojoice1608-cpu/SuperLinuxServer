Step 1 :

Install MailKit via Nuget
Install MimeKit via Nuget

******************

Step 2 : Program.cs

using Celexsa.Utilities.Integrations;
using System.Threading.RateLimiting;



// 1. Configure SmtpOptions and register IEmailService
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

// 2. Register Rate Limiter
builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

	// Limit to 3 submissions per 5 minutes per IP address
	options.AddPolicy("InquiryLimit", httpContext =>
			RateLimitPartition.GetFixedWindowLimiter(
					partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
					factory: _ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = 3,
						Window = TimeSpan.FromMinutes(5),
						QueueLimit = 0 // Immediately reject excess requests
					}));
});


app.UseRouting();

// 3. Enable Rate Limiter Middleware (must be after UseRouting)
app.UseRateLimiter();

// 4. Enable Forwarded Headers Middleware (must be after UseRouting and before UseAuthorization).
// Needed if Cloudflare or other reverse proxy is used to get the correct client IP address for rate limiting.
app.UseForwardedHeaders();

app.UseAuthorization();


******************
Step 3 : Controller

using Celexsa.Utilities.Integrations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;


    private readonly IEmailService _emailService;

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





    [HttpPost]
    [Route("Home/SubmitInquiry")]
	  [ValidateAntiForgeryToken]
	  [EnableRateLimiting("InquiryLimit")]



	         //Validate each form field to ensure they are not maliciously crafted


        //Call Email code
        //Send email to company
        //send thank you email to user.

********************

Step 4 : Changes in appSettings / development / production 

********************

Step 5 : Create templates and use it in AppConstants.cs

*********************
      


