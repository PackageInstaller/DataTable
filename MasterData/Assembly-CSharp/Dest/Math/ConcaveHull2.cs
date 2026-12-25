using System;
using System.Collections.Generic;

namespace Dest.Math;

internal class ConcaveHull2
{
	private struct Edge(int p1, int p2)
	{
		public int V0 = p1;

		public int V1 = p2;
	}

	private struct InnerPoint
	{
		public double AverageDistance;

		public double Distance0;

		public double Distance1;

		public int Index;
	}

	private static void Quicksort(InnerPoint[] p1, int p2, int p3)
	{
		if (p2 >= p3)
		{
			return;
		}
		int i = p2;
		int num = p3;
		InnerPoint innerPoint;
		while (i < num)
		{
			for (; p1[i].AverageDistance <= p1[p2].AverageDistance && i < p3; i++)
			{
			}
			while (p1[num].AverageDistance > p1[p2].AverageDistance)
			{
				num--;
			}
			if (i < num)
			{
				innerPoint = p1[i];
				p1[i] = p1[num];
				p1[num] = innerPoint;
			}
		}
		innerPoint = p1[p2];
		p1[p2] = p1[num];
		p1[num] = innerPoint;
		Quicksort(p1, p2, num - 1);
		Quicksort(p1, num + 1, p3);
	}

	private static double CalcDistanceFromPointToEdge(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3)
	{
		double num = p2.x - p1.x;
		double num2 = p2.y - p1.y;
		double num3 = num * num + num2 * num2;
		double num4 = p3.x - p1.x;
		num2 = p3.y - p1.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = p2.x - p3.x;
		num2 = p2.y - p3.y;
		double num7 = num6 * num6 + num2 * num2;
		if (num3 < num5)
		{
			double num8 = num3;
			num3 = num5;
			num5 = num8;
		}
		if (num3 > num5 + num7 || num7 < 1E-05)
		{
			return System.Math.Sqrt(num5);
		}
		return System.Math.Abs(p2.x * p3.y - p3.x * p2.y + p3.x * p1.y - p1.x * p3.y + p1.x * p2.y - p2.x * p1.y) / System.Math.Sqrt(num7);
	}

	public static bool Create(Vector2D[] p1, out int[] p2, int[] p3, double p4, double p5 = 1E-05)
	{
		LinkedList<Edge> linkedList = new LinkedList<Edge>();
		int num = p3.Length;
		HashSet<int> hashSet = new HashSet<int>();
		int num2 = 0;
		int num3 = p1.Length;
		for (num2 = 0; num2 < num3; num2++)
		{
			hashSet.Add(num2);
		}
		int num4 = num - 1;
		for (int i = 0; i < num; i++)
		{
			int num5 = p3[i];
			linkedList.AddLast(new Edge(p3[num4], num5));
			hashSet.Remove(num5);
			num4 = i;
		}
		InnerPoint[] array = new InnerPoint[hashSet.Count];
		LinkedListNode<Edge> linkedListNode = linkedList.First;
		while (linkedListNode != null && hashSet.Count != 0)
		{
			int v = linkedListNode.Value.V0;
			int v2 = linkedListNode.Value.V1;
			Vector2D p6 = p1[v];
			Vector2D p7 = p1[v2];
			int num6 = 0;
			foreach (int item in hashSet)
			{
				Vector2D vector2D = p1[item];
				double num7 = vector2D.x - p6.x;
				double num8 = vector2D.y - p6.y;
				double num9 = System.Math.Sqrt(num7 * num7 + num8 * num8);
				num7 = vector2D.x - p7.x;
				num8 = vector2D.y - p7.y;
				double num10 = System.Math.Sqrt(num7 * num7 + num8 * num8);
				double averageDistance = (num9 + num10) * 0.5;
				array[num6] = new InnerPoint
				{
					Distance0 = num9,
					Distance1 = num10,
					AverageDistance = averageDistance,
					Index = item
				};
				num6++;
			}
			Quicksort(array, 0, num6 - 1);
			InnerPoint innerPoint = default;
			bool flag = false;
			int j = 0;
			for (int num11 = num6; j < num11; j++)
			{
				InnerPoint innerPoint2 = array[j];
				Vector2D p8 = p1[innerPoint2.Index];
				int num12 = ((innerPoint2.Distance0 < innerPoint2.Distance1) ? v : v2);
				LinkedListNode<Edge> linkedListNode2 = linkedList.First;
				LinkedListNode<Edge> linkedListNode3 = null;
				while (linkedListNode2 != null)
				{
					if (linkedListNode2 != linkedListNode && (linkedListNode2.Value.V0 == num12 || linkedListNode2.Value.V1 == num12))
					{
						linkedListNode3 = linkedListNode2;
						break;
					}
					linkedListNode2 = linkedListNode2.Next;
				}
				double num13 = CalcDistanceFromPointToEdge(ref p8, ref p6, ref p7);
				double num14 = CalcDistanceFromPointToEdge(ref p8, ref p1[linkedListNode3.Value.V0], ref p1[linkedListNode3.Value.V1]);
				if (num13 < num14)
				{
					innerPoint = innerPoint2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				linkedListNode = linkedListNode.Next;
				continue;
			}
			double num15 = ((innerPoint.Distance0 < innerPoint.Distance1) ? innerPoint.Distance0 : innerPoint.Distance1);
			double magnitude = (p6 - p7).magnitude;
			if (num15 > 0.0 && magnitude / num15 > p4)
			{
				LinkedListNode<Edge> node = linkedListNode;
				linkedListNode = linkedListNode.Next;
				linkedList.Remove(node);
				int index = innerPoint.Index;
				linkedList.AddLast(new Edge(v, index));
				linkedList.AddLast(new Edge(index, v2));
				hashSet.Remove(index);
			}
			else
			{
				linkedListNode = linkedListNode.Next;
			}
		}
		LinkedListNode<Edge> linkedListNode4 = linkedList.First;
		bool flag2;
		do
		{
			flag2 = false;
			for (LinkedListNode<Edge> next = linkedListNode4.Next; next != null; next = next.Next)
			{
				if (linkedListNode4.Value.V1 == next.Value.V0)
				{
					linkedList.Remove(next);
					linkedList.AddAfter(linkedListNode4, next);
					linkedListNode4 = next;
					flag2 = true;
					break;
				}
			}
		}
		while (flag2);
		p2 = new int[linkedList.Count];
		num2 = 0;
		foreach (Edge item2 in linkedList)
		{
			p2[num2] = item2.V0;
			num2++;
		}
		return true;
	}
}
