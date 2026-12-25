using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.TAT.Common;

[Serializable]
public class CTriangleGroup
{
	public List<CTriangle> m_triangles;

	public CTriangleGroup()
	{
		m_triangles = new List<CTriangle>();
	}

	public CTriangleGroup(int p1 = 20)
	{
		m_triangles = new List<CTriangle>(p1);
	}

	public bool Merge(CTriangle p1, Vector3[] p2)
	{
		bool flag = false;
		if (m_triangles.Count == 0)
		{
			flag = true;
		}
		else
		{
			foreach (CTriangle triangle in m_triangles)
			{
				if (triangle.IsAdj(p1, p2))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_triangles.Add(p1);
		}
		return flag;
	}

	public bool Merge(int[] p1, Vector3[] p2)
	{
		CTriangle p3 = new CTriangle(p1);
		return Merge(p3, p2);
	}

	public bool Merge(List<CTriangle> p1, Vector3[] p2, bool p3 = false)
	{
		bool flag = false;
		if (p3)
		{
			flag = Merge(p1.get_Item(0), p2);
			if (flag)
			{
				p1.RemoveAt(0);
			}
		}
		else
		{
			for (int i = 0; i < p1.Count; i++)
			{
				flag = Merge(p1.get_Item(i), p2);
				if (flag)
				{
					p1.RemoveAt(i);
					break;
				}
			}
		}
		if (flag)
		{
			Merge(p1, p2);
		}
		return flag;
	}

	public int[] VertexIndicesSet()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (CTriangle triangle in m_triangles)
		{
			hashSet.Add(triangle.m_indices[0]);
			hashSet.Add(triangle.m_indices[1]);
			hashSet.Add(triangle.m_indices[2]);
		}
		int[] array = new int[hashSet.Count];
		hashSet.CopyTo(array);
		return array;
	}
}
