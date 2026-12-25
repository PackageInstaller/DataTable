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

	public Range(int p1, int p2)
	{
		if (p1 > p2)
		{
			throw new ArgumentException($"min:{p1} should less than max:{p2} ");
		}
		min = p1;
		max = p2;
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
