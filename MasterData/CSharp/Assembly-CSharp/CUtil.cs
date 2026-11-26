using System;
using System.Collections;

public static class CUtil
{
	public static bool IsNullOrEmpty(Array arr)
	{
		if (arr == null || arr.Length == 0)
		{
			return true;
		}
		return false;
	}

	public static bool IsNullOrEmpty(ICollection list)
	{
		if (list == null || list.Count == 0)
		{
			return true;
		}
		return false;
	}

	public static int Clamp(int value, int min, int max)
	{
		if (min > max)
		{
			if (value <= min)
			{
				if (value >= max)
				{
					return value;
				}
				return max;
			}
			return min;
		}
		if (value <= max)
		{
			if (value >= min)
			{
				return value;
			}
			return min;
		}
		return max;
	}

	public static float Clamp(float value, float min, float max)
	{
		if (min > max)
		{
			if (!(value > min))
			{
				if (!(value < max))
				{
					return value;
				}
				return max;
			}
			return min;
		}
		if (!(value > max))
		{
			if (!(value < min))
			{
				return value;
			}
			return min;
		}
		return max;
	}
}
