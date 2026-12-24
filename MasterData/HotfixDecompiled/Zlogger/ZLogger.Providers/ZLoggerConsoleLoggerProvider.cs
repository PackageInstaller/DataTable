namespace ZLogger.Providers
{
	[ProviderAlias("ZLoggerConsole")]
	public class ZLoggerConsoleLoggerProvider : ILoggerProvider, IDisposable
	{
		internal const string DefaultOptionName = "ZLoggerConsole.Default";

		private AsyncStreamLineMessageWriter streamWriter;

		public ZLoggerConsoleLoggerProvider(IOptionsMonitor<ZLoggerOptions> options)
			: this(consoleOutputEncodingToUtf8: true, null, options)
		{
		}

		public ZLoggerConsoleLoggerProvider(bool consoleOutputEncodingToUtf8, string optionName, IOptionsMonitor<ZLoggerOptions> options)
		{
			if (consoleOutputEncodingToUtf8)
			{
				Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			}
			ZLoggerOptions options2 = options.Get(optionName ?? "ZLoggerConsole.Default");
			streamWriter = new AsyncStreamLineMessageWriter(Console.OpenStandardOutput(), options2);
		}

		public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName)
		{
			return new AsyncProcessZLogger(categoryName, streamWriter);
		}

		public void Dispose()
		{
			streamWriter.DisposeAsync().AsTask().Wait();
		}
	}
}
