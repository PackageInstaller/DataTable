using System;
using System.Text;

namespace Dest.Math;

public class Polygon2
{
	private Vector2D[] _vertices;

	private Edge2[] _edges;

	public Vector2D[] Vertices => _vertices;

	public Edge2[] Edges => _edges;

	public int VertexCount => _vertices.Length;

	public Vector2D this[int p1]
	{
		get
		{
			return _vertices[p1];
		}
		set
		{
			_vertices[p1] = value;
		}
	}

	private Polygon2()
	{
	}

	public Polygon2(Vector2D[] p1)
	{
		_vertices = new Vector2D[p1.Length];
		_edges = new Edge2[p1.Length];
		Array.Copy(p1, _vertices, p1.Length);
		UpdateEdges();
	}

	public Polygon2(int p1)
	{
		_vertices = new Vector2D[p1];
		_edges = new Edge2[p1];
	}

	public static Polygon2 CreateProjected(Polygon3 p1, ProjectionPlanes p2)
	{
		Polygon2 polygon = new Polygon2(p1.VertexCount);
		switch (p2)
		{
		case ProjectionPlanes.XY:
		{
			int j = 0;
			for (int vertexCount2 = p1.VertexCount; j < vertexCount2; j++)
			{
				polygon._vertices[j] = p1[j].ToVector2XY();
			}
			break;
		}
		case ProjectionPlanes.XZ:
		{
			int k = 0;
			for (int vertexCount3 = p1.VertexCount; k < vertexCount3; k++)
			{
				polygon._vertices[k] = p1[k].ToVector2XZ();
			}
			break;
		}
		default:
		{
			int i = 0;
			for (int vertexCount = p1.VertexCount; i < vertexCount; i++)
			{
				polygon._vertices[i] = p1[i].ToVector2YZ();
			}
			break;
		}
		}
		polygon.UpdateEdges();
		return polygon;
	}

	public Edge2 GetEdge(int p1)
	{
		return _edges[p1];
	}

