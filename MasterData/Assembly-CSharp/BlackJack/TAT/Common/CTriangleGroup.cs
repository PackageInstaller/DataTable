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

	public CTriangleGroup(int _1 = 20)
	{
		m_triangles = new List<CTriangle>(_1);
	}

	public bool Merge(CTriangle _1, Vector3[] _1)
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
				if (triangle.IsAdj(_1, _1))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_triangles.Add(_1);
		}
		return flag;
	}

	public bool Merge(int[] _1, Vector3[] _1)
	{
		CTriangle cTriangle = new CTriangle(_1);
		return Merge(cTriangle, _1);
	}

	public bool Merge(List<CTriangle> _1, Vector3[] _1, bool _1 = false)
	{
		bool flag = false;
		if (_1)
		{
			flag = Merge(_1.get_Item(0), _1);
			if (flag)
			{
				_1.RemoveAt(0);
			}
		}
		else
		{
			for (int i = 0; i < _1.Count; i++)
			{
				flag = Merge(_1.get_Item(i), _1);
				if (flag)
				{
					_1.RemoveAt(i);
					break;
				}
			}
		}
		if (flag)
		{
			Merge(_1, _1);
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
