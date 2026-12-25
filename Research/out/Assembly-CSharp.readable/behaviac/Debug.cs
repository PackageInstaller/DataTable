using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace behaviac;

public static class Debug
{
	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024QC<T>(T p1, T p2)
	{
		EqualityComparer<T>.Default.Equals(p1, p2);
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024rC(bool p1)
	{
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024RC(bool p1, string p2)
	{
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024sC(bool p1, string p2, object p3)
	{
		if (!p1)
		{
			string.Format(p2, p3);
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void _0024SC(string p1)
	{
		UnityEngine.Debug.Log(p1);
	}

	public static void _0024tC(string p1)
	{
		UnityEngine.Debug.LogWarning(p1);
	}

	public static void _0024TC(string p1)
	{
		UnityEngine.Debug.LogError(p1);
	}

	public static void _0024uC(Exception p1)
	{
		UnityEngine.Debug.LogError(p1.Message);
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024UC(string p1)
	{
		_0024TC(p1);
		UnityEngine.Debug.Break();
	}
}
