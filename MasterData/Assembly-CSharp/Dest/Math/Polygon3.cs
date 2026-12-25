using System;
using System.Text;

namespace Dest.Math;

public class Polygon3
{
	private Vector3D[] _vertices;

	private Edge3[] _edges;

	private Plane3 _plane;

	public Vector3D[] Vertices => _vertices;

	public Edge3[] Edges => _edges;

	public int VertexCount => _vertices.Length;

	public Vector3D this[int p1]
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

	public Plane3 Plane
	{
		get
		{
			return _plane;
		}
		set
		{
			_plane = value;
		}
	}

	private Polygon3()
	{
	}

	public Polygon3(Vector3D[] p1, Plane3 p2)
	{
		_vertices = new Vector3D[p1.Length];
		_edges = new Edge3[p1.Length];
		Array.Copy(p1, _vertices, p1.Length);
		_plane = p2;
		UpdateEdges();
	}

	public Polygon3(int p1, Plane3 p2)
	{
		_vertices = new Vector3D[p1];
		_edges = new Edge3[p1];
		_plane = p2;
	}

	public void SetVertexProjected(int p1, Vector3D p2)
	{
		double num = _plane.Normal.Dot(p2) - _plane.Constant;
		_vertices[p1] = p2 - num * _plane.Normal;
	}

	public void ProjectVertices()
	{
		int i = 0;
		for (int num = _vertices.Length; i < num; i++)
		{
			double num2 = _plane.Normal.Dot(_vertices[i]) - _plane.Constant;
			_vertices[i] -= num2 * _plane.Normal;
		}
	}

	public Edge3 GetEdge(int p1)
	{
		return _edges[p1];
	}

	public void UpdateEdges()
	{
		int num = _vertices.Length;
		int num2 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector3D p = (_edges[num2].Point1 = _vertices[i]) - (_edges[num2].Point0 = _vertices[num2]);
			_edges[num2].Length = Vector3Dex.Normalize(ref p);
			_edges[num2].Direction = p;
			_edges[num2].Normal = _plane.Normal.Cross(p);
			num2 = i;
		}
	}

	public void UpdateEdge(int p1)
	{
		Vector3D p2 = (_edges[p1].Point1 = _vertices[(p1 + 1) % _vertices.Length]) - (_edges[p1].Point0 = _vertices[p1]);
		_edges[p1].Length = Vector3Dex.Normalize(ref p2);
		_edges[p1].Direction = p2;
		_edges[p1].Normal = _plane.Normal.Cross(p2);
	}

	public Vector3D CalcCenter()
	{
		Vector3D vector3D = _vertices[0];
		int num = _vertices.Length;
		for (int i = 1; i < num; i++)
		{
			vector3D += _vertices[i];
		}
		return vector3D / num;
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

	public bool HasZeroCorners(double p1 = 1E-05)
	{
		int num = _edges.Length;
		double num2 = 1.0 - p1;
		int num3 = num - 1;
		for (int i = 0; i < num; i++)
		{
			Vector3D p2 = -_edges[num3].Direction;
			Vector3D direction = _edges[i].Direction;
			if (Vector3D.Dot(p2, direction) >= num2)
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
			Vector3D vector3D = _vertices[i];
			int num3 = num - i;
			_vertices[i] = _vertices[num3];
			_vertices[num3] = vector3D;
		}
		UpdateEdges();
	}

	public Segment3[] ToSegmentArray()
	{
		Segment3[] array = new Segment3[_edges.Length];
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			array[i] = new Segment3(_edges[i].Point0, _edges[i].Point1);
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
