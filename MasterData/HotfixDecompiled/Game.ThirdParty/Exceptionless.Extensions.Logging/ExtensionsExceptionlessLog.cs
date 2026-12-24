namespace Exceptionless.Extensions.Logging
{
	public class ExtensionsExceptionlessLog : IExceptionlessLog
	{
		private readonly ILoggerFactory _loggerFactory;

		public Exceptionless.Logging.LogLevel MinimumLogLevel { get; set; }

		public ExtensionsExceptionlessLog(ILoggerFactory loggerFactory, Exceptionless.Logging.LogLevel minimumLogLevel = null)
		{
			_loggerFactory = loggerFactory;
			if (minimumLogLevel != null)
			{
				MinimumLogLevel = minimumLogLevel;
			}
		}

		public void Error(string message, string source = null, Exception exception = null)
		{
			if (!(Exceptionless.Logging.LogLevel.Error < MinimumLogLevel))
			{
				GetLogger(source).LogError(exception, message);
			}
		}

		public void Info(string message, string source = null)
		{
			if (!(Exceptionless.Logging.LogLevel.Info < MinimumLogLevel))
			{
				GetLogger(source).LogInformation(message);
			}
		}

		public void Debug(string message, string source = null)
		{
			if (!(Exceptionless.Logging.LogLevel.Debug < MinimumLogLevel))
			{
				GetLogger(source).LogDebug(message);
			}
		}

		public void Warn(string message, string source = null)
		{
			if (!(Exceptionless.Logging.LogLevel.Warn < MinimumLogLevel))
			{
				GetLogger(source).LogWarning(message);
			}
		}

		public void Trace(string message, string source = null)
		{
			if (!(Exceptionless.Logging.LogLevel.Trace < MinimumLogLevel))
			{
				GetLogger(source).LogDebug(message);
			}
		}

		private ILogger GetLogger(string source)
		{
			return _loggerFactory.CreateLogger(source ?? "Exceptionless");
		}

		public void Flush()
		{
		}
	}
}
