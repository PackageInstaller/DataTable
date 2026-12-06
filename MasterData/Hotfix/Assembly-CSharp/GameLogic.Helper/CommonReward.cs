using System;

namespace GameLogic.Helper;

public struct CommonReward
{
	public int itemId;

	public int count;

	public int star;

	public int level;

	public CommonReward(string data)
	{
		string[] array = data.Split(';');
		if (array.Length >= 4)
		{
			itemId = Convert.ToInt32(array[0]);
			count = Convert.ToInt32(array[1]);
			star = Convert.ToInt32(array[2]);
			level = Convert.ToInt32(array[3]);
		}
		else if (array.Length >= 2)
		{
			itemId = Convert.ToInt32(array[0]);
			count = Convert.ToInt32(array[1]);
			star = 0;
			level = 0;
		}
		else
		{
			itemId = 0;
			count = 0;
			star = 0;
			level = 0;
		}
	}
}
