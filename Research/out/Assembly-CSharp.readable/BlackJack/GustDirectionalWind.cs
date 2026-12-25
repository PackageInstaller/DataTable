using System;
using UnityEngine;

namespace BlackJack;

[ExecuteInEditMode]
public class GustDirectionalWind : MonoBehaviour
{
	[Range(0f, 1000f)]
	public float m_intensity;

	[Range(0.0001f, 50f)]
	public float m_speed = 1f;

	[Range(0f, 1000f)]
	public float m_distance;

	[Range(0.0001f, 10f)]
	public float m_persistentTime = 1f;

	public bool m_play;

	public GameObject m_windManager;

	private CWindManager.CWind m_internal;

	private void Update()
	{
		if (null == m_windManager)
		{
			return;
		}
		if (m_play && m_internal == null)
		{
			WindManagerObject component = m_windManager.GetComponent<WindManagerObject>();
			if ((bool)component && component.m_windManager != null)
			{
				m_internal = component.m_windManager.CreateWind(CWindManager.CWind.EType.GustDirectional, m_persistentTime);
				((CWindShaderConstants.CGustDirectionalWind)m_internal.m_shaderConstant).m_direction = gameObject.transform.forward;
				((CWindShaderConstants.CGustDirectionalWind)m_internal.m_shaderConstant).m_intensity = m_intensity / 180f * (float)Math.PI;
				((CWindShaderConstants.CGustDirectionalWind)m_internal.m_shaderConstant).m_speed = m_speed;
				((CWindShaderConstants.CGustDirectionalWind)m_internal.m_shaderConstant).m_distance = m_distance;
				((CWindShaderConstants.CGustDirectionalWind)m_internal.m_shaderConstant).m_startDistance = 0f - Vector3.Dot(gameObject.transform.position, gameObject.transform.forward);
			}
		}
		if (m_internal != null && m_internal.m_shaderConstant == null)
		{
			m_internal = null;
			m_play = false;
		}
	}
}
