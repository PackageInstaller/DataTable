namespace Exceptionless.Logging
{
	public class TraceExceptionlessLog : IExceptionlessLog
	{
		public LogLevel MinimumLogLevel { get; set; }

		public void Error(string message, string source = null, Exception exception = null)
		{
			_ = LogLevel.Error >= MinimumLogLevel;
		}

		public void Info(string message, string source = null)
		{
			_ = LogLevel.Info >= MinimumLogLevel;
		}

		public void Debug(string message, string source = null)
		{
			_ = LogLevel.Debug >= MinimumLogLevel;
		}

		public void Warn(string message, string source = null)
		{
			_ = LogLevel.Warn >= MinimumLogLevel;
		}

		public void Trace(string message, string source = null)
		{
			_ = LogLevel.Trace >= MinimumLogLevel;
		}

		public void Flush()
		{
		}
	}
}
