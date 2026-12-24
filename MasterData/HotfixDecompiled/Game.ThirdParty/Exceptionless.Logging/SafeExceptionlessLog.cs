namespace Exceptionless.Logging
{
	public class SafeExceptionlessLog : IExceptionlessLog, IDisposable
	{
		private readonly IExceptionlessLog _log;

		private readonly IExceptionlessLog _fallbackLog;

		private LogLevel _logLevel;

		public LogLevel MinimumLogLevel
		{
			get
			{
				return _logLevel;
			}
			set
			{
				_logLevel = value;
				_log.MinimumLogLevel = value;
				_fallbackLog.MinimumLogLevel = value;
			}
		}

		public SafeExceptionlessLog(IExceptionlessLog log, IExceptionlessLog fallbackLog = null)
		{
			_log = log;
			_fallbackLog = fallbackLog ?? new NullExceptionlessLog();
			MinimumLogLevel = log.MinimumLogLevel ?? LogLevel.Info;
		}

		public void Error(string message, string source = null, Exception exception = null)
		{
			try
			{
				_log.Error(message, source, exception);
			}
			catch (Exception exception2)
			{
				try
				{
					_fallbackLog.Error("Error writing to log.", null, exception2);
					_fallbackLog.Error(message, source, exception);
				}
				catch
				{
				}
			}
		}

		public void Info(string message, string source = null)
		{
			try
			{
				_log.Info(message, source);
			}
			catch (Exception exception)
			{
				try
				{
					_fallbackLog.Error("Error writing to log.", null, exception);
					_fallbackLog.Info(message, source);
				}
				catch
				{
				}
			}
		}

		public void Debug(string message, string source = null)
		{
			try
			{
				_log.Debug(message, source);
			}
			catch (Exception exception)
			{
				try
				{
					_fallbackLog.Error("Error writing to log.", null, exception);
					_fallbackLog.Debug(message, source);
				}
				catch
				{
				}
			}
		}

		public void Warn(string message, string source = null)
		{
			try
			{
				_log.Warn(message, source);
			}
			catch (Exception exception)
			{
				try
				{
					_fallbackLog.Error("Error writing to log.", null, exception);
					_fallbackLog.Warn(message, source);
				}
				catch
				{
				}
			}
		}

		public void Trace(string message, string source = null)
		{
			try
			{
				_log.Trace(message, source);
			}
			catch (Exception exception)
			{
				try
				{
					_fallbackLog.Error("Error writing to log.", null, exception);
					_fallbackLog.Trace(message, source);
				}
				catch
				{
				}
			}
		}

		public void Flush()
		{
			try
			{
				_log.Flush();
			}
			catch (Exception exception)
			{
				try
				{
					_fallbackLog.Error("Error flushing log.", null, exception);
					_fallbackLog.Flush();
				}
				catch
				{
				}
			}
		}

		public void Dispose()
		{
			if (_log is IDisposable disposable)
			{
				try
				{
					disposable.Dispose();
				}
				catch
				{
				}
			}
			if (_fallbackLog is IDisposable disposable2)
			{
				try
				{
					disposable2.Dispose();
				}
				catch
				{
				}
			}
		}
	}
}
