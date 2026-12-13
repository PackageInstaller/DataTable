using System;
using UnityEngine;

namespace BlackJack.TAT.Common;

[Serializable]
public class CTriangle
{
	public int[] m_indices;

	public CTriangle(int[] _1 = null)
	{
		m_indices = ((_1 == null) ? new int[3] : _1);
	}

	public Vector3 Position(int _1, Vector3[] _1)
	{
		return _1[m_indices[_1]];
	}

	public bool IsAdj(CTriangle _1, Vector3[] _1)
	{
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (Position(i, _1) == _1.Position(j, _1))
				{
					num++;
				}
			}
		}
		return 2 <= num;
	}
}
