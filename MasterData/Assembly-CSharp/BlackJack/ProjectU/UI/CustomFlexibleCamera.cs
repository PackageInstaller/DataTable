using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Scene;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CustomFlexibleCamera
{
	private SingleCamera m_camera;

	public ManualCamera ManualCamera => m_camera as ManualCamera;

	public GameObject VirtualCameraObj { get; private set; }

	public CustomFlexibleCamera(GameObject _1, bool _1)
	{
		if (null != _1)
		{
			CinemachineVirtualCamera componentInChildren = _1.GetComponentInChildren<CinemachineVirtualCamera>();
			VirtualCameraObj = ((null != componentInChildren) ? componentInChildren.gameObject : null);
			CinemachineConfiner cinemachineConfiner = ((componentInChildren == null) ? null : componentInChildren.GetComponent<CinemachineConfiner>());
			if (cinemachineConfiner != null && cinemachineConfiner.enabled)
			{
				m_camera = new ConfinerCamera(_1);
				(m_camera as ConfinerCamera).Initialize();
			}
			else if (!_1)
			{
				m_camera = new CampCamera(_1);
				(m_camera as CampCamera).Init();
			}
			else
			{
				m_camera = new FixedCamera(_1);
				m_camera.Initialize();
			}
		}
	}

	public void Tick(float _1)
	{
		if (null != m_camera.Root && m_camera.Root.activeInHierarchy)
		{
			m_camera.Tick(_1);
		}
	}

	public void Reset()
	{
		if (m_camera != null)
		{
			m_camera.Reset();
		}
	}
}
