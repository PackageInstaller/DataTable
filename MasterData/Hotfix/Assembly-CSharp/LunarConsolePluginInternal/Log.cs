using System;
using System.Diagnostics;

namespace LunarConsolePluginInternal;

internal static class Log
{
	private static readonly string TAG = "[" + Constants.PluginDisplayName + "]";

	[Conditional("LUNAR_DEVELOPMENT")]
	public static void dev(string format, params object[] args)
	{
	}

	public static void e(Exception exception)
	{
		if (exception != null)
		{
			Debug.LogError(TAG + " " + exception.Message + "\n" + exception.StackTrace);
		}
		else
		{
			Debug.LogError(TAG + " Exception");
		}
	}

	public static void e(Exception exception, string format, params object[] args)
	{
		e(exception, StringUtils.TryFormat(format, args));
	}

	public static void e(Exception exception, string message)
	{
		if (exception != null)
		{
			Debug.LogError(TAG + " " + message + "\n" + exception.Message + "\n" + exception.StackTrace);
			Exception ex = exception;
			while ((ex = ex.InnerException) != null)
			{
				Debug.LogError(ex.Message + "\n" + ex.StackTrace);
			}
		}
		else
		{
			Debug.LogError(TAG + " " + message);
		}
	}

	public static void e(string format, params object[] args)
	{
		e(StringUtils.TryFormat(format, args));
	}

	public static void e(string message)
	{
		Debug.LogError(TAG + " " + message);
	}

	public static void w(string format, params object[] args)
	{
		w(StringUtils.TryFormat(format, args));
	}

	public static void w(string message)
	{
	}
}
