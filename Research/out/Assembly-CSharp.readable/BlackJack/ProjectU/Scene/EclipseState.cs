using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public struct EclipseState
{
	public bool m_enable;

	public int m_style;

	public bool m_isCircle;

	public Vector3 m_center;

	public float m_radius;

	public Grid2D m_startGrid;

	public Grid2D m_endGrid;

	private static EclipseState m_defaultEclipseParam = new EclipseState
	{
		m_enable = false,
		m_style = 0,
		m_isCircle = true,
		m_center = Vector3.zero,
		m_radius = 0f,
		m_startGrid = Grid2D.Null,
		m_endGrid = Grid2D.Null
	};

	public static EclipseState Default => m_defaultEclipseParam;
}
