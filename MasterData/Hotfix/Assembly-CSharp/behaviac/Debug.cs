using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace behaviac;

public static class Debug
{
	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void CheckEqual<T>(T l, T r)
	{
		EqualityComparer<T>.Default.Equals(l, r);
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool b)
	{
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool b, string message)
	{
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool b, string format, object arg0)
	{
		if (!b)
		{
			string.Format(format, arg0);
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void Log(string message)
	{
		UnityEngine.Debug.Log(message);
	}

	[Conditional("UNITY_EDITOR")]
	public static void LogWarning(string message)
	{
		UnityEngine.Debug.LogWarning(message);
	}

	[Conditional("UNITY_EDITOR")]
	public static void LogError(string message)
	{
		LogManager.Instance.Flush(null);
		UnityEngine.Debug.LogError(message);
	}

	[Conditional("UNITY_EDITOR")]
	public static void LogError(Exception ex)
	{
		LogManager.Instance.Flush(null);
		UnityEngine.Debug.LogError(ex.Message);
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Break(string msg)
	{
		UnityEngine.Debug.Break();
	}
}
