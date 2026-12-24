namespace ZLogger.Providers
{
	[ProviderAlias("ZLoggerLogProcessor")]
	public class ZLoggerLogProcessorLoggerProvider : ILoggerProvider, IDisposable
	{
		private IAsyncLogProcessor processor;

		public ZLoggerLogProcessorLoggerProvider(IAsyncLogProcessor processor)
		{
			this.processor = processor;
		}

		public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
		{
			return new AsyncProcessZLogger(categoryName, processor);
		}

		public void Dispose()
		{
			processor.DisposeAsync().AsTask().Wait();
		}
	}
}
