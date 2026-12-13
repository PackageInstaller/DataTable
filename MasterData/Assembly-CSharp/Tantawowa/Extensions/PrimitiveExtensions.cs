using System;
using UnityEngine;

namespace Tantawowa.Extensions;

public static class PrimitiveExtensions
{
	public static int ClampIndex(this int _1, int _1, int _1)
	{
		if (_1 > _1)
		{
			return 0;
		}
		if (_1 < _1)
		{
			return _1;
		}
		return _1;
	}

	public static bool IsValidAsType(this string _1, Type _1)
	{
		bool result = false;
		if (_1 == typeof(string))
		{
			result = true;
		}
		else if (_1 == typeof(float))
		{
			result = float.TryParse(_1, out var _);
		}
		else if (_1 == typeof(int))
		{
			result = int.TryParse(_1, out var _);
		}
		else if (_1 == typeof(bool))
		{
			result = bool.TryParse(_1, out var _);
		}
		return result;
	}

	public static T ConvertToType<T>(this string _1)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(string))
		{
			return (T)(object)_1;
		}
		bool result3;
		if (typeFromHandle == typeof(float))
		{
			if (float.TryParse(_1, out var result))
			{
				return (T)(object)result;
			}
		}
		else if (typeFromHandle == typeof(int))
		{
			if (int.TryParse(_1, out var result2))
			{
				return (T)(object)result2;
			}
		}
		else if (typeFromHandle == typeof(bool) && bool.TryParse(_1, out result3))
		{
			return (T)(object)result3;
		}
		return default;
	}

	public static double RoundUpToNearest(this double _1, double _1)
	{
		if (_1 != 0.0)
		{
			return Math.Ceiling(_1 / _1) * _1;
		}
		return _1;
	}

	public static double RoundDownToNearest(this double _1, double _1)
	{
		if (_1 != 0.0)
		{
			return Math.Floor(_1 / _1) * _1;
		}
		return _1;
	}

	public static float RoundUpToNearest(this float _1, float _1)
	{
		if (_1 != 0f)
		{
			return Mathf.Ceil(_1 / _1) * _1;
		}
		return _1;
	}

	public static float RoundDownToNearest(this float _1, float _1)
	{
		if (_1 != 0f)
		{
			return Mathf.Floor(_1 / _1) * _1;
		}
		return _1;
	}

	public static int RoundUpToNearest(this int _1, int _1)
	{
		return (int)((_1 == 0) ? ((float)_1) : (Mathf.Ceil(_1 / _1) * (float)_1));
	}

	public static int RoundDownToNearest(this int _1, int _1)
	{
		return (int)((_1 == 0) ? ((float)_1) : (Mathf.Floor(_1 / _1) * (float)_1));
	}

	public static int Flip(this int _1)
	{
		if (_1 != 0)
		{
			return 0;
		}
		return 1;
	}
}
