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

		public Edge(int p1, int p2)
		{
			V0 = p1;
			V1 = p2;
			Time = -1;
		}

		public int GetSign(int p1, Query2 p2)
		{
			if (p1 != Time)
			{
				Time = p1;
				Sign = p2.ToLine(p1, V0, V1);
			}
			return Sign;
		}

		public void Insert(Edge p1, Edge p2)
		{
			p1.E1 = this;
			p2.E0 = this;
			E0 = p1;
			E1 = p2;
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

		public void GetIndices(out int[] p1)
		{
			int num = 0;
			Edge edge = this;
			do
			{
				num++;
				edge = edge.E1;
			}
			while (edge != this);
			p1 = new int[num];
			num = 0;
			edge = this;
			do
			{
				p1[num] = edge.V0;
				num++;
				edge = edge.E1;
			}
			while (edge != this);
		}
	}

	public static bool Create(IList<Vector2D> p1, double p2, out int p3, out int[] p4)
	{
		Vector2Dex.Information information = Vector2Dex.GetInformation(p1, p2);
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
			Vector2D origin = information.Origin;
			Vector2D p5 = information.Direction[0];
			for (int i = 0; i < count; i++)
			{
				Vector2D p6 = p1.get_Item(i) - origin;
				array[i] = p5.Dot(p6);
			}
			ConvexHull1.Create(array, p2, out p3, out p4);
			return true;
		}
		p3 = 2;
		Vector2D[] array2 = new Vector2D[count];
		Vector2D min = information.Min;
		double num = 1.0 / information.MaxRange;
		for (int j = 0; j < count; j++)
		{
			array2[j] = (p1.get_Item(j) - min) * num;
		}
		Query2 p7 = new Query2(array2);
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
		Edge p8 = edge;
		for (int k = 0; k < count; k++)
		{
			if (!Update(ref p8, k, p7))
			{
				p3 = -1;
				p4 = null;
				return false;
			}
		}
		p8.GetIndices(out p4);
		return true;
	}

	private static bool Update(ref Edge p1, int p2, Query2 p3)
	{
		Edge edge = null;
		Edge edge2 = p1;
		do
		{
			if (edge2.GetSign(p2, p3) > 0)
			{
				edge = edge2;
				break;
			}
			edge2 = edge2.E1;
		}
		while (edge2 != p1);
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
		while (e.GetSign(p2, p3) > 0)
		{
			p1 = e;
			e = e.E0;
			if (e == null)
			{
				return false;
			}
			e.E1.DeleteSelf();
		}
		while (e2.GetSign(p2, p3) > 0)
		{
			p1 = e2;
			e2 = e2.E1;
			if (e2 == null)
			{
				return false;
			}
			e2.E0.DeleteSelf();
		}
		Edge edge3 = new Edge(e.V1, p2);
		Edge edge4 = new Edge(p2, e2.V0);
		edge3.Insert(e, edge4);
		edge4.Insert(edge3, e2);
		p1 = edge3;
		return true;
	}
}
