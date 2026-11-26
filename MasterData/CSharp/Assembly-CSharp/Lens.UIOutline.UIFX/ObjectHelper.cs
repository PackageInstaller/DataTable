using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

public static class ObjectHelper
{
	public static void Destroy<T>(ref T obj) where T : UnityEngine.Object
	{
		if ((bool)obj)
		{
			Destroy(obj);
			obj = null;
		}
	}

	public static void Destroy<T>(T obj) where T : UnityEngine.Object
	{
		if ((bool)obj)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	public static void Dispose<T>(ref T obj) where T : IDisposable
	{
		if (obj != null)
		{
			obj.Dispose();
			obj = default;
		}
	}

	public static bool ChangeProperty<T>(ref T backing, T value) where T : struct
	{
		if (!EqualityComparer<T>.Default.Equals(backing, value))
		{
			backing = value;
			return true;
		}
		return false;
	}

	public static void ChangeProperty<T>(ref T backing, T value, ref bool hasChanged) where T : struct
	{
		if (!EqualityComparer<T>.Default.Equals(backing, value))
		{
			backing = value;
			hasChanged = true;
		}
		hasChanged = false;
	}
}
