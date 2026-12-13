using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneMapCamera(GameObject _1) : ManualCamera(_1)
{
	protected float m_maxMoveSpeedFactor = 0.33f;

	protected float m_minMoveSpeedFactor = 0.22f;

	protected CinemachineVirtualCameraContainer m_cinemachineVirtualCameraContainer;

	public override void Enable()
	{
		m_position = m_root.transform.localPosition;
		base.Enable();
	}

	public override void InitializeDefaultValue()
	{
		m_cameraFieldOfView = CinamachineCameraSettingData.Instance.SettingData?.m_cameraBasicSetting.m_baseCameraFieldOfView ?? 30f;
		m_minZoomValue = 1f;
		m_maxZoomValue = 2f;
		m_defaultZoomValue = (m_currentZoomValue = (float)CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_CameraDefaultZoomValue) * (m_maxZoomValue - m_minZoomValue) / 100f + m_minZoomValue);
		m_manualMoveSpeedFactor = CameraConstDefine.m_sceneCameraManualMoveSpeedFactor;
		m_autoMoveSpeed = CameraConstDefine.m_sceneCameraAutoMoveSpeed;
		m_startRotation = (m_targetRotation = (m_currentRotation = (m_defaultRotation = CameraConstDefine.m_sceneCameraDefaultRotation)));
	}

	public override void Initialize()
	{
		base.Initialize();
		m_cameraFollowMode = CameraFollowMode.Default;
		InitializeDefaultValue();
		m_cinemachineVirtualCameraContainer = m_root.GetComponent<CinemachineVirtualCameraContainer>();
		m_cinemachineVirtualCameraContainer.m_virtualCameras.ForEach((CinemachineVirtualCamera cinemachineVirtualCamera) =>
		{
			cinemachineVirtualCamera.SetActiveSafely(_1: false);
			cinemachineVirtualCamera.m_Lens.FieldOfView = m_cameraFieldOfView;
		});
		m_cinemachineVirtualCameraContainer.m_virtualCameraDollyPaths.ForEach((CinemachineTrackedDolly cinemachineTrackedDolly) =>
		{
			cinemachineTrackedDolly.m_PositionUnits = CinemachinePathBase.PositionUnits.Normalized;
		});
		UpdateLogicMapFieldRect();
		Disable();
	}

	protected override void UpdateLogicMapFieldRect()
	{
		if (ConfigDataBattleMapLoader.Instance != null && Singleton<BattleSceneManager>.HasInstance)
		{
			ConfigDataBattleMapInfo battleMapInfo = Singleton<BattleSceneManager>.Instance.BattleMapInfo;
			ConfigDataBattleMapValidRange configDataBattleMapValidRange = ConfigDataLoader.Instance.GetConfigDataBattleMapValidRange(battleMapInfo.ID);
			if (configDataBattleMapValidRange != null)
			{
				m_logicSceneMapField = new Rect((float)configDataBattleMapValidRange.BeginPosX - 0.5f, (float)configDataBattleMapValidRange.BeginPosY - 0.5f, (float)configDataBattleMapValidRange.EndPosX + 0.5f - (float)configDataBattleMapValidRange.BeginPosX, (float)configDataBattleMapValidRange.EndPosY + 0.5f - (float)configDataBattleMapValidRange.BeginPosY);
			}
			else
			{
				m_logicSceneMapField = new Rect(-0.5f, -0.5f, (float)battleMapInfo.Width + 0.5f, (float)battleMapInfo.Height + 0.5f);
			}
		}
	}

	public override void SetVirtualCameraFar(float _1)
	{
		m_cinemachineVirtualCameraContainer.m_virtualCameras.ForEach((CinemachineVirtualCamera cinemachineVirtualCamera) =>
		{
			cinemachineVirtualCamera.m_Lens.FarClipPlane = _1;
		});
	}

	public override void Tick(float _1)
	{
		base.Tick(_1);
		if (MainCamera != null)
		{
			AudioPlayUtility.Set3DListener(m_position, MainCamera.transform.rotation);
			AudioPlayUtility.SetRTPC("RTPC_BattleSceneListenerHeight", MainCamera.transform.localPosition.y);
		}
	}

	public void ResetCameraZoomValue()
	{
		m_currentZoomValue = m_defaultZoomValue;
	}

	public void SetCameraZoomValue(float _1)
	{
		m_currentZoomValue = _1;
	}

	public bool SwitchSceneMapCamera(int _1, bool _1 = false)
	{
		bool result = false;
		if (m_cinemachineVirtualCameraContainer == null)
		{
			m_cinemachineVirtualCameraContainer = m_root.GetComponent<CinemachineVirtualCameraContainer>();
		}
		if (m_cinemachineVirtualCameraContainer == null)
		{
			return false;
		}
		if (m_cinemachineVirtualCameraContainer.CurrentIndex != _1)
		{
			if (_1)
			{
				CinemachineBrain component = MainCamera.GetComponent<CinemachineBrain>();
				if (component != null)
				{
					component.UseDefaultBlendOnce = true;
				}
			}
			m_virtualCamera.SetActiveSafely(_1: false);
			m_virtualCamera = m_cinemachineVirtualCameraContainer[_1];
			m_virtualCamera.SetActiveSafely(_1: true);
			result = true;
		}
		m_cameraZoomDollyCart = m_cinemachineVirtualCameraContainer.m_virtualCameraDollyPaths.get_Item(_1);
		m_cameraZoomDollyCart.m_PathPosition = CurrentZoomValue;
		UpdateCameraMoveDir();
		return result;
	}

	public bool IsTopCameraView()
	{
		return m_cinemachineVirtualCameraContainer.CurrentIndex == 2;
	}
}
