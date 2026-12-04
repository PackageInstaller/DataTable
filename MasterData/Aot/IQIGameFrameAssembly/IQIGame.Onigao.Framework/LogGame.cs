using System;
using System.Diagnostics;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class LogGame
{
	public static bool allowLog = true;

	[Conditional("UNITY_EDITOR")]
	public static void Log(object message)
	{
		if (allowLog)
		{
			UnityEngine.Debug.Log(message);
		}
	}

	public static void LogError(object message)
	{
		if (allowLog)
		{
			UnityEngine.Debug.LogError(message);
		}
	}

	public static void LogErrorOnlyInEditor(object message)
	{
		if (allowLog)
		{
			UnityEngine.Debug.LogWarning(message);
		}
	}

	public static void LogException(Exception e)
	{
		UnityEngine.Debug.LogException(e);
	}

	public static void LogWarning(object message)
	{
		if (allowLog)
		{
			UnityEngine.Debug.LogWarning(message);
		}
	}
}
