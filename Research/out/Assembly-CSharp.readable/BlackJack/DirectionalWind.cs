using System;
using UnityEngine;

namespace BlackJack;

[ExecuteInEditMode]
public class DirectionalWind : MonoBehaviour
{
	[Range(0f, 1000f)]
	public float m_intensity;

	[Range(0.0001f, 10f)]
	public float m_interval = 1f;

	[Range(0.0001f, 50f)]
	public float m_speed = 1f;

	[Range(0.0001f, 0.5f)]
	public float m_keepTime = 0.1f;

	public bool m_useStartDistance;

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
				m_internal = component.m_windManager.CreateWind(CWindManager.CWind.EType.Directional);
			}
		}
		if (m_internal != null)
		{
			((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_direction = gameObject.transform.forward;
			((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_intensity = m_intensity / 180f * (float)Math.PI;
			((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_speed = m_speed;
			((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_interval = m_interval;
			((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_keep = m_keepTime * m_interval;
			if (m_useStartDistance)
			{
				((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_startDistance = 0f - Vector3.Dot(gameObject.transform.position, gameObject.transform.forward);
			}
			else
			{
				((CWindShaderConstants.CDirectionalWind)m_internal.m_shaderConstant).m_startDistance = 100000f;
			}
		}
	}
}
