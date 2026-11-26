using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public static class ListHelper
{
	public static bool IndexOutOfList<T>(this T[] result, int index)
	{
		if (index < 0 || index >= result.Length)
		{
			return true;
		}
		return false;
	}

	public static bool IndexOutOfList<T>(this List<T> result, int index)
	{
		if (index < 0 || index >= result.Count)
		{
			return true;
		}
		return false;
	}

	public static T SafeGetData<T>(this T[] result, int index)
	{
		if (result == null)
		{
			return default;
		}
		if (index < 0 || index >= result.Length)
		{
			return default;
		}
		return result[index];
	}

	public static T SafeGetDataSlient<T>(this T[] result, int index, T defValue = default(T))
	{
		if (result == null)
		{
			return default;
		}
		if (index < 0 || index >= result.Length)
		{
			return defValue;
		}
		return result[index];
	}

	public static T SafeGetData<T>(this IReadOnlyList<T> result, int index, T defValue = default(T))
	{
		if (result == null)
		{
			return defValue;
		}
		if (index < 0 || index >= result.Count)
		{
			return defValue;
		}
		return result.get_Item(index);
	}

	public static bool SafeSetData<T>(this IList<T> result, int index, T value)
	{
		if (result == null)
		{
			return false;
		}
		if (index < 0 || index >= result.Count)
		{
			return false;
		}
		result.set_Item(index, value);
		return true;
	}

	public static T SafeGetDataSlient<T>(this List<T> result, int index, T defValue = default(T))
	{
		if (result == null)
		{
			return defValue;
		}
		if (index < 0 || index >= result.Count)
		{
			return defValue;
		}
		return result.get_Item(index);
	}

	public static T SafeGetData<T>(this T[] result, int index, ref bool isGet)
	{
		if (result == null)
		{
			isGet = false;
			return default;
		}
		if (index < 0 || index >= result.Length)
		{
			isGet = false;
			return default;
		}
		return result[index];
	}

	public static T SafeGetData<T>(this List<T> result, int index)
	{
		if (result == null)
		{
			return default;
		}
		if (index < 0 || index >= result.Count)
		{
			return default;
		}
		return result.get_Item(index);
	}

	public static bool TryGet<T>(this List<T> list, int index, out T result)
	{
		if (list == null)
		{
			result = default;
			return false;
		}
		if (index < 0 || index >= list.Count)
		{
			result = default;
			return false;
		}
		result = list.get_Item(index);
		return true;
	}

	public static T SafeGetData<T>(this List<T> result, int index, ref bool isGet)
	{
		if (result == null)
		{
			isGet = false;
			return default;
		}
		if (index < 0 || index >= result.Count)
		{
			isGet = false;
			return default;
		}
		return result.get_Item(index);
	}

	public static bool Contains<T>(this List<T> result, T checkData, Func<T, T, bool> callBack)
	{
		if (result == null || result.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < result.Count; i++)
		{
			if (callBack(result.get_Item(i), checkData))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Contains<T, T2>(this List<T> result, T2 checkData, Func<T, T2, bool> callBack)
	{
		if (result == null || result.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < result.Count; i++)
		{
			if (callBack(result.get_Item(i), checkData))
			{
				return true;
			}
		}
		return false;
	}
}
