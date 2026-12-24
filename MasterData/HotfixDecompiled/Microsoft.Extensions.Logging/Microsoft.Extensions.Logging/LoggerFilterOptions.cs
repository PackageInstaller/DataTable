namespace Microsoft.Extensions.Logging
{
	public class LoggerFilterOptions
	{
		public bool CaptureScopes { get; } = true;

		public LogLevel MinLevel { get; set; }

		internal List<LoggerFilterRule> RulesInternal { get; } = new List<LoggerFilterRule>();
	}
}
