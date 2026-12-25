using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.MLActivity;

public class MLSceneCamera(GameObject p1) : ManualCamera(p1)
{
	private float m_mapMaxX = 100f;

	private float m_mapMinX = -50f;

	private float m_mapZLine;

	public Vector3 m_defaultPosition;

	public MLCameraSetting m_CameraSetting;

	public MultiplexLinearActivityMapTask m_task;

	public float m_fMarginSpace = 1f;

	public static MLSceneCamera Instance { get; private set; }

	public override void Enable()
	{
		m_position = m_root.transform.localPosition;
		m_mapZLine = m_root.transform.localPosition.z;
		if (m_cameraZoomDollyCart != null)
		{
			m_cameraZoomDollyCart.m_PathPosition = m_currentZoomValue;
		}
		UpdateCameraRotationValue(0f, p2: true);
		UpdateLogicMapFieldRect();
		base.Enable();
	}

	public override void InitializeDefaultValue()
	{
		m_cameraZoomDollyCart = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		m_minZoomValue = 1f;
		m_maxZoomValue = (float)(((CinemachineSmoothPath)m_cameraZoomDollyCart.m_Path).m_Waypoints.Length - 1) + m_minZoomValue;
		m_defaultZoomValue = (m_currentZoomValue = (float)CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_CameraDefaultZoomValue) * (m_maxZoomValue - m_minZoomValue) / 100f + m_minZoomValue);
		m_manualMoveSpeedFactor = CameraConstDefine.m_worldCameraManualMoveSpeedFactor;
		m_autoMoveSpeed = CameraConstDefine.m_worldCameraAutoMoveSpeed;
		m_defaultRotation = CameraConstDefine.m_worldCameraDefaultRotation;
	}

	public override void Initialize()
	{
		base.Initialize();
		InitializeDefaultValue();
		m_virtualCamera.m_Lens.FieldOfView = 30f;
		m_startRotation = (m_targetRotation = (m_currentRotation = m_defaultRotation));
		m_cameraFollowMode = CameraFollowMode.Default;
		UpdateLogicMapFieldRect();
		Disable();
		RegisterEvent();
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		UnRegisterEvent();
	}

	protected override void UpdateLogicMapFieldRect()
	{
		m_logicSceneMapField = new Rect(m_mapMinX, m_mapZLine, m_mapMaxX - m_mapMinX, 0f);
	}

	public void Init(MultiplexLinearActivityMapTask p1)
	{
		Instance = this;
		m_task = p1;
		Initialize();
		m_cameraZoomDollyCart = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		m_CameraSetting = m_root.GetOrAddComponent<MLCameraSetting>();
		ReadSettingData();
		m_cameraZoomDollyCart.m_PathPosition = (m_currentZoomValue = m_defaultZoomValue);
		float num = 2f;
		float num2 = 1.3333334f;
		float num3 = (Mathf.Clamp((float)Screen.width * 1f / (float)Screen.height, num2, num) - num2) / (num - num2);
		m_fMarginSpace = m_CameraSetting.MaxMarginSpace - (m_CameraSetting.MaxMarginSpace - m_CameraSetting.MinMarginSpace) * num3;
		Enable();
	}

	public void SetPosition(Vector3 p1)
	{
		FixLookAtPostion(ref p1);
		if (!((double)Vector3.Distance(p1, m_position) < 0.001))
		{
			m_smoothMoveTargetPosition = p1;
			m_smoothMoveStartPosition = m_position;
			m_currentSmoothMoveTime = 0f;
			m_smoothMoveTotalTime = 0f;
			m_position = m_smoothMoveTargetPosition;
			ApplyCameraPosition();
		}
	}

	public void SetMaxRightMargin(float p1)
	{
		m_mapMaxX = Mathf.Max(p1 + m_fMarginSpace, m_mapMinX);
		UpdateLogicMapFieldRect();
	}

	public override void Tick(float p1)
	{
		if (!(MainCamera == null))
		{
			base.Tick(p1);
			Transform transform = MainCamera.transform;
			AudioPlayUtility.Set3DListener(transform.position, transform.rotation);
		}
	}

	public void RegisterEvent()
	{
		UnRegisterEvent();
		EventOnTouchTap += OnEventOnTouchTap;
	}

	public void UnRegisterEvent()
	{
		EventOnTouchTap -= OnEventOnTouchTap;
	}

	private void ReadSettingData()
	{
		m_defaultZoomValue = m_minZoomValue + (m_maxZoomValue - m_minZoomValue) * m_CameraSetting.m_defaultZoomPercent;
		m_smoothMoveTotalTime = m_CameraSetting.m_resetPositionTotalTime;
		m_mapMaxX = m_CameraSetting.m_maxX;
		m_mapMinX = m_CameraSetting.m_minX;
		m_manualMoveSpeedFactor = m_CameraSetting.m_moveSpeedFactor;
	}

	private void OnEventOnTouchTap(Vector2 p1)
	{
		Vector3 position = MainCamera.ScreenToViewportPoint(new Vector3(p1.x, p1.y, 0f));
		position.z = MainCamera.nearClipPlane;
		Vector3 normalized = (MainCamera.ViewportToWorldPoint(position) - MainCamera.transform.position).normalized;
		Ray ray = new Ray(MainCamera.transform.position, normalized);
		int num = LayerMask.NameToLayer("Character");
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << num))
		{
			m_task.OnClick(hitInfo.transform);
		}
	}
}
