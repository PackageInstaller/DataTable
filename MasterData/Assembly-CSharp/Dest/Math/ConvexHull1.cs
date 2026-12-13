using System;
using System.Collections.Generic;

namespace Dest.Math;

internal class ConvexHull1
{
	private class SortedVertex
	{
		public double Value;

		public int Index;
	}

	public static void Create(double[] _1, double _1, out int _1, out int[] _1)
	{
		int num = _1.Length;
		SortedVertex[] array = new SortedVertex[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new SortedVertex
			{
				Value = _1[i],
				Index = i
			};
		}
		Array.Sort(array, (SortedVertex sortedVertex, SortedVertex sortedVertex2) => Comparer<double>.Default.Compare(sortedVertex.Value, sortedVertex2.Value));
		if (array[num - 1].Value - array[0].Value >= _1)
		{
			_1 = 1;
			_1 = new int[2]
			{
				array[0].Index,
				array[num - 1].Index
			};
		}
		else
		{
			_1 = 0;
			_1 = new int[1];
		}
	}
}
