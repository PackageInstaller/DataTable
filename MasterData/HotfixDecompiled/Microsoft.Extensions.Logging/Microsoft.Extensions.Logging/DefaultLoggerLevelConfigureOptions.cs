namespace Microsoft.Extensions.Logging
{
	internal sealed class DefaultLoggerLevelConfigureOptions : ConfigureOptions<LoggerFilterOptions>
	{
		public DefaultLoggerLevelConfigureOptions(LogLevel level)
			: base((Action<LoggerFilterOptions>)((LoggerFilterOptions options) =>
			{
				options.MinLevel = level;
			}))
		{
		}
	}
}
