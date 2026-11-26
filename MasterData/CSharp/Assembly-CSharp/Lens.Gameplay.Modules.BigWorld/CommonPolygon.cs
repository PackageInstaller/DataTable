using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CommonPolygon
{
	private const float EPSILON = 1E-06f;

	private List<Vector3> m_vertices = new List<Vector3>();

	public IReadOnlyList<Vector3> Vertices => m_vertices;

	public CommonPolygon()
	{
	}

	public CommonPolygon(List<Vector3> vertices)
	{
		m_vertices = new List<Vector3>(vertices);
	}

	public void Init(List<Vector3> vertices)
	{
		m_vertices.Clear();
		foreach (Vector3 vertex in vertices)
		{
			m_vertices.Add(vertex);
		}
	}

	public void Init(List<Vector3> vertices, Vector3 offset)
	{
		m_vertices.Clear();
		foreach (Vector3 vertex in vertices)
		{
			m_vertices.Add(vertex + offset);
		}
	}

	public bool IsInPolygon(Vector3 p)
	{
		int count = m_vertices.Count;
		if (count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			float x = m_vertices.get_Item(num).x;
			float z = m_vertices.get_Item(num).z;
			float x2 = m_vertices.get_Item(index).x;
			float z2 = m_vertices.get_Item(index).z;
			if (IsOnSegment(m_vertices.get_Item(index), m_vertices.get_Item(num), p))
			{
				return true;
			}
			if (z > p.z != z2 > p.z && p.x < (x2 - x) * (p.z - z) / (z2 - z) + x)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private bool IsOnSegment(Vector3 a, Vector3 b, Vector3 p)
	{
		if (Mathf.Abs((p.x - a.x) * (b.z - a.z) - (p.z - a.z) * (b.x - a.x)) > 1E-06f)
		{
			return false;
		}
		float num = (p.x - a.x) * (b.x - a.x) + (p.z - a.z) * (b.z - a.z);
		if (num < -1E-06f)
		{
			return false;
		}
		float num2 = (b.x - a.x) * (b.x - a.x) + (b.z - a.z) * (b.z - a.z);
		if (num > num2 + 1E-06f)
		{
			return false;
		}
		return true;
	}

	public bool IsCircleInPolygon(Vector3 p, float radius)
	{
		if (m_vertices == null || m_vertices.Count < 3 || radius < 0f)
		{
			return false;
		}
		if (radius < 1E-06f)
		{
			return IsInPolygon(p);
		}
		if (!IsInPolygon(p))
		{
			return false;
		}
		int count = m_vertices.Count;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			if (PointToSegmentDistance(p, m_vertices.get_Item(i), m_vertices.get_Item(index)) < radius)
			{
				return false;
			}
		}
		return true;
	}

	private float PointToSegmentDistance(Vector3 p, Vector3 a, Vector3 b)
	{
		float num = b.x - a.x;
		float num2 = b.z - a.z;
		float num3 = num * num + num2 * num2;
		if (num3 < 1E-06f)
		{
			return Mathf.Sqrt((p.x - a.x) * (p.x - a.x) + (p.z - a.z) * (p.z - a.z));
		}
		float value = ((p.x - a.x) * num + (p.z - a.z) * num2) / num3;
		value = Mathf.Clamp01(value);
		float num4 = a.x + value * num;
		float num5 = a.z + value * num2;
		return Mathf.Sqrt((p.x - num4) * (p.x - num4) + (p.z - num5) * (p.z - num5));
	}

	public Vector3 GetFarthestPointAlongDirection(Vector3 direction)
	{
		direction.y = 0f;
		float num = float.MinValue;
		Vector3 result = default;
		foreach (Vector3 vertex in m_vertices)
		{
			float num2 = Vector3.Dot(new Vector3(vertex.x, 0f, vertex.z), direction);
			if (num2 > num)
			{
				num = num2;
				result = vertex;
			}
		}
		return result;
	}

	public List<Vector3> FindForwardPoints(Vector3 center, Vector3 yAxis)
	{
		center.y = 0f;
		yAxis.y = 0f;
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 vertex in m_vertices)
		{
			if (Vector3.Angle(new Vector3(vertex.x, 0f, vertex.z) - center, yAxis) < 90f)
			{
				list.Add(vertex);
			}
		}
		return list;
	}

	public List<Vector3> FindBackPoints(Vector3 center, Vector3 yAxis)
	{
		center.y = 0f;
		yAxis.y = 0f;
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 vertex in m_vertices)
		{
			if (Vector3.Angle(new Vector3(vertex.x, 0f, vertex.z) - center, yAxis) > 90f)
			{
				list.Add(vertex);
			}
		}
		return list;
	}
}
