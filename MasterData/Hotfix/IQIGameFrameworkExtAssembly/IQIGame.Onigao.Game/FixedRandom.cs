using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Game;

public class FixedRandom
{
	private const long multiplier = 25214903917L;

	private const long addend = 11L;

	private static readonly long mask = 281474976710655L;

	private static readonly double DOUBLE_UNIT = 1.1102230246251565E-16;

	private static readonly float FLOAT_UNIT = 5.9604645E-08f;

	private long _seed;

	public long seed => _seed;

	public FixedRandom(long seed)
	{
		_seed = seed;
	}

	private int next(int bits)
	{
		_seed = (_seed * 25214903917L + 11) & mask;
		return (int)(_seed >>> 48 - bits);
	}

	public virtual double randomDouble()
	{
		return (double)(((long)next(26) << 27) + next(27)) * DOUBLE_UNIT;
	}

	public virtual float randomFloat()
	{
		return (float)next(24) * FLOAT_UNIT;
	}

	public virtual int randomInt(int bound)
	{
		if (bound <= 0)
		{
			throw new ArgumentException("bound must be positive");
		}
		int num = next(31);
		int num2 = bound - 1;
		if ((bound & num2) == 0)
		{
			num = (int)((long)bound * (long)num >> 31);
		}
		else
		{
			int num3 = num;
			while (num3 - (num = num3 % bound) + num2 < 0)
			{
				num3 = next(31);
			}
		}
		return num;
	}

	public List<T> shuffle<T>(List<T> list)
	{
		List<T> list2 = new List<T>(list);
		for (int num = list2.Count - 1; num > 0; num--)
		{
			int index = randomInt(num + 1);
			T value = list2.get_Item(num);
			list2.set_Item(num, list2.get_Item(index));
			list2.set_Item(index, value);
		}
		return list2;
	}

	public void Destroy()
	{
		_seed = 0L;
	}
}
