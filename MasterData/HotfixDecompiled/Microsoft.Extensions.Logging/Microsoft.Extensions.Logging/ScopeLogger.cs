namespace Microsoft.Extensions.Logging
{
	internal readonly struct ScopeLogger(ILogger logger, IExternalScopeProvider externalScopeProvider)
	{
		public ILogger Logger { get; } = logger;

		public IExternalScopeProvider ExternalScopeProvider { get; } = externalScopeProvider;

		public IDisposable CreateScope<TState>(TState state)
		{
			if (ExternalScopeProvider != null)
			{
				return ExternalScopeProvider.Push(state);
			}
			return Logger.BeginScope(state);
		}
	}
}
