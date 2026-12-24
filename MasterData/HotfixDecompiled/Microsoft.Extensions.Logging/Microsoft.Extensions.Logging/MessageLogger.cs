namespace Microsoft.Extensions.Logging
{
	internal readonly struct MessageLogger(ILogger logger, string category, string providerTypeFullName, LogLevel? minLevel, Func<string, string, LogLevel, bool> filter)
	{
		public ILogger Logger { get; } = logger;

		public string Category { get; } = category;

		private string ProviderTypeFullName { get; } = providerTypeFullName;

		public LogLevel? MinLevel { get; } = minLevel;

		public Func<string, string, LogLevel, bool> Filter { get; } = filter;

		public bool IsEnabled(LogLevel level)
		{
			if (MinLevel.HasValue && level < MinLevel)
			{
				return false;
			}
			if (Filter != null)
			{
				return Filter(ProviderTypeFullName, Category, level);
			}
			return true;
		}
	}
}
