namespace Exceptionless.Extensions.Logging
{
	public class ExceptionlessLogger : ILogger
	{
		private readonly ExceptionlessClient _client;

		private readonly string _source;

		public ExceptionlessLogger(ExceptionlessClient client, string source)
		{
			_client = client ?? throw new ArgumentNullException("client");
			_source = source;
		}

		public IDisposable BeginScope<TState>(TState state)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			ExceptionlessLoggingScope exceptionlessLoggingScope = new ExceptionlessLoggingScope(state.ToString());
			ExceptionlessLoggingScope.Push(exceptionlessLoggingScope);
			return exceptionlessLoggingScope;
		}

		public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel)
		{
			if (logLevel == Microsoft.Extensions.Logging.LogLevel.None || !_client.Configuration.IsValid)
			{
				return false;
			}
			Exceptionless.Logging.LogLevel minLogLevel = _client.Configuration.Settings.GetMinLogLevel(_source);
			return logLevel.ToLogLevel() >= minLogLevel;
		}

		public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
		{
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			if (!IsEnabled(logLevel))
			{
				return;
			}
			string text = formatter(state, exception);
			if (string.IsNullOrEmpty(text) && exception == null)
			{
				return;
			}
			EventBuilder eventBuilder = ((exception == null) ? _client.CreateLog(_source, text, logLevel.ToLogLevel()) : _client.CreateException(exception));
			eventBuilder.Target.Date = DateTimeOffset.Now;
			if (!string.IsNullOrEmpty(text))
			{
				eventBuilder.SetMessage(text);
			}
			if (exception != null)
			{
				eventBuilder.SetSource(_source);
			}
			if (eventId.Id != 0)
			{
				eventBuilder.SetProperty("EventId", eventId.Id);
			}
			if (ExceptionlessLoggingScope.Current != null)
			{
				eventBuilder.SetEventReference("Parent", ExceptionlessLoggingScope.Current.Id);
			}
			if (state is IEnumerable<KeyValuePair<string, object>> enumerable)
			{
				foreach (KeyValuePair<string, object> item in enumerable)
				{
					if (item.Key != "{OriginalFormat}")
					{
						eventBuilder.SetProperty(item.Key, item.Value);
					}
				}
			}
			eventBuilder.Submit();
		}
	}
}
