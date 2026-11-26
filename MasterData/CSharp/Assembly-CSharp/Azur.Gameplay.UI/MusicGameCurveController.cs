using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class MusicGameCurveController : MonoBehaviour
{
	[SerializeField]
	private List<MusicGameCurvePointConfig> m_ControlPoints;

	[SerializeField]
	private Vector2 m_OffsetX;

	private bool m_Inited;

	private float m_LeftX;

	private float m_RightX;

	private float m_OneOverLength;

	public void InitPoints()
	{
		m_Inited = false;
		if (m_ControlPoints.Count >= 4)
		{
			m_Inited = true;
			m_LeftX = float.MaxValue;
			m_RightX = float.MinValue;
			for (int i = 0; i < m_ControlPoints.Count; i++)
			{
				m_ControlPoints.get_Item(i).InitPos();
				m_LeftX = Mathf.Min(m_LeftX, m_ControlPoints.get_Item(i).pos.x);
				m_RightX = Mathf.Max(m_RightX, m_ControlPoints.get_Item(i).pos.x);
			}
			m_OneOverLength = 1f / (m_RightX - m_LeftX);
		}
	}

	public void UpdatePoints(float dt)
	{
		for (int i = 0; i < m_ControlPoints.Count; i++)
		{
			m_ControlPoints.get_Item(i).Update(dt);
		}
	}

	public bool SampleByLocalPositionX(float x, out Vector2 pos)
	{
		pos = Vector2.zero;
		if (!m_Inited)
		{
			return false;
		}
		float num = (x - m_LeftX) * m_OneOverLength;
		float num2 = 1f - num;
		float num3 = num2 * num2;
		float num4 = num3 * num2;
		float num5 = num * num;
		float num6 = num5 * num;
		Vector2 pos2 = m_ControlPoints.get_Item(0).pos;
		Vector2 pos3 = m_ControlPoints.get_Item(1).pos;
		Vector2 pos4 = m_ControlPoints.get_Item(2).pos;
		Vector2 pos5 = m_ControlPoints.get_Item(3).pos;
		pos = num4 * pos2 + 3f * num3 * num * pos3 + 3f * num2 * num5 * pos4 + num6 * pos5;
		return true;
	}

	public bool SamplePositionsByOffsetX(ref Vector3[] positions)
	{
		int num = positions.Length;
		float num2 = m_LeftX + m_OffsetX.x;
		float num3 = m_RightX + m_OffsetX.y;
		float num4 = 1f / (float)(num - 1);
		for (int i = 0; i < num; i++)
		{
			float x = num2 + (num3 - num2) * (float)i * num4;
			if (SampleByLocalPositionX(x, out var pos))
			{
				positions[i] = pos;
			}
		}
		return true;
	}
}
