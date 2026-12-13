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

	public Vector2D this[int _1]
	{
		get
		{
			return _vertices[_1];
		}
		set
		{
			_vertices[_1] = value;
		}
	}

	private Polygon2()
	{
	}

	public Polygon2(Vector2D[] _1)
	{
		_vertices = new Vector2D[_1.Length];
		_edges = new Edge2[_1.Length];
		Array.Copy(_1, _vertices, _1.Length);
		UpdateEdges();
	}

	public Polygon2(int _1)
	{
		_vertices = new Vector2D[_1];
		_edges = new Edge2[_1];
	}

	public static Polygon2 CreateProjected(Polygon3 _1, ProjectionPlanes _1)
	{
		Polygon2 polygon = new Polygon2(_1.VertexCount);
		switch (_1)
		{
		case ProjectionPlanes.XY:
		{
			int j = 0;
			for (int vertexCount2 = _1.VertexCount; j < vertexCount2; j++)
			{
				polygon._vertices[j] = _1[j].ToVector2XY();
			}
			break;
		}
		case ProjectionPlanes.XZ:
		{
			int k = 0;
			for (int vertexCount3 = _1.VertexCount; k < vertexCount3; k++)
			{
				polygon._vertices[k] = _1[k].ToVector2XZ();
			}
			break;
		}
		default:
		{
			int i = 0;
			for (int vertexCount = _1.VertexCount; i < vertexCount; i++)
			{
				polygon._vertices[i] = _1[i].ToVector2YZ();
			}
			break;
		}
		}
		polygon.UpdateEdges();
		return polygon;
	}

	public Edge2 GetEdge(int _1)
	{
		return _edges[_1];
	}

	public void UpdateEdges()
	{
		int num = _vertices.Length;
		int num2 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector2D  = (_edges[num2].Point1 = _vertices[i]) - (_edges[num2].Point0 = _vertices[num2]);
			_edges[num2].Length = Vector2Dex.Normalize(ref );
			_edges[num2].Direction = ;
			_edges[num2].Normal = .Perp();
			num2 = i;
		}
	}

	public void UpdateEdge(int _1)
	{
		Vector2D _2 = (_edges[_1].Point1 = _vertices[(_1 + 1) % _vertices.Length]) - (_edges[_1].Point0 = _vertices[_1]);
		_edges[_1].Length = Vector2Dex.Normalize(ref _2);
		_edges[_1].Direction = _2;
		_edges[_1].Normal = _2.Perp();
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

	public bool IsConvex(out Orientations _1, double _1 = 1E-05)
	{
		_1 = Orientations.None;
		int num = _edges.Length;
		int num2 = 0;
		int num3 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D = -_edges[num3].Direction;
			Vector2D direction = _edges[i].Direction;
			double num4 = vector2D.DotPerp(direction);
			int num5 = ((num4 < 0.0 - _1 || num4 > _1) ? ((num4 > 0.0) ? 1 : (-1)) : 0);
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
		_1 = ((num2 == 0) ? Orientations.None : ((num2 <= 0) ? Orientations.CCW : Orientations.CW));
		return _1 != Orientations.None;
	}

	public bool IsConvex(double _1 = 1E-05)
	{
		Orientations _2;
		return IsConvex(out _2);
	}

	public bool HasZeroCorners(double _1 = 1E-05)
	{
		int num = _edges.Length;
		double num2 = 1.0 - _1;
		int num3 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D = -_edges[num3].Direction;
			Vector2D direction = _edges[i].Direction;
			if (Vector2D.Dot(vector2D, direction) >= num2)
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

	public bool ContainsConvexQuadCCW(ref Vector2D _1)
	{
		if (_vertices.Length != 4)
		{
			return false;
		}
		double num = _vertices[2].y - _vertices[0].y;
		double num2 = _vertices[0].x - _vertices[2].x;
		double num3 = _1.x - _vertices[0].x;
		double num4 = _1.y - _vertices[0].y;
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
			num3 = _1.x - _vertices[1].x;
			num4 = _1.y - _vertices[1].y;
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
			num3 = _1.x - _vertices[3].x;
			num4 = _1.y - _vertices[3].y;
			if (num8 * num3 + num2 * num4 > 0.0)
			{
				return false;
			}
		}
		return true;
	}

	public bool ContainsConvexQuadCCW(Vector2D _1)
	{
		return ContainsConvexQuadCCW(ref _1);
	}

	public bool ContainsConvexQuadCW(ref Vector2D _1)
	{
		if (_vertices.Length != 4)
		{
			return false;
		}
		double num = _vertices[2].y - _vertices[0].y;
		double num2 = _vertices[0].x - _vertices[2].x;
		double num3 = _1.x - _vertices[0].x;
		double num4 = _1.y - _vertices[0].y;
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
			num3 = _1.x - _vertices[1].x;
			num4 = _1.y - _vertices[1].y;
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
			num3 = _1.x - _vertices[3].x;
			num4 = _1.y - _vertices[3].y;
			if (num8 * num3 + num2 * num4 < 0.0)
			{
				return false;
			}
		}
		return true;
	}

	public bool ContainsConvexQuadCW(Vector2D _1)
	{
		return ContainsConvexQuadCW(ref _1);
	}

	public bool ContainsConvexCCW(ref Vector2D _1)
	{
		return SubContainsPointCCW(ref _1, 0, 0);
	}

	public bool ContainsConvexCCW(Vector2D _1)
	{
		return ContainsConvexCCW(ref _1);
	}

	private bool SubContainsPointCCW(ref Vector2D _1, int _1, int _1)
	{
		int num = _vertices.Length;
		int num2 = _1 - _1;
		double num4;
		double num5;
		double num6;
		if (num2 == 1 || (num2 < 0 && num2 + num == 1))
		{
			double num3 = _vertices[_1].y - _vertices[_1].y;
			num4 = _vertices[_1].x - _vertices[_1].x;
			num5 = _1.x - _vertices[_1].x;
			num6 = _1.y - _vertices[_1].y;
			return num3 * num5 + num4 * num6 <= 0.0;
		}
		int num7;
		if (_1 < _1)
		{
			num7 = _1 + _1 >> 1;
		}
		else
		{
			num7 = _1 + _1 + num >> 1;
			if (num7 >= num)
			{
				num7 -= num;
			}
		}
		double num8 = _vertices[num7].y - _vertices[_1].y;
		num4 = _vertices[_1].x - _vertices[num7].x;
		num5 = _1.x - _vertices[_1].x;
		num6 = _1.y - _vertices[_1].y;
		if (num8 * num5 + num4 * num6 > 0.0)
		{
			return SubContainsPointCCW(ref _1, _1, num7);
		}
		return SubContainsPointCCW(ref _1, num7, _1);
	}

	public bool ContainsConvexCW(ref Vector2D _1)
	{
		return SubContainsPointCW(ref _1, 0, 0);
	}

	public bool ContainsConvexCW(Vector2D _1)
	{
		return ContainsConvexCW(ref _1);
	}

	private bool SubContainsPointCW(ref Vector2D _1, int _1, int _1)
	{
		int num = _vertices.Length;
		int num2 = _1 - _1;
		double num4;
		double num5;
		double num6;
		if (num2 == 1 || (num2 < 0 && num2 + num == 1))
		{
			double num3 = _vertices[_1].y - _vertices[_1].y;
			num4 = _vertices[_1].x - _vertices[_1].x;
			num5 = _1.x - _vertices[_1].x;
			num6 = _1.y - _vertices[_1].y;
			return num3 * num5 + num4 * num6 >= 0.0;
		}
		int num7;
		if (_1 < _1)
		{
			num7 = _1 + _1 >> 1;
		}
		else
		{
			num7 = _1 + _1 + num >> 1;
			if (num7 >= num)
			{
				num7 -= num;
			}
		}
		double num8 = _vertices[num7].y - _vertices[_1].y;
		num4 = _vertices[_1].x - _vertices[num7].x;
		num5 = _1.x - _vertices[_1].x;
		num6 = _1.y - _vertices[_1].y;
		if (num8 * num5 + num4 * num6 < 0.0)
		{
			return SubContainsPointCW(ref _1, _1, num7);
		}
		return SubContainsPointCW(ref _1, num7, _1);
	}

	public bool ContainsSimple(ref Vector2D _1)
	{
		bool flag = false;
		int num = _vertices.Length;
		int i = 0;
		int num2 = num - 1;
		for (; i < num; i++)
		{
			Vector2D vector2D = _vertices[i];
			Vector2D vector2D2 = _vertices[num2];
			if (_1.y < vector2D2.y)
			{
				if (vector2D.y <= _1.y)
				{
					double num3 = (_1.y - vector2D.y) * (vector2D2.x - vector2D.x);
					double num4 = (_1.x - vector2D.x) * (vector2D2.y - vector2D.y);
					if (num3 > num4)
					{
						flag = !flag;
					}
				}
			}
			else if (_1.y < vector2D.y)
			{
				double num5 = (_1.y - vector2D.y) * (vector2D2.x - vector2D.x);
				double num4 = (_1.x - vector2D.x) * (vector2D2.y - vector2D.y);
				if (num5 < num4)
				{
					flag = !flag;
				}
			}
			num2 = i;
		}
		return flag;
	}

	public bool ContainsSimple(Vector2D _1)
	{
		return ContainsSimple(ref _1);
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
