using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CinemachineVirtualCameraContainer : MonoBehaviour
{
	public List<CinemachineVirtualCamera> m_virtualCameras = new List<CinemachineVirtualCamera>();

	[HideInInspector]
	public List<CinemachineTrackedDolly> m_virtualCameraDollyPaths = new List<CinemachineTrackedDolly>();

	public CinemachineVirtualCamera this[int _1]
	{
		get
		{
			CurrentIndex = _1;
			if (CurrentIndex >= m_virtualCameras.Count)
			{
				return m_virtualCameras.get_Item(0);
			}
			return m_virtualCameras.get_Item(CurrentIndex);
		}
	}

	public int CurrentIndex { get; private set; }

	public void Awake()
	{
		if (m_virtualCameras.Count == 0)
		{
			CinemachineVirtualCamera[] componentsInChildren = GetComponentsInChildren<CinemachineVirtualCamera>();
			foreach (CinemachineVirtualCamera item in componentsInChildren)
			{
				m_virtualCameras.Add(item);
			}
		}
		if (m_virtualCameras.Count == 0)
		{
			throw new NotAssignmentValueException("CinemachineVirtualCamera 不存在！");
		}
		m_virtualCameraDollyPaths.Clear();
		foreach (CinemachineVirtualCamera virtualCamera in m_virtualCameras)
		{
			m_virtualCameraDollyPaths.Add(virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>());
		}
	}
}
