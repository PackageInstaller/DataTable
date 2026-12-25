using System;
using UnityEngine;

namespace Tantawowa.Extensions;

public static class PrimitiveExtensions
{
	public static int ClampIndex(this int p1, int p2, int p3)
	{
		if (p1 > p3)
		{
			return 0;
		}
		if (p1 < p2)
		{
			return p3;
		}
		return p1;
	}

	public static bool IsValidAsType(this string p1, Type p2)
	{
		bool result = false;
		if (p2 == typeof(string))
		{
			result = true;
		}
		else if (p2 == typeof(float))
		{
			result = float.TryParse(p1, out var _);
		}
		else if (p2 == typeof(int))
		{
			result = int.TryParse(p1, out var _);
		}
		else if (p2 == typeof(bool))
		{
			result = bool.TryParse(p1, out var _);
		}
		return result;
	}

	public static T ConvertToType<T>(this string p1)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(string))
		{
			return (T)(object)p1;
		}
		bool result3;
		if (typeFromHandle == typeof(float))
		{
			if (float.TryParse(p1, out var result))
			{
				return (T)(object)result;
			}
		}
		else if (typeFromHandle == typeof(int))
		{
			if (int.TryParse(p1, out var result2))
			{
				return (T)(object)result2;
			}
		}
		else if (typeFromHandle == typeof(bool) && bool.TryParse(p1, out result3))
		{
			return (T)(object)result3;
		}
		return default;
	}

	public static double RoundUpToNearest(this double p1, double p2)
	{
		if (p2 != 0.0)
		{
			return Math.Ceiling(p1 / p2) * p2;
		}
		return p1;
	}

	public static double RoundDownToNearest(this double p1, double p2)
	{
		if (p2 != 0.0)
		{
			return Math.Floor(p1 / p2) * p2;
		}
		return p1;
	}

	public static float RoundUpToNearest(this float p1, float p2)
	{
		if (p2 != 0f)
		{
			return Mathf.Ceil(p1 / p2) * p2;
		}
		return p1;
	}

	public static float RoundDownToNearest(this float p1, float p2)
	{
		if (p2 != 0f)
		{
			return Mathf.Floor(p1 / p2) * p2;
		}
		return p1;
	}

	public static int RoundUpToNearest(this int p1, int p2)
	{
		return (int)((p2 == 0) ? ((float)p1) : (Mathf.Ceil(p1 / p2) * (float)p2));
	}

	public static int RoundDownToNearest(this int p1, int p2)
	{
		return (int)((p2 == 0) ? ((float)p1) : (Mathf.Floor(p1 / p2) * (float)p2));
	}

	public static int Flip(this int p1)
	{
		if (p1 != 0)
		{
			return 0;
		}
		return 1;
	}
}
