using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Utility;

public static class ACF
{
	public static Dictionary<int, string> s_formatString = new Dictionary<int, string>(100);

	private static List<GameObject> _spheres = new List<GameObject>();

	public static bool HasFlag(int value, int flag)
	{
		return (value & flag) == flag;
	}

	public static int SetFlag(int value, int flag)
	{
		value |= flag;
		return value;
	}

	public static int ClearFlag(int value, int flag)
	{
		value &= ~flag;
		return value;
	}

	public static bool IntersectionFlag(int value, int flag)
	{
		return (value & flag) != 0;
	}

	public static float FloatLerp(float a, float b, float t)
	{
		t = Mathf.Clamp01(t);
		return a + (b - a) * t;
	}

	public static Vector3 ProjXZ(Vector3 velocity)
	{
		Vector3 result = velocity;
		result.y = 0f;
		return result;
	}

	public static int AssetOperationGetHashCode(AssetOperation operation)
	{
		int num = 0;
		AssetManager.AssetHandleWrapper assetHandleWrapper = operation.GetAssetHandleWrapper();
		if (operation.GetAssetHandleWrapper() != null)
		{
			if (assetHandleWrapper.Handle != null)
			{
				return assetHandleWrapper.Handle.GetHashCode();
			}
			return assetHandleWrapper.GetHashCode();
		}
		return operation.GetHashCode();
	}

	public static string FormatString(int hash, string format, string str0)
	{
		return str0;
	}

	public static void ManualCrash(int flag = -1)
	{
		if (Macro.OPEN_ManualCrash)
		{
			if (HasFlag(flag, 2))
			{
				Debug.LogError("ManualCrash nullArray...");
				((int[])null)[88] = 593156;
			}
			if (HasFlag(flag, 4))
			{
				Debug.LogError("ManualCrash nullObject...");
				((GameObject)null).transform.position = Vector3.zero;
			}
			if (HasFlag(flag, 8))
			{
				Debug.LogError("ManualCrash AccessViolationException...");
				throw new AccessViolationException("ManualCrash");
			}
			if (HasFlag(flag, 1))
			{
				Singleton<AzurCrashManager>.Instance.Dump();
			}
		}
	}

	public static void DrawSphere(Vector3 pos, Color color, float radius)
	{
	}
}
