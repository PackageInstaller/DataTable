namespace VGame.AutoTest
{
	public class ReplayResult
	{
		public bool Success;

		public string TestCaseName;

		public int TotalEvents;

		public int PlayedEvents;

		public int SkippedEvents;

		public int HandlerExceptionCount;

		public int LogErrorCount;

		public float DurationSeconds;

		public List<string> Errors = new List<string>();

		public List<string> Warnings = new List<string>();

		public List<string> LogErrors = new List<string>();

		public int VerifiedByExpect;

		public int VerifiedByFingerprint;

		public int InconclusiveVerifications;

		public float PassRate
		{
			get
			{
				if (TotalEvents <= 0)
				{
					return 0f;
				}
				return (float)(PlayedEvents - SkippedEvents) / (float)TotalEvents;
			}
		}

		public override string ToString()
		{
			string text = (Success ? "PASSED" : "FAILED");
			return $"[AutoTest] Replay {text}: '{TestCaseName}' - {PlayedEvents}/{TotalEvents} events " + $"({PassRate * 100f:F0}% pass-rate) in {DurationSeconds:F1}s" + ((Errors.Count > 0) ? $" ({Errors.Count} errors)" : "") + ((HandlerExceptionCount > 0) ? $" ({HandlerExceptionCount} handler exceptions)" : "") + ((LogErrorCount > 0) ? $" ({LogErrorCount} log errors)" : "") + ((SkippedEvents > 0) ? $" ({SkippedEvents} skipped)" : "");
		}
	}
}
