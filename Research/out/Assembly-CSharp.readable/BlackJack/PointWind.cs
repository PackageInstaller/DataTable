using System;
using UnityEngine;

namespace BlackJack;

[ExecuteInEditMode]
public class PointWind : MonoBehaviour
{
	[Range(0f, 1000f)]
	public float m_intensity;

	[Range(0.0001f, 10f)]
	public float m_interval = 1f;

	[Range(0.0001f, 50f)]
	public float m_speed = 1f;

	[Range(0.0001f, 0.5f)]
	public float m_keepTime = 0.1f;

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
				m_internal = component.m_windManager.CreateWind(CWindManager.CWind.EType.Point);
			}
		}
		if (m_internal != null)
		{
			((CWindShaderConstants.CPointWind)m_internal.m_shaderConstant).m_position = gameObject.transform.position;
			((CWindShaderConstants.CPointWind)m_internal.m_shaderConstant).m_intensity = m_intensity / 180f * (float)Math.PI;
			((CWindShaderConstants.CPointWind)m_internal.m_shaderConstant).m_speed = m_speed;
			((CWindShaderConstants.CPointWind)m_internal.m_shaderConstant).m_interval = m_interval;
			((CWindShaderConstants.CPointWind)m_internal.m_shaderConstant).m_keep = m_keepTime * m_interval;
			((CWindShaderConstants.CPointWind)m_internal.m_shaderConstant).m_distance = m_radius;
		}
	}
}
