public class CrashSightStackTrace
{
	public static bool enable;

	public const string lib = "il2cpp";

	private static string stackTrace;

	public static void setEnable(bool enable)
	{
	}

	public static string ExtractStackTrace()
	{
		if (!enable)
		{
			return StackTraceUtility.ExtractStackTrace();
		}
		stackTrace = string.Empty;
		return stackTrace;
	}
}
