namespace ZLogger.Providers
{
	[ProviderAlias("ZLoggerExceptionless")]
	public class ZLoggerExceptionlessLoggerProvider : ILoggerProvider, IDisposable
	{
		private UnityDebugLogProcessor debugLogProcessor;

		public ZLoggerExceptionlessLoggerProvider(IOptions<ZLoggerOptions> options)
		{
			debugLogProcessor = new UnityDebugLogProcessor(options.Value);
		}

		public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
		{
			if (WrappersManagerImpl.IsPatched(5))
			{
				return WrappersManagerImpl.GetPatch(5).__Gen_Wrap_3(this, categoryName);
			}
			return new AsyncProcessZLogger(categoryName, debugLogProcessor);
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(6))
			{
				WrappersManagerImpl.GetPatch(6).__Gen_Wrap_4(this);
			}
		}
	}
}
