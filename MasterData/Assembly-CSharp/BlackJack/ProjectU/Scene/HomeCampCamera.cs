using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class HomeCampCamera(GameObject _1) : ManualCamera(_1)
{
	public HomeCampCameraSetting m_campCameraSetting;

	private float m_mapWidth = 50f;

	private float m_mapOffsetX = 20f;

	private float m_mapHeight = 50f;

	private float m_mapOffsetY = 20f;

	private float m_audioHeightRange;

	public override void Enable()
	{
		m_position = m_root.transform.localPosition;
		if (m_cameraZoomDollyCart != null)
		{
			m_cameraZoomDollyCart.m_PathPosition = m_currentZoomValue;
		}
		UpdateCameraRotationValue(0f, _1: true);
		base.Enable();
	}

	public Vector3 GetPosition()
	{
		return m_position;
	}

	public override void InitializeDefaultValue()
	{
		m_campCameraSetting = m_root.GetOrAddComponent<HomeCampCameraSetting>();
		m_cameraZoomDollyCart = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		CinemachineSmoothPath.Waypoint[] waypoints = ((CinemachineSmoothPath)m_cameraZoomDollyCart.m_Path).m_Waypoints;
		m_minZoomValue = 1f;
		m_maxZoomValue = (float)(waypoints.Length - 1) + m_minZoomValue;
		m_defaultZoomValue = (m_currentZoomValue = (float)CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_CameraDefaultZoomValue) * (m_maxZoomValue - m_minZoomValue) / 100f + m_minZoomValue);
		m_manualMoveSpeedFactor = CameraConstDefine.m_worldCameraManualMoveSpeedFactor;
		m_autoMoveSpeed = CameraConstDefine.m_worldCameraAutoMoveSpeed;
		m_defaultRotation = CameraConstDefine.m_worldCameraDefaultRotation;
		m_audioHeightRange = ((waypoints.Length == 2) ? Math.Abs(waypoints[0].position.y - waypoints[1].position.y) : 1f);
	}

	public override void Tick(float _1)
	{
		base.Tick(_1);
		if (m_campCameraSetting.m_forceUpdate)
		{
			ReadSettingData();
		}
		if (m_campCameraSetting.m_virtualCameraLookAt != null && m_MainCamera != null)
		{
			AudioPlayUtility.Set3DListener(m_campCameraSetting.m_virtualCameraLookAt.position, m_MainCamera.transform.rotation);
		}
		if (m_cameraZoomDollyCart != null)
		{
			CinemachineSmoothPath cinemachineSmoothPath = (CinemachineSmoothPath)m_cameraZoomDollyCart.m_Path;
			if (cinemachineSmoothPath != null && MainCamera != null)
			{
				float num = (MainCamera.transform.position.y - cinemachineSmoothPath.m_Waypoints[1].position.y) / m_audioHeightRange;
				AudioPlayUtility.SetRTPC("RTPC_BattleSceneListenerHeight", num);
			}
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		InitializeDefaultValue();
		ReadSettingData();
		m_virtualCamera.m_Lens.FieldOfView = 30f;
		m_startRotation = (m_targetRotation = (m_currentRotation = m_defaultRotation));
		m_cameraFollowMode = CameraFollowMode.Default;
		UpdateLogicMapFieldRect();
		Enable();
	}

	private void ReadSettingData()
	{
		_ = m_campCameraSetting.m_cinemachineSmoothPath;
		m_mapWidth = m_campCameraSetting.BackgroundWidth;
		m_mapHeight = m_campCameraSetting.BackgroundHeight;
		m_mapOffsetX = m_campCameraSetting.BackgroundOffsetX;
		m_mapOffsetY = m_campCameraSetting.BackgroundOffsetY;
		UpdateLogicMapFieldRect();
	}

	public void StopTouchMoving()
	{
		m_touchMoveVelocity = Vector2.zero;
	}

	public float GetCameraDis(Vector3 _1)
	{
		return Vector3.Distance(MainCamera.transform.position, _1);
	}

	public float GetCameraDis2(Vector3 _1)
	{
		return Vector2.Distance(new Vector2(MainCamera.transform.position.y, MainCamera.transform.position.z), new Vector2(_1.y, _1.z));
	}

	public float GetCurrentZoomValue()
	{
		return m_currentZoomValue;
	}

	public float GetDefaultZoomValue()
	{
		return m_defaultZoomValue;
	}

	public float GetMinZoomValue()
	{
		return m_minZoomValue;
	}

	protected override void UpdateLogicMapFieldRect()
	{
		m_logicSceneMapField = new Rect(0f - m_mapOffsetX, 0f - m_mapOffsetY, m_mapWidth, m_mapHeight);
	}
}
