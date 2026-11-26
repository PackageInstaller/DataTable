using System;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class BirdViewRotateCameraTacticsManager : NewCameraTacticsBase
{
	private TDKiboDuelMap m_cameraConfig;

	private float m_minHeight;

	private float m_maxHeight;

	private float m_maxHeightAngle;

	private float m_minHeightAngle;

	private float m_tanMaxAngle;

	private float m_tanMinAngle;

	private float m_currentHeight;

	private float m_currentRotateAngle;

	private Vector3 m_midField;

	private bool m_midFieldInitialized;

	private Vector2 m_inputAxis;

	private bool m_isListening;

	private bool m_isEasing;

	private float m_targetHeight;

	private float m_targetRotateAngle;

	private float m_targetZoomFactor;

	private float m_initRotateAngle;

	private float m_initialHeight;

	private float m_initialZoomFactor;

	private float m_bestHeight;

	private float m_bestRotateAngle;

	private float m_bestZoomFactor;

	private float m_zoomFactor = 1f;

	private const float k_zoomSmoothTime = 0.3f;

	private float m_zoomSmoothVelocity;

	private float m_scrollSmoothVelocity;

	private Vector2 m_dragDelta;

	public bool isOnScrollView;

	private bool m_ignoreMovementInput;

	private float m_renderRotateAngle;

	private const float k_rotateSmoothSpeed = 10f;

	private LiteTimer _manualUpdateTimer = new LiteTimer();

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		InitializeConfig();
		cineMachineCamera.Follow = null;
		cineMachineCamera.LookAt = null;
		m_renderRotateAngle = m_currentRotateAngle;
		_manualUpdateTimer.OnReset();
	}

	public override void Update()
	{
		base.Update();
		_manualUpdateTimer.Update(TimeManager.globalTimeAsDouble);
		UpdatePcUIPinch();
		ProcessInput();
	}

	private void UpdatePcUIPinch()
	{
		if (m_isListening && !isOnScrollView && AppConfigManager.IsPcPlatform && Mouse.current != null && Mouse.current.scroll != null)
		{
			float y = Mouse.current.scroll.ReadValue().y;
			if (y != 0f)
			{
				BattleConfigData data = BattleConfigManager.Data;
				ApplyZoom((0f - y) * data.birdViewHeightSpeed * 0.01f, data.birdViewMinZoomRatio);
			}
		}
	}

	public override void Dispose()
	{
		UnregisterInput();
		base.Dispose();
	}

	public override void UpdateFollowNode()
	{
		if (cineMachineCamera == null)
		{
			return;
		}
		if (!m_midFieldInitialized)
		{
			KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
			if (mapData == null)
			{
				return;
			}
			Vector3 endPos = mapData.GetEndPos(ECampType.Blue);
			Vector3 endPos2 = mapData.GetEndPos(ECampType.Red);
			m_midField = (endPos + endPos2) * 0.5f;
			if (m_midField == Vector3.zero)
			{
				return;
			}
			m_midFieldInitialized = true;
		}
		m_renderRotateAngle = Mathf.LerpAngle(m_renderRotateAngle, m_currentRotateAngle, 10f * Time.deltaTime);
		float num = m_currentHeight * m_zoomFactor;
		float t = ((m_maxHeight == m_minHeight) ? 0f : ((m_currentHeight - m_minHeight) / (m_maxHeight - m_minHeight)));
		float num2 = Mathf.LerpUnclamped(m_tanMinAngle, m_tanMaxAngle, t);
		if (num2 != 0f)
		{
			float num3 = num / num2;
			float f = m_renderRotateAngle * (MathF.PI / 180f);
			Vector3 vector = new Vector3(Mathf.Cos(f) * num3, num, Mathf.Sin(f) * num3);
			postion = m_midField + vector;
			rotation = Quaternion.LookRotation(m_midField - postion);
		}
	}

	public override void UpdateLookAtNode()
	{
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		m_midField = Vector3.zero;
		m_midFieldInitialized = false;
		m_isEasing = false;
		m_ignoreMovementInput = false;
		m_zoomFactor = m_initialZoomFactor;
		m_scrollSmoothVelocity = 0f;
		m_zoomSmoothVelocity = 0f;
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
		ScreenTouch.On_Pinch += On_PinchHandle;
		ScreenTouch.On_Drag += On_DragHandle;
		ScreenTouch.On_DragEnd += On_EndDragHandle;
		RegisterInput();
	}

	public override void OnSwitchExit()
	{
		ScreenTouch.On_Pinch -= On_PinchHandle;
		ScreenTouch.On_Drag -= On_DragHandle;
		ScreenTouch.On_DragEnd -= On_EndDragHandle;
		m_dragDelta = Vector2.zero;
		UnregisterInput();
		base.OnSwitchExit();
	}

	public void InitializeConfig()
	{
		KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
		if (mapData != null)
		{
			m_cameraConfig = mapData.tdKiboDuelMap;
			SetCameraFov(m_cameraConfig.cameraFov);
			m_maxHeight = m_cameraConfig.cameraMaxHeight;
			m_minHeight = m_cameraConfig.cameraMinHeight;
			m_maxHeightAngle = m_cameraConfig.cameraMaxHeightAngle;
			m_minHeightAngle = m_cameraConfig.cameraMinHeightAngle;
			m_tanMaxAngle = Mathf.Tan(m_maxHeightAngle * (MathF.PI / 180f));
			m_tanMinAngle = Mathf.Tan(m_minHeightAngle * (MathF.PI / 180f));
			m_initialHeight = m_cameraConfig.cameraOriginHeight;
			m_initialZoomFactor = m_cameraConfig.cameraOriginScale;
			float cameraOriginRotate = m_cameraConfig.cameraOriginRotate;
			m_bestHeight = m_cameraConfig.cameraBestHeight;
			m_bestRotateAngle = m_cameraConfig.cameraBestRotate;
			m_bestZoomFactor = m_cameraConfig.cameraBestScale;
			float initRotateAngle = 0f;
			switch (KiboDuelDefine.SelfCamp)
			{
			case ECampType.Blue:
				initRotateAngle = cameraOriginRotate;
				break;
			case ECampType.Red:
				initRotateAngle = cameraOriginRotate + 180f;
				break;
			}
			m_initRotateAngle = initRotateAngle;
			m_currentHeight = m_initialHeight;
			m_currentRotateAngle = m_initRotateAngle;
			m_zoomFactor = m_initialZoomFactor;
		}
	}

	private void RegisterInput()
	{
		if (!m_isListening)
		{
			m_isListening = true;
			m_inputAxis = Vector2.zero;
			InputManager.AddAxisListener(InputManager.EInputAxisType.EArenaRotateCamera, OnCameraInput);
		}
	}

	private void UnregisterInput()
	{
		if (m_isListening)
		{
			m_isListening = false;
			m_inputAxis = Vector2.zero;
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EArenaRotateCamera, OnCameraInput);
		}
	}

	private void OnCameraInput(Vector2 axis)
	{
		m_inputAxis = axis;
	}

	private void ApplyZoom(float delta, float minRatio)
	{
		minRatio = Mathf.Clamp(minRatio, 0.01f, 0.99f);
		float target = Mathf.Clamp(m_zoomFactor + delta, minRatio, 1f);
		m_zoomFactor = Mathf.SmoothDamp(m_zoomFactor, target, ref m_scrollSmoothVelocity, 0.3f);
	}

	private void On_PinchHandle(Gesture gesture)
	{
		if (!AppConfigManager.IsPcPlatform)
		{
			BattleConfigData data = BattleConfigManager.Data;
			ApplyZoom(gesture.deltaPinch * 0.01f, data.birdViewMinZoomRatio);
		}
	}

	private void On_DragHandle(Gesture gesture)
	{
		m_dragDelta = gesture.deltaPosition;
	}

	private void On_EndDragHandle(Gesture gesture)
	{
		m_dragDelta = Vector2.zero;
	}

	private void ProcessInput()
	{
		if (!m_isListening)
		{
			return;
		}
		float deltaTime = _manualUpdateTimer.deltaTime;
		if (m_isEasing)
		{
			bool flag = ProcessEaseHeight(deltaTime);
			bool flag2 = ProcessEaseRotate(deltaTime);
			bool flag3 = ProcessEaseZoom(deltaTime);
			if (flag & flag2 & flag3)
			{
				m_isEasing = false;
			}
			return;
		}
		BattleConfigData data = BattleConfigManager.Data;
		if (m_inputAxis.x != 0f && !m_ignoreMovementInput)
		{
			m_currentRotateAngle += m_inputAxis.x * data.birdViewRotateSpeed * deltaTime;
		}
		if (m_inputAxis.y != 0f && !m_ignoreMovementInput)
		{
			m_currentHeight = Mathf.Clamp(m_currentHeight - m_inputAxis.y * data.birdViewHeightSpeed * deltaTime, m_minHeight, m_maxHeight);
		}
		if (m_dragDelta.x != 0f)
		{
			m_currentRotateAngle += (0f - m_dragDelta.x) / (float)Screen.width * data.birdViewRotateSpeed;
			m_dragDelta = Vector2.zero;
		}
	}

	private bool ProcessEaseHeight(float dt)
	{
		float f = m_targetHeight - m_currentHeight;
		if (Mathf.Abs(f) < 0.01f)
		{
			m_currentHeight = m_targetHeight;
			return true;
		}
		m_currentHeight += Mathf.Sign(f) * Mathf.Min(BattleConfigManager.Data.birdViewEaseHeightSpeed * dt, Mathf.Abs(f));
		return false;
	}

	private bool ProcessEaseRotate(float dt)
	{
		float f = Mathf.DeltaAngle(m_currentRotateAngle, m_targetRotateAngle);
		if (Mathf.Abs(f) < 0.1f)
		{
			m_currentRotateAngle = m_targetRotateAngle;
			return true;
		}
		m_currentRotateAngle += Mathf.Sign(f) * Mathf.Min(BattleConfigManager.Data.birdViewEaseRotateSpeed * dt, Mathf.Abs(f));
		return false;
	}

	private bool ProcessEaseZoom(float dt)
	{
		if (Mathf.Abs(m_targetZoomFactor - m_zoomFactor) < 0.001f)
		{
			m_zoomFactor = m_targetZoomFactor;
			m_zoomSmoothVelocity = 0f;
			return true;
		}
		m_zoomFactor = Mathf.SmoothDamp(m_zoomFactor, m_targetZoomFactor, ref m_zoomSmoothVelocity, 0.3f);
		return false;
	}

	public void EaseToInitial()
	{
		m_isEasing = true;
		m_targetHeight = m_initialHeight;
		m_targetRotateAngle = m_initRotateAngle;
		m_targetZoomFactor = m_initialZoomFactor;
	}

	public void EaseToBest()
	{
		m_isEasing = true;
		m_targetHeight = m_bestHeight;
		m_targetRotateAngle = m_bestRotateAngle;
		m_targetZoomFactor = m_bestZoomFactor;
	}

	public void SetAngleConfig(float h1, float h2, float maxAngle, float minAngle)
	{
		m_minHeight = h1;
		m_maxHeight = h2;
		m_maxHeightAngle = maxAngle;
		m_minHeightAngle = minAngle;
		m_tanMaxAngle = Mathf.Tan(m_maxHeightAngle * (MathF.PI / 180f));
		m_tanMinAngle = Mathf.Tan(m_minHeightAngle * (MathF.PI / 180f));
		m_currentHeight = Mathf.Clamp(m_currentHeight, m_minHeight, m_maxHeight);
	}

	public void SetRotateAngle(float angle)
	{
		m_currentRotateAngle = angle;
	}

	public void AddRotateAngle(float deltaAngle)
	{
		m_currentRotateAngle += deltaAngle;
	}

	public void SetHeight(float height)
	{
		m_currentHeight = Mathf.Clamp(height, m_minHeight, m_maxHeight);
	}

	public void AddHeight(float deltaHeight)
	{
		m_currentHeight = Mathf.Clamp(m_currentHeight + deltaHeight, m_minHeight, m_maxHeight);
	}

	public void SetIgnoreMovementInput(bool ignore)
	{
		m_ignoreMovementInput = ignore;
	}
}
