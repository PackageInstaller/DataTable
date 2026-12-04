using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class LogicLog
{
	private static string _logPrefix = "[Logic]";

	public static void Log(object message)
	{
	}

	public static void LogWarning(object message)
	{
		LogGame.LogWarning(_logPrefix + message);
	}

	public static void LogImportantWarning(object message)
	{
		LogGame.LogWarning($"<color=#FF8040>{_logPrefix}{message}</color>");
	}

	public static void LogError(object message)
	{
		LogGame.LogErrorOnlyInEditor(_logPrefix + message);
	}

	public static void LogFatal(object message)
	{
		LogGame.LogError(_logPrefix + message);
	}

	public static void LogException(Exception e)
	{
		LogGame.LogException(e);
	}
}