	public void UpdateEdges()
	{
		int num = _vertices.Length;
		int num2 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector2D p = (_edges[num2].Point1 = _vertices[i]) - (_edges[num2].Point0 = _vertices[num2]);
			_edges[num2].Length = Vector2Dex.Normalize(ref p);
			_edges[num2].Direction = p;
			_edges[num2].Normal = p.Perp();
			num2 = i;
		}
	}

	public void UpdateEdge(int p1)
	{
		Vector2D p2 = (_edges[p1].Point1 = _vertices[(p1 + 1) % _vertices.Length]) - (_edges[p1].Point0 = _vertices[p1]);
		_edges[p1].Length = Vector2Dex.Normalize(ref p2);
		_edges[p1].Direction = p2;
		_edges[p1].Normal = p2.Perp();
	}

	public Vector2D CalcCenter()
	{
		Vector2D vector2D = _vertices[0];
		int num = _vertices.Length;
		for (int i = 1; i < num; i++)
		{
			vector2D += _vertices[i];
		}
		return vector2D / num;
	}

	public double CalcPerimeter()
	{
		double num = 0.0;
		int i = 0;
		for (int num2 = _edges.Length; i < num2; i++)
		{
			num += _edges[i].Length;
		}
		return num;
	}

	public double CalcArea()
	{
		int num = _vertices.Length - 1;
		double num2 = _vertices[0][0] * (_vertices[1][1] - _vertices[num][1]) + _vertices[num][0] * (_vertices[0][1] - _vertices[num - 1][1]);
		int num3 = 0;
		int num4 = 1;
		int num5 = 2;
		while (num4 < num)
		{
			num2 += _vertices[num4][0] * (_vertices[num5][1] - _vertices[num3][1]);
			num3++;
			num4++;
			num5++;
		}
		num2 *= 0.5;
		return System.Math.Abs(num2);
	}

	public bool IsConvex(out Orientations p1, double p2 = 1E-05)
	{
		p1 = Orientations.None;
		int num = _edges.Length;
		int num2 = 0;
		int num3 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector2D p3 = -_edges[num3].Direction;
			Vector2D direction = _edges[i].Direction;
			double num4 = p3.DotPerp(direction);
			int num5 = ((num4 < 0.0 - p2 || num4 > p2) ? ((num4 > 0.0) ? 1 : (-1)) : 0);
			if (num5 != 0)
			{
				if (num2 != 0)
				{
					if ((num2 > 0 && num5 < 0) || (num2 < 0 && num5 > 0))
					{
						return false;
					}
				}
				else
				{
					num2 += num5;
				}
			}
			num3 = i;
		}
		p1 = ((num2 == 0) ? Orientations.None : ((num2 <= 0) ? Orientations.CCW : Orientations.CW));
		return p1 != Orientations.None;
	}

	public bool IsConvex(double p1 = 1E-05)
	{
		Orientations p2;
		return IsConvex(out p2);
	}

	public bool HasZeroCorners(double p1 = 1E-05)
	{
		int num = _edges.Length;
		double num2 = 1.0 - p1;
		int num3 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector2D p2 = -_edges[num3].Direction;
			Vector2D direction = _edges[i].Direction;
			if (Vector2D.Dot(p2, direction) >= num2)
			{
				return true;
			}
			num3 = i;
		}
		return false;
	}

	public void ReverseVertices()
	{
		int num = _vertices.Length;
		int num2 = num / 2;
		num--;
		for (int i = 0; i < num2; i++)
		{
			Vector2D vector2D = _vertices[i];
			int num3 = num - i;
			_vertices[i] = _vertices[num3];
			_vertices[num3] = vector2D;
		}
		UpdateEdges();
	}

	public bool ContainsConvexQuadCCW(ref Vector2D p1)
	{
		if (_vertices.Length != 4)
		{
			return false;
		}
		double num = _vertices[2].y - _vertices[0].y;
		double num2 = _vertices[0].x - _vertices[2].x;
		double num3 = p1.x - _vertices[0].x;
		double num4 = p1.y - _vertices[0].y;
		if (num * num3 + num2 * num4 > 0.0)
		{
			double num5 = _vertices[1].y - _vertices[0].y;
			num2 = _vertices[0].x - _vertices[1].x;
			if (num5 * num3 + num2 * num4 > 0.0)
			{
				return false;
			}
			double num6 = _vertices[2].y - _vertices[1].y;
			num2 = _vertices[1].x - _vertices[2].x;
			num3 = p1.x - _vertices[1].x;
			num4 = p1.y - _vertices[1].y;
			if (num6 * num3 + num2 * num4 > 0.0)
			{
				return false;
			}
		}
		else
		{
			double num7 = _vertices[0].y - _vertices[3].y;
			num2 = _vertices[3].x - _vertices[0].x;
			if (num7 * num3 + num2 * num4 > 0.0)
			{
				return false;
			}
			double num8 = _vertices[3].y - _vertices[2].y;
			num2 = _vertices[2].x - _vertices[3].x;
			num3 = p1.x - _vertices[3].x;
			num4 = p1.y - _vertices[3].y;
			if (num8 * num3 + num2 * num4 > 0.0)
			{
				return false;
			}
		}
		return true;
	}

	public bool ContainsConvexQuadCCW(Vector2D p1)
	{
		return ContainsConvexQuadCCW(ref p1);
	}

	public bool ContainsConvexQuadCW(ref Vector2D p1)
	{
		if (_vertices.Length != 4)
		{
			return false;
		}
		double num = _vertices[2].y - _vertices[0].y;
		double num2 = _vertices[0].x - _vertices[2].x;
		double num3 = p1.x - _vertices[0].x;
		double num4 = p1.y - _vertices[0].y;
		if (num * num3 + num2 * num4 < 0.0)
		{
			double num5 = _vertices[1].y - _vertices[0].y;
			num2 = _vertices[0].x - _vertices[1].x;
			if (num5 * num3 + num2 * num4 < 0.0)
			{
				return false;
			}
			double num6 = _vertices[2].y - _vertices[1].y;
			num2 = _vertices[1].x - _vertices[2].x;
			num3 = p1.x - _vertices[1].x;
			num4 = p1.y - _vertices[1].y;
			if (num6 * num3 + num2 * num4 < 0.0)
			{
				return false;
			}
		}
		else
		{
			double num7 = _vertices[0].y - _vertices[3].y;
			num2 = _vertices[3].x - _vertices[0].x;
			if (num7 * num3 + num2 * num4 < 0.0)
			{
				return false;
			}
			double num8 = _vertices[3].y - _vertices[2].y;
			num2 = _vertices[2].x - _vertices[3].x;
			num3 = p1.x - _vertices[3].x;
			num4 = p1.y - _vertices[3].y;
			if (num8 * num3 + num2 * num4 < 0.0)
			{
				return false;
			}
		}
		return true;
	}

	public bool ContainsConvexQuadCW(Vector2D p1)
	{
		return ContainsConvexQuadCW(ref p1);
	}

	public bool ContainsConvexCCW(ref Vector2D p1)
	{
		return SubContainsPointCCW(ref p1, 0, 0);
	}

	public bool ContainsConvexCCW(Vector2D p1)
	{
		return ContainsConvexCCW(ref p1);
	}

	private bool SubContainsPointCCW(ref Vector2D p1, int p2, int p3)
	{
		int num = _vertices.Length;
		int num2 = p3 - p2;
		double num4;
		double num5;
		double num6;
		if (num2 == 1 || (num2 < 0 && num2 + num == 1))
		{
			double num3 = _vertices[p3].y - _vertices[p2].y;
			num4 = _vertices[p2].x - _vertices[p3].x;
			num5 = p1.x - _vertices[p2].x;
			num6 = p1.y - _vertices[p2].y;
			return num3 * num5 + num4 * num6 <= 0.0;
		}
		int num7;
		if (p2 < p3)
		{
			num7 = p2 + p3 >> 1;
		}
		else
		{
			num7 = p2 + p3 + num >> 1;
			if (num7 >= num)
			{
				num7 -= num;
			}
		}
		double num8 = _vertices[num7].y - _vertices[p2].y;
		num4 = _vertices[p2].x - _vertices[num7].x;
		num5 = p1.x - _vertices[p2].x;
		num6 = p1.y - _vertices[p2].y;
		if (num8 * num5 + num4 * num6 > 0.0)
		{
			return SubContainsPointCCW(ref p1, p2, num7);
		}
		return SubContainsPointCCW(ref p1, num7, p3);
	}

	public bool ContainsConvexCW(ref Vector2D p1)
	{
		return SubContainsPointCW(ref p1, 0, 0);
	}

	public bool ContainsConvexCW(Vector2D p1)
	{
		return ContainsConvexCW(ref p1);
	}

	private bool SubContainsPointCW(ref Vector2D p1, int p2, int p3)
	{
		int num = _vertices.Length;
		int num2 = p3 - p2;
		double num4;
		double num5;
		double num6;
		if (num2 == 1 || (num2 < 0 && num2 + num == 1))
		{
			double num3 = _vertices[p3].y - _vertices[p2].y;
			num4 = _vertices[p2].x - _vertices[p3].x;
			num5 = p1.x - _vertices[p2].x;
			num6 = p1.y - _vertices[p2].y;
			return num3 * num5 + num4 * num6 >= 0.0;
		}
		int num7;
		if (p2 < p3)
		{
			num7 = p2 + p3 >> 1;
		}
		else
		{
			num7 = p2 + p3 + num >> 1;
			if (num7 >= num)
			{
				num7 -= num;
			}
		}
		double num8 = _vertices[num7].y - _vertices[p2].y;
		num4 = _vertices[p2].x - _vertices[num7].x;
		num5 = p1.x - _vertices[p2].x;
		num6 = p1.y - _vertices[p2].y;
		if (num8 * num5 + num4 * num6 < 0.0)
		{
			return SubContainsPointCW(ref p1, p2, num7);
		}
		return SubContainsPointCW(ref p1, num7, p3);
	}

	public bool ContainsSimple(ref Vector2D p1)
	{
		bool flag = false;
		int num = _vertices.Length;
		int i = 0;
		int num2 = num - 1;
		for (; i < num; i++)
		{
			Vector2D vector2D = _vertices[i];
			Vector2D vector2D2 = _vertices[num2];
			if (p1.y < vector2D2.y)
			{
				if (vector2D.y <= p1.y)
				{
					double num3 = (p1.y - vector2D.y) * (vector2D2.x - vector2D.x);
					double num4 = (p1.x - vector2D.x) * (vector2D2.y - vector2D.y);
					if (num3 > num4)
					{
						flag = !flag;
					}
				}
			}
			else if (p1.y < vector2D.y)
			{
				double num5 = (p1.y - vector2D.y) * (vector2D2.x - vector2D.x);
				double num4 = (p1.x - vector2D.x) * (vector2D2.y - vector2D.y);
				if (num5 < num4)
				{
					flag = !flag;
				}
			}
			num2 = i;
		}
		return flag;
	}

	public bool ContainsSimple(Vector2D p1)
	{
		return ContainsSimple(ref p1);
	}

	public Segment2[] ToSegmentArray()
	{
		Segment2[] array = new Segment2[_edges.Length];
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			array[i] = new Segment2(_edges[i].Point0, _edges[i].Point1);
		}
		return array;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[VertexCount: " + _vertices.Length);
		int i = 0;
		for (int num = _vertices.Length; i < num; i++)
		{
			stringBuilder.Append($" V{i.ToString()}: {_vertices[i].ToStringEx()}");
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
