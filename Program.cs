using Celexsa.Utilities.Integrations;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 3. Enable Rate Limiter Middleware (must be after UseRouting)
app.UseRateLimiter();

// 4. Enable Forwarded Headers Middleware (must be after UseRouting and before UseAuthorization).
// Needed if Cloudflare or other reverse proxy is used to get the correct client IP address for rate limiting.
app.UseForwardedHeaders();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
