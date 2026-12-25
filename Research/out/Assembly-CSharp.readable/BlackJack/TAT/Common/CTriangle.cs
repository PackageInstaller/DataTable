using System;
using UnityEngine;

namespace BlackJack.TAT.Common;

[Serializable]
public class CTriangle
{
	public int[] m_indices;

	public CTriangle(int[] p1 = null)
	{
		m_indices = ((p1 == null) ? new int[3] : p1);
	}

	public Vector3 Position(int p1, Vector3[] p2)
	{
		return p2[m_indices[p1]];
	}

	public bool IsAdj(CTriangle p1, Vector3[] p2)
	{
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (Position(i, p2) == p1.Position(j, p2))
				{
					num++;
				}
			}
		}
		return 2 <= num;
	}
}
