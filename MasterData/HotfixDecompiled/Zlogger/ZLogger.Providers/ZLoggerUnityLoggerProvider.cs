namespace ZLogger.Providers
{
	[ProviderAlias("ZLoggerUnity")]
	public class ZLoggerUnityLoggerProvider : ILoggerProvider, IDisposable
	{
		private UnityDebugLogProcessor debugLogProcessor;

		public ZLoggerUnityLoggerProvider(IOptions<ZLoggerOptions> options)
		{
			debugLogProcessor = new UnityDebugLogProcessor(options.Value);
		}

		public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
		{
			return new AsyncProcessZLogger(categoryName, debugLogProcessor);
		}

		public void Dispose()
		{
		}
	}
}
