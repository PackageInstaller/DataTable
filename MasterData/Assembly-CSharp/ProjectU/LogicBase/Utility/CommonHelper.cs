using System.Collections.Generic;

namespace ProjectU.LogicBase.Utility;

public static class CommonHelper
{
	public static bool _0024af(List<int> p1, List<int> p2)
	{
		if (p1.Count != p2.Count)
		{
			return false;
		}
		foreach (int item in p1)
		{
			if (!p2.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool _0024Af(this List<int> p1, List<int> p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		foreach (int item in p2)
		{
			if (!p1.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool _0024bf(this List<int> p1, List<int> p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		foreach (int item in p2)
		{
			if (p1.Contains(item))
			{
				return false;
			}
		}
		return true;
	}
}
