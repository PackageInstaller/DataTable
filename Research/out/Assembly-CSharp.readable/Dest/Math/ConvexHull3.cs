using System.Collections.Generic;

namespace Dest.Math;

internal class ConvexHull3
{
	private class Triangle
	{
		public int V0;

		public int V1;

		public int V2;

		public Triangle Adj0;

		public Triangle Adj1;

		public Triangle Adj2;

		public int Sign;

		public int Time;

		public bool OnStack;

		public Triangle(int p1, int p2, int p3)
		{
			V0 = p1;
			V1 = p2;
			V2 = p3;
			Time = -1;
		}

		public Triangle GetAdj(int p1)
		{
			return p1 switch
			{
				0 => Adj0, 
				1 => Adj1, 
				_ => Adj2, 
			};
		}

		public void SetAdj(int p1, Triangle p2)
		{
			switch (p1)
			{
			case 0:
				Adj0 = p2;
				break;
			case 1:
				Adj1 = p2;
				break;
			default:
				Adj2 = p2;
				break;
			}
		}

		public int GetV(int p1)
		{
			return p1 switch
			{
				0 => V0, 
				1 => V1, 
				_ => V2, 
			};
		}

		public int GetSign(int p1, Query3 p2)
		{
			if (p1 != Time)
			{
				Time = p1;
				Sign = p2.ToPlane(p1, V0, V1, V2);
			}
			return Sign;
		}

		public void AttachTo(Triangle p1, Triangle p2, Triangle p3)
		{
			Adj0 = p1;
			Adj1 = p2;
			Adj2 = p3;
		}

		public int DetachFrom(int p1, Triangle p2)
		{
			switch (p1)
			{
			case 0:
				Adj0 = null;
				break;
			case 1:
				Adj1 = null;
				break;
			default:
				Adj2 = null;
				break;
			}
			if (p2.Adj0 == this)
			{
				p2.Adj0 = null;
				return 0;
			}
			if (p2.Adj1 == this)
			{
				p2.Adj1 = null;
				return 1;
			}
			if (p2.Adj2 == this)
			{
				p2.Adj2 = null;
				return 2;
			}
			return -1;
		}
	}

	private class TerminatorData
	{
		public int V0;

		public int V1;

		public int NullIndex;

		public Triangle T;

		public TerminatorData(int p1 = -1, int p2 = -1, int p3 = -1, Triangle p4 = null)
		{
			NullIndex = p3;
			T = p4;
			V0 = p1;
			V1 = p2;
		}
	}

	public static bool Create(IList<Vector3D> p1, double p2, out int p3, out int[] p4)
	{
		Vector3Dex.Information information = Vector3Dex.GetInformation(p1, p2);
		if (information == null)
		{
			p3 = -1;
			p4 = null;
			return false;
		}
		int count = p1.Count;
		if (information.Dimension == 0)
		{
			p3 = 0;
			p4 = new int[1];
			return true;
		}
		if (information.Dimension == 1)
		{
			double[] array = new double[count];
			Vector3D origin = information.Origin;
			Vector3D p5 = information.Direction[0];
			for (int i = 0; i < count; i++)
			{
				Vector3D p6 = p1.get_Item(i) - origin;
				array[i] = p5.Dot(p6);
			}
			ConvexHull1.Create(array, p2, out p3, out p4);
			return true;
		}
		if (information.Dimension == 2)
		{
			Vector2D[] array2 = new Vector2D[count];
			Vector3D origin2 = information.Origin;
			Vector3D p7 = information.Direction[0];
			Vector3D p8 = information.Direction[1];
			for (int j = 0; j < count; j++)
			{
				Vector3D p9 = p1.get_Item(j) - origin2;
				array2[j] = new Vector2D(p7.Dot(p9), p8.Dot(p9));
			}
			return ConvexHull2.Create(array2, p2, out p3, out p4);
		}
		p3 = 3;
		Vector3D[] array3 = new Vector3D[count];
		Vector3D min = information.Min;
		double num = 1.0 / information.MaxRange;
		for (int k = 0; k < count; k++)
		{
			array3[k] = (p1.get_Item(k) - min) * num;
		}
		Query3 p10 = new Query3(array3);
		int p11 = information.Extreme[0];
		int num2 = information.Extreme[1];
		int num3 = information.Extreme[2];
		int num4 = information.Extreme[3];
		Triangle triangle;
		Triangle triangle2;
		Triangle triangle3;
		Triangle triangle4;
		if (information.ExtremeCCW)
		{
			triangle = new Triangle(p11, num2, num4);
			triangle2 = new Triangle(p11, num3, num2);
			triangle3 = new Triangle(p11, num4, num3);
			triangle4 = new Triangle(num2, num3, num4);
			triangle.AttachTo(triangle2, triangle4, triangle3);
			triangle2.AttachTo(triangle3, triangle4, triangle);
			triangle3.AttachTo(triangle, triangle4, triangle2);
			triangle4.AttachTo(triangle2, triangle3, triangle);
		}
		else
		{
			triangle = new Triangle(p11, num4, num2);
			triangle2 = new Triangle(p11, num2, num3);
			triangle3 = new Triangle(p11, num3, num4);
			triangle4 = new Triangle(num2, num4, num3);
			triangle.AttachTo(triangle3, triangle4, triangle2);
			triangle2.AttachTo(triangle, triangle4, triangle3);
			triangle3.AttachTo(triangle2, triangle4, triangle);
			triangle4.AttachTo(triangle, triangle3, triangle2);
		}
		HashSet<Triangle> hashSet = new HashSet<Triangle>();
		hashSet.Add(triangle);
		hashSet.Add(triangle2);
		hashSet.Add(triangle3);
		hashSet.Add(triangle4);
		for (int l = 0; l < count; l++)
		{
			if (!Update(hashSet, l, p10))
			{
				p3 = -1;
				p4 = null;
				return false;
			}
		}
		ExtractIndices(hashSet, out p4);
		return true;
	}

