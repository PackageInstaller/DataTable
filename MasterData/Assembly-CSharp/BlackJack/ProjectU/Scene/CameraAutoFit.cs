using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CameraAutoFit : MonoBehaviour
{
	[SerializeField]
	private Camera m_camera;

	[SerializeField]
	private int m_fitScreenWidth = 1920;

	[SerializeField]
	private int m_fitScreenHeight = 1080;

	private float m_initFov = 30f;

	private int m_preScreenWidth;

	private int m_preScreenHeight;

	private void Awake()
	{
		if (m_camera == null)
		{
			m_camera = GetComponent<Camera>();
		}
		m_initFov = m_camera.fieldOfView;
		RefreshPos();
	}

	private void LateUpdate()
	{
		if (!(m_camera == null) && (m_preScreenWidth != Screen.width || m_preScreenHeight != Screen.height))
		{
			RefreshPos();
		}
	}

	private void RefreshPos()
	{
		if (!(m_camera == null))
		{
			m_preScreenWidth = Screen.width;
			m_preScreenHeight = Screen.height;
			if ((float)Screen.width / (float)Screen.height > (float)m_fitScreenWidth / (float)m_fitScreenHeight)
			{
				m_camera.fieldOfView = m_initFov;
				return;
			}
			float num = (float)m_fitScreenWidth * (float)Screen.height / (float)Screen.width;
			float f = (float)Math.PI / 180f * m_initFov / 2f;
			float fieldOfView = Mathf.Atan(num * Mathf.Tan(f) / (float)m_fitScreenHeight) * 57.29578f * 2f;
			m_camera.fieldOfView = fieldOfView;
		}
	}
}
