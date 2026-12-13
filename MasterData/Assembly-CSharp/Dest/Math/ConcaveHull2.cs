using System;
using System.Collections.Generic;

namespace Dest.Math;

internal class ConcaveHull2
{
	private struct Edge(int _1, int _1)
	{
		public int V0 = _1;

		public int V1 = _1;
	}

	private struct InnerPoint
	{
		public double AverageDistance;

		public double Distance0;

		public double Distance1;

		public int Index;
	}

	private static void Quicksort(InnerPoint[] _1, int _1, int _1)
	{
		if (_1 >= _1)
		{
			return;
		}
		int i = _1;
		int num = _1;
		InnerPoint innerPoint;
		while (i < num)
		{
			for (; _1[i].AverageDistance <= _1[_1].AverageDistance && i < _1; i++)
			{
			}
			while (_1[num].AverageDistance > _1[_1].AverageDistance)
			{
				num--;
			}
			if (i < num)
			{
				innerPoint = _1[i];
				_1[i] = _1[num];
				_1[num] = innerPoint;
			}
		}
		innerPoint = _1[_1];
		_1[_1] = _1[num];
		_1[num] = innerPoint;
		Quicksort(_1, _1, num - 1);
		Quicksort(_1, num + 1, _1);
	}

	private static double CalcDistanceFromPointToEdge(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		double num = _1.x - _1.x;
		double num2 = _1.y - _1.y;
		double num3 = num * num + num2 * num2;
		double num4 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = _1.x - _1.x;
		num2 = _1.y - _1.y;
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
		return System.Math.Abs(_1.x * _1.y - _1.x * _1.y + _1.x * _1.y - _1.x * _1.y + _1.x * _1.y - _1.x * _1.y) / System.Math.Sqrt(num7);
	}

	public static bool Create(Vector2D[] _1, out int[] _1, int[] _1, double _1, double _1 = 1E-05)
	{
		LinkedList<Edge> linkedList = new LinkedList<Edge>();
		int num = _1.Length;
		HashSet<int> hashSet = new HashSet<int>();
		int num2 = 0;
		int num3 = _1.Length;
		for (num2 = 0; num2 < num3; num2++)
		{
			hashSet.Add(num2);
		}
		int num4 = num - 1;
		for (int i = 0; i < num; i++)
		{
			int num5 = _1[i];
			linkedList.AddLast(new Edge(_1[num4], num5));
			hashSet.Remove(num5);
			num4 = i;
		}
		InnerPoint[] array = new InnerPoint[hashSet.Count];
		LinkedListNode<Edge> linkedListNode = linkedList.First;
		while (linkedListNode != null && hashSet.Count != 0)
		{
			int v = linkedListNode.Value.V0;
			int v2 = linkedListNode.Value.V1;
			Vector2D _2 = _1[v];
			Vector2D _3 = _1[v2];
			int num6 = 0;
			foreach (int item in hashSet)
			{
				Vector2D vector2D = _1[item];
				double num7 = vector2D.x - _2.x;
				double num8 = vector2D.y - _2.y;
				double num9 = System.Math.Sqrt(num7 * num7 + num8 * num8);
				num7 = vector2D.x - _3.x;
				num8 = vector2D.y - _3.y;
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
				Vector2D _4 = _1[innerPoint2.Index];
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
				double num13 = CalcDistanceFromPointToEdge(ref _4, ref _2, ref _3);
				double num14 = CalcDistanceFromPointToEdge(ref _4, ref _1[linkedListNode3.Value.V0], ref _1[linkedListNode3.Value.V1]);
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
			double magnitude = (_2 - _3).magnitude;
			if (num15 > 0.0 && magnitude / num15 > _1)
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
		_1 = new int[linkedList.Count];
		num2 = 0;
		foreach (Edge item2 in linkedList)
		{
			_1[num2] = item2.V0;
			num2++;
		}
		return true;
	}
}
