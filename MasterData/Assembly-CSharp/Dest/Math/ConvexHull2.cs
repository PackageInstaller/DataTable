using System.Collections.Generic;

namespace Dest.Math;

internal class ConvexHull2
{
	private class Edge
	{
		public int V0;

		public int V1;

		public Edge E0;

		public Edge E1;

		public int Sign;

		public int Time;

		public Edge(int _1, int _1)
		{
			V0 = _1;
			V1 = _1;
			Time = -1;
		}

		public int GetSign(int _1, Query2 _1)
		{
			if (_1 != Time)
			{
				Time = _1;
				Sign = _1.ToLine(_1, V0, V1);
			}
			return Sign;
		}

		public void Insert(Edge _1, Edge _1)
		{
			_1.E1 = this;
			_1.E0 = this;
			E0 = _1;
			E1 = _1;
		}

		public void DeleteSelf()
		{
			if (E0 != null)
			{
				E0.E1 = null;
			}
			if (E1 != null)
			{
				E1.E0 = null;
			}
		}

		public void GetIndices(out int[] _1)
		{
			int num = 0;
			Edge edge = this;
			do
			{
				num++;
				edge = edge.E1;
			}
			while (edge != this);
			_1 = new int[num];
			num = 0;
			edge = this;
			do
			{
				_1[num] = edge.V0;
				num++;
				edge = edge.E1;
			}
			while (edge != this);
		}
	}

	public static bool Create(IList<Vector2D> _1, double _1, out int _1, out int[] _1)
	{
		Vector2Dex.Information information = Vector2Dex.GetInformation(_1, _1);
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
			Vector2D origin = information.Origin;
			Vector2D vector2D = information.Direction[0];
			for (int i = 0; i < count; i++)
			{
				Vector2D vector2D2 = _1.get_Item(i) - origin;
				array[i] = vector2D.Dot(vector2D2);
			}
			ConvexHull1.Create(array, _1, out _1, out _1);
			return true;
		}
		_1 = 2;
		Vector2D[] array2 = new Vector2D[count];
		Vector2D min = information.Min;
		double num = 1.0 / information.MaxRange;
		for (int j = 0; j < count; j++)
		{
			array2[j] = (_1.get_Item(j) - min) * num;
		}
		Query2 query = new Query2(array2);
		int num2 = information.Extreme[0];
		int num3 = information.Extreme[1];
		int num4 = information.Extreme[2];
		Edge edge;
		Edge edge2;
		Edge edge3;
		if (information.ExtremeCCW)
		{
			edge = new Edge(num2, num3);
			edge2 = new Edge(num3, num4);
			edge3 = new Edge(num4, num2);
		}
		else
		{
			edge = new Edge(num2, num4);
			edge2 = new Edge(num4, num3);
			edge3 = new Edge(num3, num2);
		}
		edge.Insert(edge3, edge2);
		edge2.Insert(edge, edge3);
		edge3.Insert(edge2, edge);
		Edge _2 = edge;
		for (int k = 0; k < count; k++)
		{
			if (!Update(ref _2, k, query))
			{
				_1 = -1;
				_1 = null;
				return false;
			}
		}
		_2.GetIndices(out _1);
		return true;
	}

	private static bool Update(ref Edge _1, int _1, Query2 _1)
	{
		Edge edge = null;
		Edge edge2 = _1;
		do
		{
			if (edge2.GetSign(_1, _1) > 0)
			{
				edge = edge2;
				break;
			}
			edge2 = edge2.E1;
		}
		while (edge2 != _1);
		if (edge == null)
		{
			return true;
		}
		Edge e = edge.E0;
		if (e == null)
		{
			return false;
		}
		Edge e2 = edge.E1;
		if (e2 == null)
		{
			return false;
		}
		edge.DeleteSelf();
		while (e.GetSign(_1, _1) > 0)
		{
			_1 = e;
			e = e.E0;
			if (e == null)
			{
				return false;
			}
			e.E1.DeleteSelf();
		}
		while (e2.GetSign(_1, _1) > 0)
		{
			_1 = e2;
			e2 = e2.E1;
			if (e2 == null)
			{
				return false;
			}
			e2.E0.DeleteSelf();
		}
		Edge edge3 = new Edge(e.V1, _1);
		Edge edge4 = new Edge(_1, e2.V0);
		edge3.Insert(e, edge4);
		edge4.Insert(edge3, e2);
		_1 = edge3;
		return true;
	}
}
