using System.Collections.Generic;

namespace ProjectU.LogicBase.Utility;

public static class CommonHelper
{
	public static bool _0024ZE(List<int> _1, List<int> _1)
	{
		if (_1.Count != _1.Count)
		{
			return false;
		}
		foreach (int item in _1)
		{
			if (!_1.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool _0024af(this List<int> _1, List<int> _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		foreach (int item in _1)
		{
			if (!_1.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool _0024Af(this List<int> _1, List<int> _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		foreach (int item in _1)
		{
			if (_1.Contains(item))
			{
				return false;
			}
		}
		return true;
	}
}
