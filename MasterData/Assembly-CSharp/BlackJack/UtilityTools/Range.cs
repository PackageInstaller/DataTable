using System;

namespace BlackJack.UtilityTools;

public struct Range
{
	private int min;

	private int max;

	private bool isNotNull;

	public int Count
	{
		get
		{
			if (IsNull)
			{
				return 0;
			}
			return max - min + 1;
		}
	}

	public bool IsNull => !isNotNull;

	public int Max
	{
		get
		{
			CheckNull();
			return max;
		}
	}

	public int Min
	{
		get
		{
			CheckNull();
			return min;
		}
	}

	public Range(int _1, int _1)
	{
		if (_1 > _1)
		{
			throw new ArgumentException($"min:{_1} should less than max:{_1} ");
		}
		min = _1;
		max = _1;
		isNotNull = true;
	}

	internal void CheckNull()
	{
		if (IsNull)
		{
			throw new Exception("NullRange");
		}
	}
}
