using System;
using UnityEngine;

namespace BlackJack;

[ExecuteInEditMode]
public class PointPressure : MonoBehaviour
{
	[Range(0f, 90f)]
	public float m_intensity;

	[Range(0f, 1000f)]
	public float m_radius;

	public GameObject m_windManager;

	private CWindManager.CWind m_internal;

	private void Update()
	{
		if (null == m_windManager)
		{
			return;
		}
		if (m_internal == null)
		{
			WindManagerObject component = m_windManager.GetComponent<WindManagerObject>();
			if ((bool)component && component.m_windManager != null)
			{
				m_internal = component.m_windManager.CreateWind(CWindManager.CWind.EType.PressurePoint);
			}
		}
		if (m_internal != null)
		{
			((CWindShaderConstants.CPointPressure)m_internal.m_shaderConstant).m_position = gameObject.transform.position;
			((CWindShaderConstants.CPointPressure)m_internal.m_shaderConstant).m_intensity = m_intensity / 180f * (float)Math.PI;
			((CWindShaderConstants.CPointPressure)m_internal.m_shaderConstant).m_radius = m_radius * m_radius;
		}
	}
}
