namespace Microsoft.Extensions.Logging
{
	internal sealed class Logger : ILogger
	{
		private sealed class Scope : IDisposable
		{
			private bool _isDisposed;

			private IDisposable _disposable0;

			private IDisposable _disposable1;

			private readonly IDisposable[] _disposable;

			public Scope(int count)
			{
				if (count > 2)
				{
					_disposable = new IDisposable[count - 2];
				}
			}

			public void SetDisposable(int index, IDisposable disposable)
			{
				switch (index)
				{
				case 0:
					_disposable0 = disposable;
					break;
				case 1:
					_disposable1 = disposable;
					break;
				default:
					_disposable[index - 2] = disposable;
					break;
				}
			}

			public void Dispose()
			{
				if (_isDisposed)
				{
					return;
				}
				_disposable0?.Dispose();
				_disposable1?.Dispose();
				if (_disposable != null)
				{
					int num = _disposable.Length;
					for (int i = 0; i != num; i++)
					{
						if (_disposable[i] != null)
						{
							_disposable[i].Dispose();
						}
					}
				}
				_isDisposed = true;
			}
		}

		public LoggerInformation[] Loggers { get; set; }

		public MessageLogger[] MessageLoggers { get; set; }

		public ScopeLogger[] ScopeLoggers { get; set; }

		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
		{
			MessageLogger[] messageLoggers = MessageLoggers;
			if (messageLoggers == null)
			{
				return;
			}
			List<Exception> exceptions = null;
			for (int i = 0; i < messageLoggers.Length; i++)
			{
				ref MessageLogger reference = ref messageLoggers[i];
				if (reference.IsEnabled(logLevel))
				{
					LoggerLog(logLevel, eventId, reference.Logger, exception, formatter, ref exceptions, in state);
				}
			}
			if (exceptions != null && exceptions.Count > 0)
			{
				ThrowLoggingError(exceptions);
			}
			static void LoggerLog(LogLevel logLevel2, EventId eventId2, ILogger logger, Exception exception2, Func<TState, Exception, string> formatter2, ref List<Exception> reference3, in TState reference2)
			{
				try
				{
					logger.Log(logLevel2, eventId2, reference2, exception2, formatter2);
				}
				catch (Exception item)
				{
					if (reference3 == null)
					{
						reference3 = new List<Exception>();
					}
					reference3.Add(item);
				}
			}
		}

		public bool IsEnabled(LogLevel logLevel)
		{
			MessageLogger[] messageLoggers = MessageLoggers;
			if (messageLoggers == null)
			{
				return false;
			}
			List<Exception> exceptions = null;
			int i;
			for (i = 0; i < messageLoggers.Length; i++)
			{
				ref MessageLogger reference = ref messageLoggers[i];
				if (reference.IsEnabled(logLevel) && LoggerIsEnabled(logLevel, reference.Logger, ref exceptions))
				{
					break;
				}
			}
			if (exceptions != null && exceptions.Count > 0)
			{
				ThrowLoggingError(exceptions);
			}
			if (i >= messageLoggers.Length)
			{
				return false;
			}
			return true;
			static bool LoggerIsEnabled(LogLevel logLevel2, ILogger logger, ref List<Exception> reference2)
			{
				try
				{
					if (logger.IsEnabled(logLevel2))
					{
						return true;
					}
				}
				catch (Exception item)
				{
					if (reference2 == null)
					{
						reference2 = new List<Exception>();
					}
					reference2.Add(item);
				}
				return false;
			}
		}

		public IDisposable BeginScope<TState>(TState state)
		{
			ScopeLogger[] scopeLoggers = ScopeLoggers;
			if (scopeLoggers == null)
			{
				return NullScope.Instance;
			}
			if (scopeLoggers.Length == 1)
			{
				return scopeLoggers[0].CreateScope(state);
			}
			Scope scope = new Scope(scopeLoggers.Length);
			List<Exception> list = null;
			for (int i = 0; i < scopeLoggers.Length; i++)
			{
				ref ScopeLogger reference = ref scopeLoggers[i];
				try
				{
					scope.SetDisposable(i, reference.CreateScope(state));
				}
				catch (Exception item)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item);
				}
			}
			if (list != null && list.Count > 0)
			{
				ThrowLoggingError(list);
			}
			return scope;
		}

		private static void ThrowLoggingError(List<Exception> exceptions)
		{
			throw new AggregateException("An error occurred while writing to logger(s).", exceptions);
		}
	}
}
