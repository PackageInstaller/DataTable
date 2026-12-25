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

	public static void Create(double[] p1, double p2, out int p3, out int[] p4)
	{
		int num = p1.Length;
		SortedVertex[] array = new SortedVertex[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new SortedVertex
			{
				Value = p1[i],
				Index = i
			};
		}
		Array.Sort(array, (SortedVertex sortedVertex, SortedVertex sortedVertex2) => Comparer<double>.Default.Compare(sortedVertex.Value, sortedVertex2.Value));
		if (array[num - 1].Value - array[0].Value >= p2)
		{
			p3 = 1;
			p4 = new int[2]
			{
				array[0].Index,
				array[num - 1].Index
			};
		}
		else
		{
			p3 = 0;
			p4 = new int[1];
		}
	}
}
