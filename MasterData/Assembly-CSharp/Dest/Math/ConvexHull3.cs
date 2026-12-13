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

		public Triangle(int _1, int _1, int _1)
		{
			V0 = _1;
			V1 = _1;
			V2 = _1;
			Time = -1;
		}

		public Triangle GetAdj(int _1)
		{
			return _1 switch
			{
				0 => Adj0, 
				1 => Adj1, 
				_ => Adj2, 
			};
		}

		public void SetAdj(int _1, Triangle _1)
		{
			switch (_1)
			{
			case 0:
				Adj0 = _1;
				break;
			case 1:
				Adj1 = _1;
				break;
			default:
				Adj2 = _1;
				break;
			}
		}

		public int GetV(int _1)
		{
			return _1 switch
			{
				0 => V0, 
				1 => V1, 
				_ => V2, 
			};
		}

		public int GetSign(int _1, Query3 _1)
		{
			if (_1 != Time)
			{
				Time = _1;
				Sign = _1.ToPlane(_1, V0, V1, V2);
			}
			return Sign;
		}

		public void AttachTo(Triangle _1, Triangle _1, Triangle _1)
		{
			Adj0 = _1;
			Adj1 = _1;
			Adj2 = _1;
		}

		public int DetachFrom(int _1, Triangle _1)
		{
			switch (_1)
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
			if (_1.Adj0 == this)
			{
				_1.Adj0 = null;
				return 0;
			}
			if (_1.Adj1 == this)
			{
				_1.Adj1 = null;
				return 1;
			}
			if (_1.Adj2 == this)
			{
				_1.Adj2 = null;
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

		public TerminatorData(int _1 = -1, int _1 = -1, int _1 = -1, Triangle _1 = null)
		{
			NullIndex = _1;
			T = _1;
			V0 = _1;
			V1 = _1;
		}
	}

	public static bool Create(IList<Vector3D> _1, double _1, out int _1, out int[] _1)
	{
		Vector3Dex.Information information = Vector3Dex.GetInformation(_1, _1);
		if (information == null)
		{
			_1 = -1;
			_1 = null;
			return false;
		}
		int count = _1.Count;
		if (information.Dimension == 0)
		{
			_1 = 0;
			_1 = new int[1];
			return true;
		}
		if (information.Dimension == 1)
		{
			double[] array = new double[count];
			Vector3D origin = information.Origin;
			Vector3D vector3D = information.Direction[0];
			for (int i = 0; i < count; i++)
			{
				Vector3D vector3D2 = _1.get_Item(i) - origin;
				array[i] = vector3D.Dot(vector3D2);
			}
			ConvexHull1.Create(array, _1, out _1, out _1);
			return true;
		}
		if (information.Dimension == 2)
		{
			Vector2D[] array2 = new Vector2D[count];
			Vector3D origin2 = information.Origin;
			Vector3D vector3D3 = information.Direction[0];
			Vector3D vector3D4 = information.Direction[1];
			for (int j = 0; j < count; j++)
			{
				Vector3D vector3D5 = _1.get_Item(j) - origin2;
				array2[j] = new Vector2D(vector3D3.Dot(vector3D5), vector3D4.Dot(vector3D5));
			}
			return ConvexHull2.Create(array2, _1, out _1, out _1);
		}
		_1 = 3;
		Vector3D[] array3 = new Vector3D[count];
		Vector3D min = information.Min;
		double num = 1.0 / information.MaxRange;
		for (int k = 0; k < count; k++)
		{
			array3[k] = (_1.get_Item(k) - min) * num;
		}
		Query3 query = new Query3(array3);
		int num2 = information.Extreme[0];
		int num3 = information.Extreme[1];
		int num4 = information.Extreme[2];
		int num5 = information.Extreme[3];
		Triangle triangle;
		Triangle triangle2;
		Triangle triangle3;
		Triangle triangle4;
		if (information.ExtremeCCW)
		{
			triangle = new Triangle(num2, num3, num5);
			triangle2 = new Triangle(num2, num4, num3);
			triangle3 = new Triangle(num2, num5, num4);
			triangle4 = new Triangle(num3, num4, num5);
			triangle.AttachTo(triangle2, triangle4, triangle3);
			triangle2.AttachTo(triangle3, triangle4, triangle);
			triangle3.AttachTo(triangle, triangle4, triangle2);
			triangle4.AttachTo(triangle2, triangle3, triangle);
		}
		else
		{
			triangle = new Triangle(num2, num5, num3);
			triangle2 = new Triangle(num2, num3, num4);
			triangle3 = new Triangle(num2, num4, num5);
			triangle4 = new Triangle(num3, num5, num4);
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
			if (!Update(hashSet, l, query))
			{
				_1 = -1;
				_1 = null;
				return false;
			}
		}
		ExtractIndices(hashSet, out _1);
		return true;
	}

	private static bool Update(HashSet<Triangle> _1, int _1, Query3 _1)
	{
		Triangle triangle = null;
		foreach (Triangle item in _1)
		{
			if (item.GetSign(_1, _1) > 0)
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
				int num = triangle2.DetachFrom(i, adj);
				if (adj.GetSign(_1, _1) > 0)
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
					dictionary.set_Item(v, new TerminatorData(v, v2, num, adj));
				}
			}
			_1.Remove(triangle2);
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
		triangle2 = new Triangle(_1, v, v2);
		_1.Add(triangle2);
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
			Triangle triangle4 = new Triangle(_1, v, v2);
			_1.Add(triangle4);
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

	private static void ExtractIndices(HashSet<Triangle> _1, out int[] _1)
	{
		int count = _1.Count;
		_1 = new int[3 * count];
		int num = 0;
		foreach (Triangle item in _1)
		{
			_1[num] = item.V0;
			num++;
			_1[num] = item.V1;
			num++;
			_1[num] = item.V2;
			num++;
		}
		_1.Clear();
	}
}
