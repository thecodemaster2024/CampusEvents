using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Tests;

internal sealed class HttpLogCapture : ILoggerProvider
{
	private const string HttpLoggingCategory = "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware";
	private readonly ConcurrentQueue<string> _messages = new();
	private readonly ConcurrentQueue<string> _allMessages = new();

	public IReadOnlyCollection<string> Messages => _messages.ToArray();
	public IReadOnlyCollection<string> AllMessages => _allMessages.ToArray();

	public ILogger CreateLogger(string categoryName)
	{
		return new CaptureLogger(this, categoryName);
	}

	public void Dispose()
	{
	}

	private void Write(string categoryName, LogLevel logLevel, string message)
	{
		if (logLevel >= LogLevel.Information)
		{
			_allMessages.Enqueue($"{categoryName}: {message}");

			if (categoryName == HttpLoggingCategory)
			{
				_messages.Enqueue(message);
			}
		}
	}

	private sealed class CaptureLogger : ILogger
	{
		private readonly HttpLogCapture _capture;
		private readonly string _categoryName;

		public CaptureLogger(HttpLogCapture capture, string categoryName)
		{
			_capture = capture;
			_categoryName = categoryName;
		}

		public IDisposable? BeginScope<TState>(TState state) where TState : notnull
		{
			return NullScope.Instance;
		}

		public bool IsEnabled(LogLevel logLevel)
		{
			return logLevel >= LogLevel.Information;
		}

		public void Log<TState>(
			LogLevel logLevel,
			EventId eventId,
			TState state,
			Exception? exception,
			Func<TState, Exception?, string> formatter)
		{
			if (IsEnabled(logLevel))
			{
				_capture.Write(_categoryName, logLevel, formatter(state, exception));
			}
		}
	}

	private sealed class NullScope : IDisposable
	{
		public static NullScope Instance { get; } = new();

		public void Dispose()
		{
		}
	}
}
