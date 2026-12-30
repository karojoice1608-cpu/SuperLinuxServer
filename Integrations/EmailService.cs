using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text;
using MailAddress = System.Net.Mail.MailAddress;

namespace Celexsa.Utilities.Integrations;

/// Bound from the "Smtp" configuration section. Password comes from user-secrets in dev
/// (Smtp:Password) — never from appsettings.json. An empty Host disables sending entirely.
public class SmtpOptions
{
	public string Host { get; set; } = string.Empty;
	public int Port { get; set; } = 587;
	/// true (default) for STARTTLS on port 587; set false to auto-negotiate (e.g. implicit TLS on 465).
	public bool UseStartTls { get; set; } = true;
	public string Username { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;
	/// The sender address. For SES this must be an SES-verified identity. Falls back to
	/// Username when left empty (works for servers where the login is the mailbox).
	public string FromEmail { get; set; } = string.Empty;
	public string FromName { get; set; } = "Super Linux Server";
	public string DevEmailOutputFolder { get; set; } = string.Empty;
}

public sealed record EmailAttachment(string FilePath);

public interface IEmailService
{
	bool IsConfigured { get; }

	/// Sends one message to all recipients. Never throws — failures are logged so that a mail
	/// outage can't break password reset, submissions, or mentor reviews.
	Task<bool> SendAsync(
		string fromName,
		IReadOnlyCollection<string> to,
		string subject,
		string htmlBody,
		IReadOnlyCollection<string>? bcc = null,
		IReadOnlyCollection<EmailAttachment>? attachments = null,
		IReadOnlyCollection<MailAddress>? replyToList = null);
}

public class SmtpEmailService(
	IOptions<SmtpOptions> options,
	ILogger<SmtpEmailService> logger,
	IHostEnvironment environment) : IEmailService
{
	public bool IsConfigured => !string.IsNullOrWhiteSpace(options.Value.Host);

	public async Task<bool> SendAsync(
		string fromName,
		IReadOnlyCollection<string> to,
		string subject,
		string htmlBody,
		IReadOnlyCollection<string>? bcc = null,
		IReadOnlyCollection<EmailAttachment>? attachments = null,
		IReadOnlyCollection<MailAddress>? replyToList = null)
	{
		var opts = options.Value;
		if (environment.IsDevelopment() && string.IsNullOrWhiteSpace(opts.DevEmailOutputFolder))
		{
			logger.LogError("Email '{Subject}' not saved: Smtp:DevEmailOutputFolder is not configured.", subject);
			return false;
		}
		if (!environment.IsDevelopment() && !IsConfigured)
		{
			logger.LogWarning("Email '{Subject}' not sent: Smtp:Host is not configured.", subject);
			return false;
		}
		if (to.Count == 0 && (bcc is null || bcc.Count == 0))
		{
			logger.LogWarning("Email '{Subject}' not sent: no recipients.", subject);
			return false;
		}

		var fromEmail = string.IsNullOrWhiteSpace(opts.FromEmail) ? opts.Username : opts.FromEmail;
		if (!fromEmail.Contains('@'))
		{
			logger.LogError(
					"Email '{Subject}' not sent: no valid sender address. Smtp:FromEmail is empty and Smtp:Username is not an email address, " +
					"so the SMTP server would reject MAIL FROM. Set Smtp:FromEmail (for Amazon SES it must be an SES-verified identity).",
					subject);
			return false;
		}

		try
		{
			var vFromName = string.IsNullOrWhiteSpace(fromName) ? opts.FromName : fromName;
			var message = new MimeMessage();
			message.From.Add(new MailboxAddress(vFromName, fromEmail));
			foreach (var address in to)
				message.To.Add(MailboxAddress.Parse(address));
			if (bcc is not null)
			{
				foreach (var address in bcc)
					message.Bcc.Add(MailboxAddress.Parse(address));
			}
			if (replyToList is not null)
			{
				foreach (var address in replyToList)
					message.ReplyTo.Add(new MailboxAddress(address.DisplayName, address.Address));
			}
			message.Subject = subject;

			var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
			if (attachments is not null)
			{
				foreach (var attachment in attachments)
					bodyBuilder.Attachments.Add(attachment.FilePath);
			}
			message.Body = bodyBuilder.ToMessageBody();

			if (environment.IsDevelopment())
			{
				//	StringBuilder LocalEmail = new StringBuilder();
				//	LocalEmail.Append("From: " + vFromName + " <" + fromEmail + "><br/>");
				//	LocalEmail.Append("To: " + string.Join(", ", to) + "<br/>");
				//	if(bcc != null)
				//	{
				//		LocalEmail.Append("BCC: " + string.Join(", ", bcc) + "<br/>");
				//	}
				//	if (replyToList != null)
				//	{
				//		LocalEmail.Append("Reply-To: " + string.Join(", ", replyToList.Select(r => $"{r.DisplayName} <{r.Address}>")) + "<br/>");
				//	}
				//	LocalEmail.Append("Subject: " + subject + "<hr/>");
				//	LocalEmail.Append("Message: " + subject + "<br/>");

				Directory.CreateDirectory(opts.DevEmailOutputFolder);
				var fileName = $"{DateTime.Now:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}.html";
				var filePath = Path.Combine(opts.DevEmailOutputFolder, fileName);
				await using var file = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, useAsync: true);
				await message.WriteToAsync(file);
				logger.LogInformation("Saved development email '{Subject}' to {FilePath}.", subject, filePath);
				return false;
			}

			using var client = new SmtpClient();
			client.Timeout = 15_000;
			await client.ConnectAsync(opts.Host, opts.Port, opts.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);
			if (!string.IsNullOrEmpty(opts.Username))
				await client.AuthenticateAsync(opts.Username, opts.Password);
			await client.SendAsync(new SmtpSendRequest(message));
			await client.DisconnectAsync(quit: true);

			logger.LogInformation(
				"Sent email '{Subject}' to {RecipientCount} recipient(s).",
				subject,
				to.Count + (bcc?.Count ?? 0));
			return true;
		}
		catch (Exception ex)
		{
			logger.LogError(
				ex,
				"Failed to send email '{Subject}' to {Recipients}.",
				subject,
				string.Join(", ", to.Concat(bcc ?? Array.Empty<string>())));
			return false;
		}
	}
}