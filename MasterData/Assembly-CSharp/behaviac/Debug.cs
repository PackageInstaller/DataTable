using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace behaviac;

public static class Debug
{
	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024QC<T>(T _1, T _1)
	{
		EqualityComparer<T>.Default.Equals(_1, _1);
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024rC(bool _1)
	{
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024RC(bool _1, string _1)
	{
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024sC(bool _1, string _1, object _1)
	{
		if (!_1)
		{
			string.Format(_1, _1);
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void _0024SC(string _1)
	{
		UnityEngine.Debug.Log(_1);
	}

	public static void _0024tC(string _1)
	{
		UnityEngine.Debug.LogWarning(_1);
	}

	public static void _0024TC(string _1)
	{
		UnityEngine.Debug.LogError(_1);
	}

	public static void _0024uC(Exception _1)
	{
		UnityEngine.Debug.LogError(_1.Message);
	}

	[Conditional("BEHAVIAC_DEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void _0024UC(string _1)
	{
		_0024TC(_1);
		UnityEngine.Debug.Break();
	}
}
