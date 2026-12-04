using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Math;

namespace CustomGamePlay;

public static class RandomUtil
{
	private static CSnap.Math.Random localRand = new CSnap.Math.Random(1851936439u);

	public static void worldRandomSetSeed(uint seed)
	{
		localRand.InitState(seed);
	}

	public static int worldRandomInt()
	{
		return localRand.NextInt();
	}

	public static int worldRandomInt(int min, int max)
	{
		return localRand.NextInt(min, max);
	}

	public static uint worldRandomUint(uint min, uint max)
	{
		return localRand.NextUInt(min, max);
	}

	public static float worldRandomFloat(float min, float max)
	{
		return localRand.NextFloat(min, max);
	}

	public static int[] randomNoRepetitonNumber(int min, int max, int num)
	{
		if (max - min < num)
		{
			return null;
		}
		return (from x in Enumerable.Range(min, max)
			orderby worldRandomInt()
			select x).ToArray();
	}

	public static T RandomSelectByWeight<T>(List<T> datas, List<uint> weights)
	{
		if (datas.Count == 0 || weights.Count == 0 || datas.Count != weights.Count)
		{
			return default;
		}
		int index = 0;
		int num = 0;
		int num2 = new System.Random((int)DateTime.Now.Ticks).Next();
		int num3 = 0;
		while (num3 < weights.Count)
		{
			num += (int)weights[num3];
			if (num2 < num)
			{
				index = num3;
				break;
			}
			if (num3 == weights.Count - 1)
			{
				num2 %= num;
				num3 = 0;
				num = 0;
			}
			else
			{
				num3++;
			}
		}
		return datas[index];
	}
}
