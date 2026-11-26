using System;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class BirdViewCameraTacticsManager : NewCameraTacticsBase
{
	public Vector3 m_lookPosition;

	private Vector3 m_redPos;

	private Vector3 m_bluePos;

	private TDKiboDuelMap m_cameraConfig;

	private Vector3 m_lastMousePosition;

	private Vector3 m_blueToRedDir;

	private Vector3 m_verticalVector;

	private Vector3 m_cameraForward;

	private Vector3 m_verticalCameraForward;

	private Vector3 m_fieldSize;

	private float m_moveScale;

	private Vector3 m_midField;

	private Quaternion m_rotatePlane;

	private WeatherFog m_weatherFog;

	private bool m_isSwitchIn;

	private bool m_isSwitchOut;

	private CinemachineBrain m_cameraBrain;

	private float m_cameraHeight;

	public bool mouseControl = true;

	public bool isUnderControl;

	public bool isDraggingMap;

	public bool isOnScrollView;

	private Vector2 dragDelta;

	private const float m_smoothTime = 0.2f;

	private float m_smoothVelocity;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		InitializeConfig();
		mouseControl = true;
		m_cameraBrain = CameraManager.GetMainCameraBrain();
	}

	public override void Update()
	{
		base.Update();
		UpdateFog();
		UpdatePcUIPinch();
	}

	private void UpdatePcUIPinch()
	{
		if (KiboDuelAPI.IsEnableBirdView() && !m_isSwitchIn && AppConfigManager.IsPcPlatform && mouseControl && !isOnScrollView && Mouse.current != null && Mouse.current.scroll != null)
		{
			Vector2 vector = Mouse.current.scroll.ReadValue();
			if (vector.y != 0f)
			{
				float y = vector.y;
				float target = Mathf.Clamp(m_cameraHeight - m_cameraConfig.cameraScaleSpeed * 10f * y, m_cameraConfig.cameraMinHeight, m_cameraConfig.cameraMaxHeight);
				m_cameraHeight = Mathf.SmoothDamp(m_cameraHeight, target, ref m_smoothVelocity, 0.2f);
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		if (cameraState == ECameraState.Foreground)
		{
			ScreenTouch.On_Pinch -= On_PinchHandle;
			ScreenTouch.On_Drag -= On_DragHandle;
			ScreenTouch.On_DragStart -= On_BeginDragHandle;
			ScreenTouch.On_DragEnd -= On_EndDragHandle;
		}
	}

	public void SetLookTarget(Vector3 pos)
	{
		pos.y = m_lookPosition.y;
		Vector3 lookPosition = CheckPosition(pos);
		m_lookPosition = lookPosition;
	}

	private void UpdateFog()
	{
		if (m_cameraBrain != null && m_cameraBrain.ActiveBlend != null && !AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			if (m_isSwitchIn)
			{
				m_weatherFog.m_setting.fogStrength = 1f - m_cameraBrain.ActiveBlend.TimeInBlend / m_cameraBrain.ActiveBlend.Duration;
			}
			if (m_isSwitchOut)
			{
				m_weatherFog.m_setting.fogStrength = m_cameraBrain.ActiveBlend.TimeInBlend / m_cameraBrain.ActiveBlend.Duration;
			}
		}
	}

	public override void UpdateFollowNode()
	{
		if (EntityManager.ControllingEntity != null)
		{
			CheckUnderControl();
			UpdateLookAtPosition();
			float num = m_cameraHeight / cineMachineCamera.transform.forward.y;
			postion = m_lookPosition + num * cineMachineCamera.transform.forward;
			if (m_cameraConfig.cameraMovement.Count == 3)
			{
				Vector3 vector = new Vector3
				{
					x = m_cameraConfig.cameraMovement.get_Item(0),
					y = m_cameraConfig.cameraMovement.get_Item(1),
					z = m_cameraConfig.cameraMovement.get_Item(2)
				};
				postion += vector;
			}
		}
	}

	public override void UpdateLookAtNode()
	{
	}

	private void CheckUnderControl()
	{
	}

	public void InitializeConfig()
	{
		m_cameraConfig = KiboDuelAPI.GetMapData().tdKiboDuelMap;
		SetCameraFov(m_cameraConfig.cameraFov);
		InitializeParams();
	}

	public void ShowCursor(bool flag)
	{
		if (KiboDuelAPI.IsBattleExit())
		{
			if (!flag)
			{
				InputManager.ReleaseMouseControl(MouseControlSource.Gameplay, this);
			}
		}
		else
		{
			InputManager.SetCameraFollowMouse(!flag, MouseControlSource.Gameplay, this);
		}
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		m_weatherFog = RealWeather.GetWeatherModuleByGroup<WeatherFog>(EWeatherGroup.Scene) as WeatherFog;
		if ((bool)m_weatherFog)
		{
			m_isSwitchIn = true;
		}
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
		ScreenTouch.On_Pinch += On_PinchHandle;
		ScreenTouch.On_Drag += On_DragHandle;
		ScreenTouch.On_DragStart += On_BeginDragHandle;
		ScreenTouch.On_DragEnd += On_EndDragHandle;
		mouseControl = true;
		ShowCursor(flag: true);
		if ((bool)m_weatherFog && !AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			m_weatherFog.m_setting.fogStrength = 0f;
			m_isSwitchIn = false;
		}
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		ScreenTouch.On_Pinch -= On_PinchHandle;
		ScreenTouch.On_Drag -= On_DragHandle;
		ScreenTouch.On_DragStart -= On_BeginDragHandle;
		ScreenTouch.On_DragEnd -= On_EndDragHandle;
		ShowCursor(flag: false);
		mouseControl = true;
		if ((bool)m_weatherFog)
		{
			m_isSwitchOut = true;
		}
		dragDelta = Vector2.zero;
		isUnderControl = false;
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		if ((bool)m_weatherFog && !AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			m_weatherFog.m_setting.fogStrength = 1f;
			m_isSwitchOut = false;
		}
	}

	private void On_PinchHandle(Gesture gesture)
	{
		if (!AppConfigManager.IsPcPlatform)
		{
			float deltaPinch = gesture.deltaPinch;
			float target = Mathf.Clamp(m_cameraHeight - m_cameraConfig.cameraScaleSpeed * 10f * deltaPinch, m_cameraConfig.cameraMinHeight, m_cameraConfig.cameraMaxHeight);
			m_cameraHeight = Mathf.SmoothDamp(m_cameraHeight, target, ref m_smoothVelocity, 0.2f);
		}
	}

	private void On_DragHandle(Gesture gesture)
	{
		dragDelta = gesture.deltaPosition;
	}

	private void On_BeginDragHandle(Gesture gesture)
	{
		isUnderControl = true;
	}

	private void On_EndDragHandle(Gesture gesture)
	{
		dragDelta = Vector2.zero;
		isUnderControl = false;
	}

	private void InitializeParams()
	{
		m_bluePos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		m_redPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
		m_midField = (m_redPos + m_bluePos) / 2f;
		m_blueToRedDir = (m_redPos - m_bluePos).normalized;
		m_verticalVector = new Vector3(m_redPos.z - m_bluePos.z, 0f, 0f - (m_redPos.x - m_bluePos.x)).normalized;
		m_rotatePlane = Quaternion.Euler(0f, m_cameraConfig.cameraAnglePlane, 0f);
		m_cameraForward = CalCameraRotate(m_cameraConfig.cameraAngleY);
		rotation = Quaternion.LookRotation(m_cameraForward);
		m_cameraForward.y = 0f;
		m_cameraForward.Normalize();
		m_verticalCameraForward = new Vector3(m_cameraForward.z, 0f, 0f - m_cameraForward.x);
		m_fieldSize = m_cameraConfig.duelArea.ToVec3();
		m_moveScale = (0f - GetFieldSize().x) / (float)Screen.width;
		m_cameraHeight = m_cameraConfig.cameraOriginHeight;
	}

	private Vector3 GetFieldSize()
	{
		Vector3 fieldSize = m_fieldSize;
		float num = m_cameraHeight / m_cameraConfig.cameraOriginHeight;
		fieldSize.x -= m_cameraConfig.cameraProtectDisX * num * 2f;
		fieldSize.z -= m_cameraConfig.cameraProtectDisZ * num * 2f;
		fieldSize.x = Mathf.Max(0f, fieldSize.x);
		fieldSize.z = Mathf.Max(0f, fieldSize.z);
		return fieldSize;
	}

	private void UpdateLookAtPosition()
	{
		Entity entity = EntityManager.ControllingEntity.GetEntity<Entity>();
		if (entity != null && !isDraggingMap)
		{
			Vector3 origin = entity.transform.position;
			if (isUnderControl && mouseControl)
			{
				origin = HandleControl();
			}
			dragDelta = Vector2.zero;
			m_lookPosition = CheckPosition(origin);
		}
	}

	private Vector3 CheckPosition(Vector3 origin)
	{
		float num = Mathf.Clamp(Vector3.Dot(origin - m_midField, m_blueToRedDir), (0f - GetFieldSize().x) * 0.5f, GetFieldSize().x * 0.5f);
		float num2 = Mathf.Clamp(Vector3.Dot(origin - m_midField, m_verticalVector), (0f - GetFieldSize().z) * 0.5f, GetFieldSize().z * 0.5f);
		return m_midField + m_blueToRedDir * num + m_verticalVector * num2;
	}

	private Vector3 HandleControl()
	{
		Vector2 vector = dragDelta;
		Vector3 moveDirection = m_verticalCameraForward * vector.x + m_cameraForward * vector.y;
		moveDirection *= m_moveScale;
		m_lastMousePosition = Input.mousePosition;
		return ClampPositionToRectangle(moveDirection);
	}

	private Vector3 ClampPositionToRectangle(Vector3 moveDirection)
	{
		Vector3 lhs = m_lookPosition - m_midField;
		float num = Vector3.Dot(lhs, m_blueToRedDir);
		float num2 = Vector3.Dot(lhs, m_verticalVector);
		float num3 = Vector3.Dot(moveDirection, m_blueToRedDir);
		float num4 = Vector3.Dot(moveDirection, m_verticalVector);
		float num5;
		if (num3 == 0f)
		{
			num5 = float.PositiveInfinity;
		}
		else
		{
			num5 = ((num3 > 0f) ? ((GetFieldSize().x * 0.5f - num) / num3) : (((0f - GetFieldSize().x) * 0.5f - num) / num3));
		}
		float num6;
		if (num4 == 0f)
		{
			num6 = float.PositiveInfinity;
		}
		else
		{
			num6 = ((num4 > 0f) ? ((GetFieldSize().z * 0.5f - num2) / num4) : (((0f - GetFieldSize().z) * 0.5f - num2) / num4));
		}
		if (num5 >= 1f && num6 >= 1f)
		{
			return m_lookPosition + moveDirection;
		}
		float num7 = Mathf.Min(num5, num6);
		Vector3 vector = m_lookPosition + moveDirection * num7;
		Vector3 lhs2 = moveDirection * (1f - num7);
		bool flag = num6 < num5;
		bool flag2 = num5 < num6;
		if (flag)
		{
			lhs2 = m_blueToRedDir * Vector3.Dot(lhs2, m_blueToRedDir);
		}
		else
		{
			lhs2 = ((!flag2) ? Vector3.zero : (m_verticalVector * Vector3.Dot(lhs2, m_verticalVector)));
		}
		return vector + lhs2;
	}

	private Vector3 CalCameraRotate(float angle)
	{
		Vector3 normalized = Vector3.Cross(m_blueToRedDir, Vector3.up).normalized;
		float num = Mathf.Tan(angle * (MathF.PI / 180f));
		Vector3 normalized2 = (normalized - Vector3.up * num).normalized;
		if (Vector3.Dot(Vector3.Cross(-normalized2.normalized, m_blueToRedDir), Vector3.up) > 0f)
		{
			normalized2 = (-normalized - Vector3.up * num).normalized;
		}
		return m_rotatePlane * normalized2;
	}
}
