using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ProjectU.Scene;
using BlackJack.Utils;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCSceneCameraManager
{
	public enum CameraMode
	{
		scene,
		focus
	}

	public enum CameraStatus
	{
		none,
		facingTarget,
		cameraBlending,
		fixForFunc
	}

	public Action<List<Transform>> EventOnFocusCameraTouchEnd;

	private ManualCamera m_currCamera;

	private OrbitCamera m_orbitCamera;

	private FixedCamera m_focusCamera;

	private CinemachineTargetGroup m_focusCameraLookatGroup;

	private TinyCorutineHelper m_corutine = new TinyCorutineHelper();

	private CameraStatus m_cameraStatus;

	private CinemachineBrain m_cameraBrain;

	private Action<bool> m_onOrbitFocusEnd;

	private List<Transform> m_touchedItems = new List<Transform>();

	private bool IsSwitchingCamera => m_cameraStatus != CameraStatus.none;

	public void Init(GameObject p1)
	{
		if (null == p1)
		{
			return;
		}
		Transform transform = ((null != p1) ? p1.transform.Find("SceneCameraRoot") : null);
		Transform transform2 = ((null != p1) ? p1.transform.Find("LevelCameraRoot") : null);
		if (null != transform)
		{
			m_orbitCamera = new OrbitCamera(transform.gameObject);
			m_orbitCamera.Initialize();
		}
		if (null != transform2)
		{
			m_focusCamera = new FixedCamera(transform2.gameObject);
			m_focusCamera.Initialize();
			m_focusCamera.EventOnTouchEnded += EventOnTouchEnded;
			m_focusCamera.EventOnTouchTap += EventOnTouchEnded;
			Transform lookAt = transform2.GetComponentInChildren<CinemachineVirtualCamera>().LookAt;
			if (null != lookAt)
			{
				m_focusCameraLookatGroup = lookAt.GetComponent<CinemachineTargetGroup>();
			}
		}
		m_orbitCamera.Enable();
		m_focusCamera.Disable();
		m_currCamera = m_orbitCamera;
	}

	public void OrbitSetting(OrbitCameraMoveMode p1, float p2)
	{
		m_orbitCamera.OrbitSetting(p1, p2);
	}

	public void CameraStatusSetting(CameraStatus p1, CameraStatus? p2, Action<CameraStatus, bool> p3)
	{
		CameraStatus cameraStatus = m_cameraStatus;
		bool flag = !p2.HasValue || p2.Value == m_cameraStatus;
		if (flag)
		{
			m_cameraStatus = p1;
		}
		p3?.Invoke(cameraStatus, flag);
	}

	public void Tick(float p1)
	{
		if (m_currCamera != null && m_cameraStatus != CameraStatus.fixForFunc)
		{
			m_currCamera.Tick(p1);
		}
		m_corutine.Tick();
	}

	public void OrbitFaceTarget(GameObject p1, Action<bool> p2 = null)
	{
		if (m_currCamera != m_orbitCamera || IsSwitchingCamera)
		{
			p2?.Invoke(obj: false);
			return;
		}
		m_cameraStatus = CameraStatus.facingTarget;
		if (null != m_focusCameraLookatGroup)
		{
			m_focusCameraLookatGroup.m_Targets[m_focusCameraLookatGroup.m_Targets.Length - 1].target = p1.transform;
		}
		m_orbitCamera.OrbitCameraFaceTarget(p1, () =>
		{
			m_cameraStatus = CameraStatus.none;
			SwitchCamera(CameraMode.focus, p2);
		});
	}

	public void OrbitToTarget(GameObject p1, Action<bool> p2 = null)
	{
		if (m_currCamera != m_orbitCamera || IsSwitchingCamera)
		{
			p2?.Invoke(obj: false);
			return;
		}
		m_onOrbitFocusEnd = p2;
		m_cameraStatus = CameraStatus.facingTarget;
		m_orbitCamera.OrbitCameraFaceTarget(p1, () =>
		{
			OnOrbitFocusEnd(p1: true, p2: true);
		});
	}

	public void SwitchCamera(CameraMode p1, Action<bool> p2)
	{
		m_onOrbitFocusEnd = p2;
		if (IsSwitchingCamera)
		{
			OnOrbitFocusEnd(p1: false, p2: false);
			return;
		}
		ManualCamera manualCamera = m_orbitCamera;
		if (p1 == CameraMode.focus)
		{
			manualCamera = m_focusCamera;
		}
		if (m_currCamera == manualCamera)
		{
			OnOrbitFocusEnd(p1: true, p2: true);
			return;
		}
		m_cameraStatus = CameraStatus.cameraBlending;
		manualCamera.Enable();
		if (m_currCamera != null)
		{
			m_currCamera.Disable();
		}
		m_currCamera = manualCamera;
		m_corutine.StartCorutine(CameraBrainBlendingCorutine());
	}

	private IEnumerator CameraBrainBlendingCorutine()
	{
		while (m_cameraStatus == CameraStatus.cameraBlending)
		{
			if (null == m_cameraBrain && m_currCamera != null && null != m_currCamera.MainCamera)
			{
				m_cameraBrain = m_currCamera.MainCamera.GetComponent<CinemachineBrain>();
			}
			if (null == m_cameraBrain || !m_cameraBrain.IsBlending)
			{
				m_cameraStatus = CameraStatus.none;
			}
			yield return null;
		}
		OnOrbitFocusEnd(p1: true, p2: true);
	}

	private void EventOnTouchEnded(Vector2 p1)
	{
		if (IsSwitchingCamera || m_currCamera != m_focusCamera)
		{
			return;
		}
		m_touchedItems.Clear();
		foreach (RaycastResult item in m_focusCamera.RaycastResultsReadOnly)
		{
			if (item.gameObject != null)
			{
				m_touchedItems.Add(item.gameObject.transform);
			}
		}
		if (EventOnFocusCameraTouchEnd != null)
		{
			EventOnFocusCameraTouchEnd(m_touchedItems);
		}
	}

	private void OnOrbitFocusEnd(bool p1, bool p2)
	{
		if (p2)
		{
			m_cameraStatus = CameraStatus.none;
		}
		Action<bool> onOrbitFocusEnd = m_onOrbitFocusEnd;
		m_onOrbitFocusEnd = null;
		onOrbitFocusEnd?.Invoke(p1);
		if (p1)
		{
			m_currCamera.UpdateCameraNoise();
		}
	}
}
