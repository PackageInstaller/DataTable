namespace Lens.Framework.Utility;

public static class BitHelper
{
	public static uint SetBitToOne(uint number, int index)
	{
		uint num = (uint)(1 << index);
		return number | num;
	}

	public static uint SetBitToZero(uint number, int index)
	{
		uint num = (uint)(~(1 << index));
		return number & num;
	}

	public static int GetBit(uint number, int index)
	{
		uint num = (uint)(1 << index);
		if ((number & num) != 0)
		{
			return 1;
		}
		return 0;
	}
}
