using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public static class StreamSearchHelper
{
	public static int SearchByIntKey(IDataStreamReader reader, int start, int count, int step, int searchKey)
	{
		int num = 0;
		int num2 = count - 1;
		while (num <= num2)
		{
			int num3 = num2 + num >> 1;
			reader.SetCurPos(start + step * num3);
			int num4 = reader.ReadInt();
			if (num4 == searchKey)
			{
				return num3;
			}
			if (num4 > searchKey)
			{
				num2 = num3 - 1;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return ~num;
	}

	public static int SearchByLongKey(IDataStreamReader reader, int start, int length, int step, long searchKey)
	{
		int num = 0;
		int num2 = length - 1;
		while (num <= num2)
		{
			int num3 = num2 + num >> 1;
			reader.SetCurPos(start + step * num3);
			long num4 = reader.ReadInt64();
			if (num4 == searchKey)
			{
				return num3;
			}
			if (num4 > searchKey)
			{
				num2 = num3 - 1;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return ~num;
	}
}
