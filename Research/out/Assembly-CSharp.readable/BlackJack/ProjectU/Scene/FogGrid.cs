using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public struct FogGrid
{
	public int m_x;

	public int m_y;

	public float m_value;

	public float m_delayTime;

	private FogGrid(int p1, int p2, float p3, float p4)
	{
		m_x = p1;
		m_y = p2;
		m_value = p3;
		m_delayTime = p4;
	}

	public void TickValue(float p1)
	{
		if (m_delayTime > 0f)
		{
			m_delayTime -= Mathf.Abs(p1);
		}
		else
		{
			m_value = Mathf.Clamp(m_value + p1, 0f, 1f);
		}
	}

	public void ReverseDelayTime(float p1)
	{
		m_delayTime = Mathf.Abs(p1 - m_delayTime);
	}

	public bool Equals(FogGrid p1)
	{
		if (p1.m_x == m_x)
		{
			return p1.m_y == m_y;
		}
		return false;
	}

	public Vector3 ToVector3()
	{
		return new Vector3(m_x, m_y, m_value);
	}

	public Grid2D ToGrid2D()
	{
		return new Grid2D(m_x, m_y);
	}

	public static FogGrid CreateHideFogGrid(int p1, int p2, float p3)
	{
		return new FogGrid(p1, p2, 1f, p3);
	}

	public static FogGrid CreateShowFogGrid(int p1, int p2, float p3)
	{
		return new FogGrid(p1, p2, 0f, p3);
	}
}
