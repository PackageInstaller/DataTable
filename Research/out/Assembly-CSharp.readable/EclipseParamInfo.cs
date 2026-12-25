using System;
using UnityEngine;

[Serializable]
public class EclipseParamInfo
{
	[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
	public Color m_eclipseColor = Color.white;

	public GameObject m_eclipseEffect;

	public int m_eclipseType = -1;

	public Vector4 m_eclipseParam = Vector4.zero;

	public void SetActive(bool p1)
	{
		if (m_eclipseEffect != null)
		{
			m_eclipseEffect.SetActiveSafely(p1);
		}
	}
}
