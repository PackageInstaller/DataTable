using System;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BirdViewRotateNewCameraTacticsManager : NewCameraTacticsBase
{
	private TDKiboDuelMap m_cameraConfig;

	private float m_minHeight;

	private float m_maxHeight;

	private float m_lowRadius;

	private float m_highRadius;

	private float m_lowLookAtOffset;

	private float m_highLookAtOffset;

	private float m_currentHeight;

	private float m_selfDirection;

	private Vector3 m_midField;

	private bool m_midFieldInitialized;

	private Vector2 m_inputAxis;

	private float m_scrollInputValue;

	private bool m_isListening;

	private bool m_isEasing;

	private float m_targetHeight;

	private float m_targetZoomFactor;

	private float m_initialHeight;

	private float m_initialZoomFactor;

	private float m_bestHeight;

	private float m_bestZoomFactor;

	private float m_rotateAngle;

	private float m_targetRotateAngle;

	private float m_initialRotateAngle;

	private float m_bestRotateAngle;

	private float m_zoomFactor = 1f;

	private const float k_zoomSmoothTime = 0.2f;

	private const float k_scrollMinStep = 0.015f;

	private float m_zoomSmoothVelocity;

	private Vector2 m_dragDelta;

	private bool m_ignoreMovementInput;

	private float m_currentRotateAngle;

	private const float k_rotateSmoothSpeed = 10f;

	private LiteTimer _manualUpdateTimer = new LiteTimer();

	private float m_scrollAccum;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		InitializeConfig();
		cineMachineCamera.Follow = null;
		cineMachineCamera.LookAt = null;
		m_currentRotateAngle = m_rotateAngle;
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
		if (m_isListening && AppConfigManager.IsPcPlatform && m_scrollAccum != 0f)
		{
			float scrollAccum = m_scrollAccum;
			m_scrollAccum = 0f;
			BattleConfigData data = BattleConfigManager.Data;
			float num = (0f - scrollAccum) * data.birdViewHeightSpeed * 2.5E-05f;
			if (Mathf.Abs(num) < 0.015f)
			{
				num = Mathf.Sign(num) * 0.015f;
			}
			ApplyZoom(num, data.birdViewMinZoomRatio);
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
			Vector3 vector = ((KiboDuelDefine.SelfCamp == ECampType.Red) ? endPos2 : endPos);
			m_selfDirection = Mathf.Atan2(vector.z - m_midField.z, vector.x - m_midField.x) * 57.29578f;
			m_midFieldInitialized = true;
		}
		m_currentRotateAngle = Mathf.LerpAngle(m_currentRotateAngle, m_rotateAngle, 10f * Time.deltaTime);
		float t = m_currentRotateAngle / 90f;
		m_currentHeight = Mathf.LerpUnclamped(m_minHeight, m_maxHeight, t);
		float y = m_currentHeight * m_zoomFactor;
		float num = Mathf.LerpUnclamped(m_lowRadius, m_highRadius, t) * m_zoomFactor;
		float f = (m_selfDirection + m_currentRotateAngle) * (MathF.PI / 180f);
		Vector3 vector2 = new Vector3(Mathf.Cos(f) * num, y, Mathf.Sin(f) * num);
		postion = m_midField + vector2;
		float num2 = Mathf.LerpUnclamped(m_lowLookAtOffset, m_highLookAtOffset, t);
		Vector3 vector3 = m_midField - postion;
		vector3.y = 0f;
		Vector3 vector4 = m_midField + vector3.normalized * num2;
		vector4.y = m_midField.y;
		rotation = Quaternion.LookRotation(vector4 - postion);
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
		m_targetZoomFactor = m_zoomFactor;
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
			m_maxHeight = m_cameraConfig.cameraMaxHeight;
			m_minHeight = m_cameraConfig.cameraMinHeight;
			m_lowRadius = m_cameraConfig.cameraOrbitalLowRadius;
			m_highRadius = m_cameraConfig.cameraOrbitalHighRadius;
			if (m_lowRadius <= 0f)
			{
				m_lowRadius = m_minHeight;
			}
			if (m_highRadius <= 0f)
			{
				m_highRadius = m_minHeight;
			}
			m_lowLookAtOffset = m_cameraConfig.cameraLowLookAtOffset;
			m_highLookAtOffset = m_cameraConfig.cameraHighLookAtOffset;
			m_initialHeight = m_cameraConfig.cameraOriginHeight;
			m_initialZoomFactor = m_cameraConfig.cameraOriginScale;
			m_initialRotateAngle = HeightToRotateAngle(m_initialHeight);
			m_bestHeight = m_cameraConfig.cameraBestHeight;
			m_bestZoomFactor = m_cameraConfig.cameraBestScale;
			m_bestRotateAngle = HeightToRotateAngle(m_bestHeight);
			m_rotateAngle = m_initialRotateAngle;
			m_currentHeight = m_initialHeight;
			m_zoomFactor = m_initialZoomFactor;
			m_targetZoomFactor = m_zoomFactor;
		}
	}

	private void RegisterInput()
	{
		if (!m_isListening)
		{
			m_isListening = true;
			m_inputAxis = Vector2.zero;
			m_scrollInputValue = 0f;
			m_scrollAccum = 0f;
			InputManager.AddAxisListener(InputManager.EInputAxisType.EArenaRotateCamera, OnCameraInput);
			if (AppConfigManager.IsPcPlatform)
			{
				InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, OnScrollInput);
			}
		}
	}

	private void UnregisterInput()
	{
		if (m_isListening)
		{
			m_isListening = false;
			m_inputAxis = Vector2.zero;
			m_scrollInputValue = 0f;
			m_scrollAccum = 0f;
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EArenaRotateCamera, OnCameraInput);
			if (AppConfigManager.IsPcPlatform)
			{
				InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, OnScrollInput);
			}
		}
	}

	private void OnScrollInput(float value)
	{
		if (InputManager.IsEnableGamePad)
		{
			m_scrollInputValue = value * 120f;
			return;
		}
		m_scrollInputValue = 0f;
		m_scrollAccum += value;
	}

	private void OnCameraInput(Vector2 axis)
	{
		m_inputAxis = axis;
	}

	private void ApplyZoom(float delta, float minRatio)
	{
		minRatio = Mathf.Clamp(minRatio, 0.01f, 0.99f);
		m_targetZoomFactor = Mathf.Clamp(m_targetZoomFactor + delta, minRatio, 1f);
	}

	private void On_PinchHandle(Gesture gesture)
	{
		if (!AppConfigManager.IsPcPlatform)
		{
			BattleConfigData data = BattleConfigManager.Data;
			ApplyZoom((0f - gesture.deltaPinch) * 0.003f, data.birdViewMinZoomRatio);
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
			bool flag = ProcessEaseRotateAngle(deltaTime);
			bool flag2 = ProcessEaseZoom(deltaTime);
			if (flag & flag2)
			{
				m_isEasing = false;
			}
			return;
		}
		BattleConfigData data = BattleConfigManager.Data;
		if (m_inputAxis.x != 0f && !m_ignoreMovementInput)
		{
			m_rotateAngle = Mathf.Clamp(m_rotateAngle + m_inputAxis.x * data.birdViewRotateSpeed * deltaTime, 0f, 90f);
		}
		if (InputManager.IsEnableGamePad && m_scrollInputValue != 0f && !m_ignoreMovementInput)
		{
			m_scrollAccum += m_scrollInputValue * data.birdViewScrollSpeed * deltaTime;
		}
		if (m_dragDelta.x != 0f && !m_ignoreMovementInput)
		{
			m_rotateAngle = Mathf.Clamp(m_rotateAngle + (0f - m_dragDelta.x) / (float)Screen.width * data.birdViewRotateSpeed, 0f, 90f);
			m_dragDelta = Vector2.zero;
		}
		ProcessEaseZoom(deltaTime);
	}

	private bool ProcessEaseRotateAngle(float dt)
	{
		float f = m_targetRotateAngle - m_rotateAngle;
		if (Mathf.Abs(f) < 0.1f)
		{
			m_rotateAngle = m_targetRotateAngle;
			return true;
		}
		m_rotateAngle += Mathf.Sign(f) * Mathf.Min(BattleConfigManager.Data.birdViewEaseRotateSpeed * dt, Mathf.Abs(f));
		m_rotateAngle = Mathf.Clamp(m_rotateAngle, 0f, 90f);
		return false;
	}

	private bool ProcessEaseZoom(float dt)
	{
		if (Mathf.Abs(m_targetZoomFactor - m_zoomFactor) < 0.001f)
		{
			m_zoomFactor = m_targetZoomFactor;
			return true;
		}
		m_zoomFactor = Mathf.SmoothDamp(m_zoomFactor, m_targetZoomFactor, ref m_zoomSmoothVelocity, 0.2f, float.PositiveInfinity, dt);
		return false;
	}

	private float HeightToRotateAngle(float height)
	{
		if (m_maxHeight == m_minHeight)
		{
			return 0f;
		}
		return Mathf.Clamp((height - m_minHeight) / (m_maxHeight - m_minHeight) * 90f, 0f, 90f);
	}

	public void EaseToInitial()
	{
		m_isEasing = true;
		m_targetRotateAngle = m_initialRotateAngle;
		m_targetZoomFactor = m_initialZoomFactor;
	}

	public void EaseToBest()
	{
		m_isEasing = true;
		m_targetRotateAngle = m_bestRotateAngle;
		m_targetZoomFactor = m_bestZoomFactor;
	}

	public void SetRotateAngle(float angle)
	{
		m_rotateAngle = Mathf.Clamp(angle, 0f, 90f);
	}

	public void AddRotateAngle(float delta)
	{
		m_rotateAngle = Mathf.Clamp(m_rotateAngle + delta, 0f, 90f);
	}

	public void SetIgnoreMovementInput(bool ignore)
	{
		m_ignoreMovementInput = ignore;
	}

	public void EnsureInputRegistered()
	{
		RegisterInput();
	}

	public override void ShakeCamera(CameraShakeData shakeData, float time = -1f)
	{
		if (TDGameTable.GetData("KIBO_DUEL_ARENA_ENABLE_SHAKE").boolVal)
		{
			base.ShakeCamera(shakeData, time);
		}
	}
}
