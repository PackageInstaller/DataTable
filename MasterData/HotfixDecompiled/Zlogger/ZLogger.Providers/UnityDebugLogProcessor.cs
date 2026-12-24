namespace ZLogger.Providers
{
	public class UnityDebugLogProcessor : IAsyncLogProcessor, IAsyncDisposable
	{
		private readonly ZLoggerOptions options;

		[ThreadStatic]
		private static bool s_posting;

		[ThreadStatic]
		private static bool s_suppress;

		public static bool IsPosting => s_posting;

		public static bool Suppress
		{
			get
			{
				return s_suppress;
			}
			set
			{
				s_suppress = value;
			}
		}

		public UnityDebugLogProcessor(ZLoggerOptions options)
		{
			this.options = options;
		}

		public ValueTask DisposeAsync()
		{
			return default;
		}

		public void Post(IZLoggerEntry log)
		{
			if (s_suppress)
			{
				log.Return();
				return;
			}
			s_posting = true;
			try
			{
				string message = log.FormatToString(options, null);
				switch (log.LogInfo.LogLevel)
				{
				case LogLevel.Trace:
				case LogLevel.Debug:
				case LogLevel.Information:
					UnityEngine.Debug.Log(message);
					break;
				case LogLevel.Warning:
				case LogLevel.Critical:
					UnityEngine.Debug.LogWarning(message);
					break;
				case LogLevel.Error:
					if (log.LogInfo.Exception != null)
					{
						UnityEngine.Debug.LogException(log.LogInfo.Exception);
					}
					else
					{
						UnityEngine.Debug.LogError(message);
					}
					break;
				case LogLevel.None:
					break;
				}
			}
			finally
			{
				s_posting = false;
				log.Return();
			}
		}
	}
}
