using System.Diagnostics;
using UnityEngine;

namespace VirtualTexture;

public static class VTLogger
{
	public static bool NeedLogError = true;

	public static bool NeedLogWarning = false;

	public static bool NeedLog = false;

	public static bool NeedDebug = false;

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	public static void LogError(string info)
	{
		if (NeedLogError)
		{
			UnityEngine.Debug.LogError(info);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	public static void LogWarning(string info)
	{
		_ = NeedLogWarning;
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	public static void Log(string info)
	{
		_ = NeedLog;
	}
}