	private static bool Update(HashSet<Triangle> p1, int p2, Query3 p3)
	{
		Triangle triangle = null;
		foreach (Triangle item in p1)
		{
			if (item.GetSign(p2, p3) > 0)
			{
				triangle = item;
				break;
			}
		}
		if (triangle == null)
		{
			return true;
		}
		Stack<Triangle> stack = new Stack<Triangle>();
		stack.Push(triangle);
		triangle.OnStack = true;
		Dictionary<int, TerminatorData> dictionary = new Dictionary<int, TerminatorData>();
		int v2;
		Triangle triangle2;
		int v;
		while (stack.Count != 0)
		{
			triangle2 = stack.Pop();
			triangle2.OnStack = false;
			for (int i = 0; i < 3; i++)
			{
				Triangle adj = triangle2.GetAdj(i);
				if (adj == null)
				{
					continue;
				}
				int p4 = triangle2.DetachFrom(i, adj);
				if (adj.GetSign(p2, p3) > 0)
				{
					if (!adj.OnStack)
					{
						stack.Push(adj);
						adj.OnStack = true;
					}
				}
				else
				{
					v = triangle2.GetV(i);
					v2 = triangle2.GetV((i + 1) % 3);
					dictionary.set_Item(v, new TerminatorData(v, v2, p4, adj));
				}
			}
			p1.Remove(triangle2);
		}
		int count = dictionary.Count;
		if (count < 3)
		{
			return false;
		}
		Dictionary<int, TerminatorData>.Enumerator enumerator2 = dictionary.GetEnumerator();
		enumerator2.MoveNext();
		KeyValuePair<int, TerminatorData> current2 = enumerator2.Current;
		v = current2.Value.V0;
		v2 = current2.Value.V1;
		triangle2 = new Triangle(p2, v, v2);
		p1.Add(triangle2);
		int v3 = current2.Value.V0;
		Triangle triangle3 = triangle2;
		triangle2.Adj1 = current2.Value.T;
		current2.Value.T.SetAdj(current2.Value.NullIndex, triangle2);
		for (int i = 1; i < count; i++)
		{
			if (!dictionary.TryGetValue(v2, out var value))
			{
				return false;
			}
			v = v2;
			v2 = value.V1;
			Triangle triangle4 = new Triangle(p2, v, v2);
			p1.Add(triangle4);
			triangle4.Adj1 = value.T;
			value.T.SetAdj(value.NullIndex, triangle4);
			triangle4.Adj0 = triangle2;
			triangle2.Adj2 = triangle4;
			triangle2 = triangle4;
		}
		if (v2 != v3)
		{
			return false;
		}
		triangle3.Adj0 = triangle2;
		triangle2.Adj2 = triangle3;
		return true;
	}

	private static void ExtractIndices(HashSet<Triangle> p1, out int[] p2)
	{
		int count = p1.Count;
		p2 = new int[3 * count];
		int num = 0;
		foreach (Triangle item in p1)
		{
			p2[num] = item.V0;
			num++;
			p2[num] = item.V1;
			num++;
			p2[num] = item.V2;
			num++;
		}
		p1.Clear();
	}
}
