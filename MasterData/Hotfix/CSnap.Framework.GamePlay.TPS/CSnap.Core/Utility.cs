using System;
using System.Collections.Generic;
using CSnap.Math;
using UnityEngine;

namespace CSnap.Core;

public static class Utility
{
	public static List<int> ShuffleList(World world, int areaCount)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < areaCount; i++)
		{
			list.Add(i);
		}
		ShuffleList(world, list);
		return list;
	}

	public static void ShuffleList<T>(World world, List<T> list)
	{
		if (list != null && list.Count >= 2)
		{
			uint seed = (uint)world.CommandFrameTime + (uint)(int)DateTime.Now.Ticks;
			CSnap.Math.Random random = new CSnap.Math.Random(seed);
			for (int num = list.Count - 1; num > 0; num--)
			{
				int max = Mathf.Max(1000, num * 100);
				int index = random.NextInt(0, max) % (num + 1);
				T value = list.get_Item(num);
				list.set_Item(num, list.get_Item(index));
				list.set_Item(index, value);
			}
		}
	}
}
