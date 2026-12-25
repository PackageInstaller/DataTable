using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public class BitArray
{
	public List<int> Bits = new List<int>();

	private static int IntBitNums = 32;

	public BitArray()
	{
	}

	public BitArray(IEnumerable<int> p1)
	{
		Bits.AddRange(p1);
	}

	public void SetBits(List<int> p1)
	{
		foreach (int item in p1)
		{
			SetABit(item);
		}
	}

	public void SetABit(int p1)
	{
		int num = p1 / IntBitNums;
		int num2 = num - Bits.Count + 1;
		if (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				Bits.Add(0);
			}
		}
		int num3 = p1 % IntBitNums;
		int num4 = 1 << num3;
		Bits.get_Item(num) |= num4;
	}

	public void CleanBits(List<int> p1)
	{
		foreach (int item in p1)
		{
			CleanABit(item);
		}
	}

	public void CleanABit(int p1)
	{
		int index = p1 / IntBitNums;
		int num = p1 % IntBitNums;
		int num2 = -1 - (1 << num);
		Bits.get_Item(index) &= num2;
	}

	public bool IsBitSet(int p1)
	{
		int num = p1 / IntBitNums;
		if (num >= Bits.Count)
		{
			return false;
		}
		int num2 = p1 % IntBitNums;
		int num3 = 1 << num2;
		return (Bits.get_Item(num) & num3) != 0;
	}

	public IEnumerable<int> GetAllBitSets()
	{
		List<int> list = new List<int>(AllBits());
		for (int i = 0; i < AllBits(); i++)
		{
			if (IsBitSet(i))
			{
				list.Add(i);
			}
		}
		return list;
	}

	private int AllBits()
	{
		return Bits.Count * IntBitNums;
	}

	public void Clear()
	{
		Bits.Clear();
	}
}
