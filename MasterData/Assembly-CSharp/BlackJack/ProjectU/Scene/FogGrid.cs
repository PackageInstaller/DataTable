using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public struct FogGrid
{
	public int m_x;

	public int m_y;

	public float m_value;

	public float m_delayTime;

	private FogGrid(int _1, int _1, float _1, float _1)
	{
		m_x = _1;
		m_y = _1;
		m_value = _1;
		m_delayTime = _1;
	}

	public void TickValue(float _1)
	{
		if (m_delayTime > 0f)
		{
			m_delayTime -= Mathf.Abs(_1);
		}
		else
		{
			m_value = Mathf.Clamp(m_value + _1, 0f, 1f);
		}
	}

	public void ReverseDelayTime(float _1)
	{
		m_delayTime = Mathf.Abs(_1 - m_delayTime);
	}

	public bool Equals(FogGrid _1)
	{
		if (_1.m_x == m_x)
		{
			return _1.m_y == m_y;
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

	public static FogGrid CreateHideFogGrid(int _1, int _1, float _1)
	{
		return new FogGrid(_1, _1, 1f, _1);
	}

	public static FogGrid CreateShowFogGrid(int _1, int _1, float _1)
	{
		return new FogGrid(_1, _1, 0f, _1);
	}
}
