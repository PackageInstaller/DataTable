namespace Exceptionless.Extensions.Logging
{
	public class ExceptionlessLoggerProvider : ILoggerProvider, IDisposable
	{
		private readonly ExceptionlessClient _client;

		private readonly bool _shouldDispose;

		public ExceptionlessLoggerProvider(ExceptionlessClient client)
		{
			_client = client ?? throw new ArgumentNullException("client");
		}

		public ExceptionlessLoggerProvider(Action<ExceptionlessConfiguration> configure)
		{
			configure?.Invoke(ExceptionlessClient.Default.Configuration);
			_client = ExceptionlessClient.Default;
			_shouldDispose = true;
		}

		public ILogger CreateLogger(string categoryName)
		{
			return new ExceptionlessLogger(_client, categoryName);
		}

		public void Dispose()
		{
			_client.ProcessQueueAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
				.GetResult();
			if (_shouldDispose)
			{
				((IDisposable)_client).Dispose();
			}
		}
	}
}
