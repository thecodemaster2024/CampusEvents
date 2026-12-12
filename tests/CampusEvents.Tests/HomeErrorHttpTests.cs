using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Tests;

public class HomeErrorHttpTests
{
	private const string ExceptionPath = "/__tests/unexpected-error";
	internal const string ExceptionDetails = "Sensitive test exception details";

	[Theory]
	[InlineData("GET")]
	[InlineData("POST")]
	public async Task UnexpectedExceptionsReturnGenericNonCacheableErrorPage(string method)
	{
		using var logCapture = new HttpLogCapture();
		using var host = CreateHost(logCapture);
		using var client = host.CreateClient(new WebApplicationFactoryClientOptions
		{
			AllowAutoRedirect = false,
			BaseAddress = new Uri("https://localhost")
		});
		using var request = new HttpRequestMessage(
			new HttpMethod(method), $"{ExceptionPath}?private-query=HTTP_LOG_QUERY_SECRET");
		request.Headers.TryAddWithoutValidation("Cookie", "lesson-session=HTTP_LOG_COOKIE_SECRET");
		if (method == "POST")
		{
			request.Content = new StringContent(
				"Password=HTTP_LOG_PASSWORD_SECRET&__RequestVerificationToken=HTTP_LOG_TOKEN_SECRET&Roster=HTTP_LOG_ROSTER_SECRET",
				System.Text.Encoding.UTF8,
				"application/x-www-form-urlencoded");
		}

		using var response = await client.SendAsync(request);
		var content = await response.Content.ReadAsStringAsync();

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.Contains("Something went wrong", content);
		Assert.Contains("Please try again later.", content);
		Assert.Contains("role=\"alert\"", content);
		Assert.Contains("href=\"/Events\"", content);
		Assert.Contains("Reference:", content);
		Assert.DoesNotContain(ExceptionDetails, content);
		Assert.Contains("no-store", response.Headers.CacheControl?.ToString()?.ToLowerInvariant());

		var logEntry = Assert.Single(logCapture.Messages);
		Assert.Contains($"Method: {method}", logEntry);
		Assert.Contains($"Path: {ExceptionPath}", logEntry);
		Assert.Contains("StatusCode: 500", logEntry);
		Assert.Contains("Duration:", logEntry);
		Assert.DoesNotContain("HTTP_LOG_QUERY_SECRET", logEntry);
		Assert.DoesNotContain("HTTP_LOG_COOKIE_SECRET", logEntry);
		Assert.DoesNotContain("HTTP_LOG_PASSWORD_SECRET", logEntry);
		Assert.DoesNotContain("HTTP_LOG_TOKEN_SECRET", logEntry);
		Assert.DoesNotContain("HTTP_LOG_ROSTER_SECRET", logEntry);
	}

	[Fact]
	public async Task HttpLoggingCapturesNormalGetStatus()
	{
		using var logCapture = new HttpLogCapture();
		using var host = CreateHost(logCapture);
		using var client = host.CreateClient(new WebApplicationFactoryClientOptions
		{
			AllowAutoRedirect = false,
			BaseAddress = new Uri("https://localhost")
		});

		using var response = await client.GetAsync("/Home/Index");
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);

		var logEntry = Assert.Single(logCapture.Messages);
		Assert.Contains("Method: GET", logEntry);
		Assert.Contains("StatusCode: 200", logEntry);
		Assert.Contains("Duration:", logEntry);
	}

	private static WebApplicationFactory<Program> CreateHost(HttpLogCapture logCapture)
	{
		return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
		{
			builder.UseEnvironment("Production");
			builder.UseSetting(
				"ConnectionStrings:DefaultConnection",
				"Server=(localdb)\\MSSQLLocalDB;Database=CampusEventsErrorTests;Integrated Security=True;TrustServerCertificate=True");

			string solutionRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
			builder.UseContentRoot(Path.Combine(solutionRoot, "src", "CampusEvents"));
			builder.ConfigureAppConfiguration((_, configuration) =>
				configuration.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["Logging:LogLevel:Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware"] = "Information"
				}));
			builder.ConfigureLogging(logging => logging.AddProvider(logCapture));
			builder.ConfigureTestServices(services =>
				services.AddControllersWithViews().AddApplicationPart(typeof(TestUnexpectedErrorController).Assembly));
		});
	}
}

[Route("/__tests/unexpected-error")]
public sealed class TestUnexpectedErrorController : Controller
{
	[AcceptVerbs("GET", "POST")]
	public IActionResult Index()
	{
		throw new InvalidOperationException(HomeErrorHttpTests.ExceptionDetails);
	}
}
