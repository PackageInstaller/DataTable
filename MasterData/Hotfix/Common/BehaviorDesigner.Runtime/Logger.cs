namespace BehaviorDesigner.Runtime;

internal static class Logger
{
	public static void Log(string message)
	{
		NKPCJIMOOLG.GNFCOGGNDKE(message);
	}

	public static void LogFormat(string format, params object[] args)
	{
		NKPCJIMOOLG.GNFCOGGNDKE(format, args);
	}

	public static void LogError(string message)
	{
		NKPCJIMOOLG.HCACLDKOOCC(message);
	}

	public static void LogErrorFormat(string format, params object[] args)
	{
		NKPCJIMOOLG.HCACLDKOOCC(format, args);
	}

	public static void LogWarning(string message)
	{
		NKPCJIMOOLG.NHADPLDNKPF(message);
	}

	public static void LogWarningFormat(string format, params object[] args)
	{
		NKPCJIMOOLG.NHADPLDNKPF(format, args);
	}
}
