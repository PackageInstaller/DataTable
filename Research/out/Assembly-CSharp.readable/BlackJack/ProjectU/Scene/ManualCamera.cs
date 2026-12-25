using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Scene;

public abstract class ManualCamera(GameObject p1) : SingleCamera(p1)
{
	public class TouchStatus
	{
		public Vector2 m_beginPosition;

		public Vector2 m_currentPosition;

		public Vector2 m_prevPosition;

		public bool m_pressed;

		public float m_beginTimeStamp;

		public TouchStatus()
		{
			m_pressed = false;
		}
	}

	private enum TouchPhase : byte
	{
		Possible,
		Begin,
		Moved,
		Ended
	}

	protected CameraFollowMode m_cameraFollowMode;

	protected Transform m_followActor;

	protected readonly HashSet<TouchLockType> m_moveLocksContainer = new HashSet<TouchLockType>(s_touchLockTypeComparer);

	protected readonly HashSet<TouchLockType> m_clickLocksContainer = new HashSet<TouchLockType>(s_touchLockTypeComparer);

	private Vector2 m_maxProtectRange;

	private Vector2 m_minProtectRange;

	protected Vector3 m_cameraForward;

	protected Vector3 m_cameraRight;

	protected Vector3 m_smoothMoveVelocity;

	protected Vector3 m_touchMoveVelocity;

	protected Vector3 m_position;

	protected Vector3 m_smoothMoveStartPosition;

	protected Vector3 m_smoothMoveTargetPosition;

	protected float m_currentSmoothMoveTime;

	protected float m_smoothMoveTotalTime;

	protected CinemachineTrackedDolly m_cameraZoomDollyCart;

	protected float m_minZoomValue;

	protected float m_maxZoomValue;

	protected float m_defaultZoomValue;

	protected float m_currentZoomValue;

	protected float m_wheel;

	protected float m_defaultRotation;

	protected float m_startRotation;

	protected float m_currentRotation;

	protected float m_targetRotation;

	protected float m_currentRotationTime;

	protected float m_rotationLerpTotalTime = 1f;

	public static TouchLockTypeComparer s_touchLockTypeComparer = new TouchLockTypeComparer();

	private TouchPhase m_touchPhase;

	protected TouchStatus[] m_touchStatus;

	private PointerEventData m_pointData;

	private EventSystem m_eventSystem;

	private readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

	private readonly Collider2D[] hackResults = new Collider2D[128];

	private readonly List<Component> components = new List<Component>();

	private readonly HashSet<Type> componentTypesToDenyPassThrough = new HashSet<Type>();

	protected float m_manualMoveSpeedFactor;

	protected float m_autoMoveSpeed;

	protected float m_cameraFieldOfView = 55f;

	protected Rect m_logicSceneMapField = new Rect(-15f, -15f, 30f, 30f);

	protected Action m_cameraMoveEndAction;

	public List<RaycastResult> RaycastResultsReadOnly => m_raycastResults;

	public float CurrentZoomValue => m_currentZoomValue - m_minZoomValue;

	public event Action<Vector2> EventOnTouchBegan;

	public event Action<Vector2> EventOnTouchMoved;

	public event Action<Vector2> EventOnTouchEnded;

	public event Action<Vector2> EventOnTouchTap;

	public override void Tick(float p1)
	{
		if (MainCamera == null)
		{
			return;
		}
		if (IsSmoothMoving())
		{
			SmoothUpdateCameraPosition(p1);
		}
		else
		{
			UpdateTouch(Time.deltaTime);
		}
		switch (m_cameraFollowMode)
		{
		case CameraFollowMode.RangeProtect:
			if (CameraSmoothRangeProtect())
			{
				m_position = Vector3.SmoothDamp(m_position, m_smoothMoveTargetPosition, ref m_smoothMoveVelocity, 0.1f, 1000f, p1);
			}
			break;
		case CameraFollowMode.Follow:
			if (CameraSmoothMove())
			{
				m_position = Vector3.SmoothDamp(m_position, m_smoothMoveTargetPosition, ref m_smoothMoveVelocity, 0.1f, 1000f, p1);
			}
			break;
		}
		ApplyCameraPosition();
	}

	public override void Initialize()
	{
		SetupDefaultPassThroughComponents();
		m_eventSystem = EventSystem.current;
		m_pointData = new PointerEventData(m_eventSystem);
		m_touchStatus = new TouchStatus[2];
		for (int i = 0; i < m_touchStatus.Length; i++)
		{
			m_touchStatus[i] = new TouchStatus();
		}
		if (MainCamera != null)
		{
			m_minProtectRange = new Vector2(0.25f / MainCamera.aspect, 0.25f);
			m_maxProtectRange = new Vector2(1f - 0.25f / MainCamera.aspect, 0.75f);
		}
		Singleton<EventManager>.Instance._0024xob<TouchLockType, bool>(EventID.TouchClickLockEvent, ProcessLock4TouchClick);
		Singleton<EventManager>.Instance._0024xob<TouchLockType, bool>(EventID.TouchMoveLockEvent, ProcessLock4TouchMove);
	}

	public override void Enable()
	{
		UpdateCameraMoveDir();
		base.Enable();
	}

	public override void Disable()
	{
		m_cameraFollowMode = CameraFollowMode.Default;
		m_followActor = null;
		base.Disable();
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		if (m_moveLocksContainer.Count > 0)
		{
			foreach (TouchLockType item in m_moveLocksContainer)
			{
				Debug.LogError("ManualCamera.UnInitialize m_moveLocksContainer " + item);
			}
			m_moveLocksContainer.Clear();
		}
		if (m_clickLocksContainer.Count > 0)
		{
			foreach (TouchLockType item2 in m_clickLocksContainer)
			{
				Debug.LogError("ManualCamera.UnInitialize m_moveLocksContainer " + item2);
			}
			m_clickLocksContainer.Clear();
		}
		Singleton<EventManager>.Instance._0024Zob<TouchLockType, bool>(EventID.TouchClickLockEvent, ProcessLock4TouchClick);
		Singleton<EventManager>.Instance._0024Zob<TouchLockType, bool>(EventID.TouchMoveLockEvent, ProcessLock4TouchMove);
		m_cameraFollowMode = CameraFollowMode.Default;
		m_followActor = null;
	}

	public override void Reset()
	{
		m_currentSmoothMoveTime = 0f;
		m_smoothMoveTotalTime = 0f;
		m_cameraMoveEndAction = null;
	}

	public void SetCameraRoation(int p1)
	{
	}

	public float SetCameraPosition(Vector3 p1, float p2, bool p3 = false, Action p4 = null, float p5 = 0f)
	{
		if (p5 >= 0f)
		{
			p1.y = p5;
		}
		FixLookAtPostion(ref p1);
		if ((double)Vector3.Distance(p1, m_position) < 0.001)
		{
			p4?.Invoke();
			return 0f;
		}
		CameraMoveEnd();
		if (m_cameraMoveEndAction != null)
		{
			Debug.LogError("异常错误 请检查逻辑 m_cameraMoveEndAction!=null！");
		}
		m_cameraMoveEndAction = p4;
		m_smoothMoveTargetPosition = p1;
		m_smoothMoveStartPosition = m_position;
		m_currentSmoothMoveTime = 0f;
		m_smoothMoveTotalTime = 0f;
		if (p3)
		{
			m_position = m_smoothMoveTargetPosition;
			ApplyCameraPosition();
			CameraMoveEnd();
		}
		else
		{
			m_smoothMoveTotalTime = Mathf.Min(1f, GetCameraMoveTimeWithMoveSpeed((p2 > 1f) ? p2 : m_autoMoveSpeed));
		}
		return m_smoothMoveTotalTime;
	}

	public float SetCameraPositionByTime(Vector3 p1, float p2, Action p3 = null)
	{
		p1.y = 0f;
		FixLookAtPostion(ref p1);
		if ((double)Vector3.Distance(p1, m_position) < 0.001 || (double)Vector3.Distance(p1, m_smoothMoveTargetPosition) < 0.001)
		{
			p3?.Invoke();
			return 0f;
		}
		CameraMoveEnd();
		m_cameraMoveEndAction = p3;
		m_smoothMoveTargetPosition = p1;
		m_smoothMoveStartPosition = m_position;
		m_currentSmoothMoveTime = 0f;
		m_smoothMoveTotalTime = p2;
		return m_smoothMoveTotalTime;
	}

	public virtual void InitializeDefaultValue()
	{
	}

	public void SetFollowActorMode(Transform p1, CameraFollowMode p2 = CameraFollowMode.Default)
	{
		if (p1 != null)
		{
			m_followActor = p1;
			m_smoothMoveTargetPosition = m_position;
		}
		m_smoothMoveVelocity = Vector2.zero;
		m_cameraFollowMode = p2;
	}

	public virtual void UpdateCameraNoise()
	{
	}

	protected void ApplyCameraPosition()
	{
		m_position = GetLogicMapReachablePos(m_position);
		m_root.transform.localPosition = GetMapPhysicsPosition(m_position);
		if (null != m_cameraZoomDollyCart)
		{
			m_cameraZoomDollyCart.m_PathPosition = CurrentZoomValue;
		}
	}

	protected bool UpdateTouch(float p1)
	{
		bool result = false;
		TouchFromFinger();
		TouchFromMouse();
		if (!IsEnableMove())
		{
			return false;
		}
		if (m_touchStatus[0].m_pressed || m_touchStatus[1].m_pressed)
		{
			result = true;
			Vector3 position = m_position;
			if (m_touchStatus[0].m_pressed ^ m_touchStatus[1].m_pressed)
			{
				int num = ((!m_touchStatus[0].m_pressed) ? 1 : 0);
				Vector2 vector = ScreenPositionToViewPosition(m_touchStatus[num].m_currentPosition - m_touchStatus[num].m_prevPosition) * m_manualMoveSpeedFactor;
				m_touchStatus[num].m_prevPosition = m_touchStatus[num].m_currentPosition;
				position -= vector.x * m_cameraRight + vector.y * m_cameraForward;
			}
			else if (m_touchStatus[0].m_pressed && m_touchStatus[1].m_pressed && (double)Mathf.Abs(m_wheel) < 1E-05)
			{
				Vector2 vector2 = (m_touchStatus[0].m_prevPosition + m_touchStatus[1].m_prevPosition) * 0.5f;
				Vector2 vector3 = (m_touchStatus[0].m_currentPosition + m_touchStatus[1].m_currentPosition) * 0.5f;
				Vector2 vector4 = ScreenPositionToViewPosition(vector3 - vector2) * m_manualMoveSpeedFactor;
				position -= vector4.x * m_cameraRight + vector4.y * m_cameraForward;
				float num2 = Vector2.Distance(ScreenPositionToViewPosition(m_touchStatus[0].m_prevPosition), ScreenPositionToViewPosition(m_touchStatus[1].m_prevPosition));
				float num3 = Vector2.Distance(ScreenPositionToViewPosition(m_touchStatus[0].m_currentPosition), ScreenPositionToViewPosition(m_touchStatus[1].m_currentPosition));
				if (num2 > 0f && num3 > 0f)
				{
					m_currentZoomValue = Mathf.Clamp(m_currentZoomValue * num3 / num2, m_minZoomValue, m_maxZoomValue);
				}
				m_touchStatus[0].m_prevPosition = m_touchStatus[0].m_currentPosition;
				m_touchStatus[1].m_prevPosition = m_touchStatus[1].m_currentPosition;
			}
			if (p1 > 0f)
			{
				m_touchMoveVelocity = (position - m_position) / p1;
			}
			m_position = position;
		}
		else
		{
			float magnitude = m_touchMoveVelocity.magnitude;
			if (magnitude > 0f)
			{
				float num4 = Mathf.Max(magnitude - magnitude * p1 * CameraConstDefine.m_cameraCancelManualMoveAcceleration, 0f);
				m_touchMoveVelocity = m_touchMoveVelocity / magnitude * num4;
				m_position += m_touchMoveVelocity * p1;
			}
		}
		return result;
	}

	protected void TouchFromMouse()
	{
		if (Input.touchCount <= 0)
		{
			TouchStatus touchStatus = m_touchStatus[0];
			if (Input.GetMouseButtonDown(0))
			{
				touchStatus.m_pressed = false;
				if (!IsTouchUI(Input.mousePosition))
				{
					touchStatus.m_beginPosition = (touchStatus.m_currentPosition = (touchStatus.m_prevPosition = Input.mousePosition));
					touchStatus.m_pressed = true;
				}
				FireTouchEvent(touchStatus, TouchPhase.Begin);
			}
			if (Input.GetMouseButtonUp(0))
			{
				FireTouchEvent(touchStatus, TouchPhase.Ended);
				touchStatus.m_pressed = false;
			}
			if (Input.GetMouseButton(0))
			{
				touchStatus.m_currentPosition = Input.mousePosition;
				FireTouchEvent(touchStatus, TouchPhase.Moved);
			}
		}
		m_wheel = Input.GetAxis("Mouse ScrollWheel");
		if (IsEnableMove() && (double)Math.Abs(m_wheel) > 1E-05 && !IsTouchUI(Input.mousePosition))
		{
			float num = 1f + m_wheel;
			m_currentZoomValue = Mathf.Clamp(m_currentZoomValue * num, m_minZoomValue, m_maxZoomValue);
		}
	}

	protected void TouchFromFinger()
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if ((m_moveLocksContainer.Contains(TouchLockType.Formation) && touch.fingerId >= 1) || touch.fingerId >= 2)
			{
				continue;
			}
			TouchStatus touchStatus = m_touchStatus[touch.fingerId];
			if (touch.phase == UnityEngine.TouchPhase.Began)
			{
				if (!IsTouchUI(touch.position))
				{
					touchStatus.m_beginPosition = (touchStatus.m_currentPosition = (touchStatus.m_prevPosition = touch.position));
					touchStatus.m_pressed = true;
				}
				FireTouchEvent(touchStatus, TouchPhase.Begin);
			}
			else if (touch.phase == UnityEngine.TouchPhase.Ended || touch.phase == UnityEngine.TouchPhase.Canceled)
			{
				FireTouchEvent(touchStatus, TouchPhase.Ended);
				touchStatus.m_pressed = false;
			}
			else if (touch.phase == UnityEngine.TouchPhase.Moved)
			{
				touchStatus.m_currentPosition = touch.position;
				FireTouchEvent(touchStatus, TouchPhase.Moved);
			}
		}
	}

	private bool IsFirstFingerTouchUI(int p1, Vector3 p2)
	{
		if (p1 == 0 && IsTouchUI(p2))
		{
			return true;
		}
		return false;
	}

	private void FireTouchEvent(TouchStatus p1, TouchPhase p2)
	{
		if (!p1.m_pressed)
		{
			return;
		}
		switch (p2)
		{
		case TouchPhase.Begin:
			m_touchPhase = TouchPhase.Possible;
			p1.m_beginTimeStamp = Time.realtimeSinceStartup;
			break;
		case TouchPhase.Moved:
			if (m_touchPhase == TouchPhase.Begin || m_touchPhase == TouchPhase.Moved)
			{
				m_touchPhase = TouchPhase.Moved;
				if (EventOnTouchMoved != null)
				{
					EventOnTouchMoved(p1.m_currentPosition);
				}
			}
			else if (m_touchPhase == TouchPhase.Possible && Vector2.Distance(p1.m_currentPosition, p1.m_beginPosition) > 0.01f)
			{
				m_touchPhase = TouchPhase.Begin;
				if (EventOnTouchBegan != null)
				{
					EventOnTouchBegan(p1.m_currentPosition);
				}
			}
			break;
		case TouchPhase.Ended:
			if (m_touchPhase == TouchPhase.Begin || m_touchPhase == TouchPhase.Moved)
			{
				m_touchPhase = TouchPhase.Ended;
				if (EventOnTouchEnded != null)
				{
					EventOnTouchEnded(p1.m_currentPosition);
				}
			}
			if (Time.realtimeSinceStartup - p1.m_beginTimeStamp < 2f && Vector2.Distance(p1.m_currentPosition, p1.m_beginPosition) < 30f && IsEnableClick() && EventOnTouchTap != null)
			{
				EventOnTouchTap(p1.m_beginPosition);
			}
			break;
		}
	}

	protected Vector2 ScreenPositionToViewPosition(Vector2 p1)
	{
		return new Vector2(p1.x / (float)Screen.width, p1.y / (float)Screen.height) * 2f * 10f * MainCamera.aspect;
	}

	protected void UpdateCameraRotationValue(float p1, bool p2 = false)
	{
		if ((double)m_rotationLerpTotalTime <= 1E-05)
		{
			m_root.transform.rotation = Quaternion.Euler(0f, m_targetRotation, 0f);
			return;
		}
		if (p2)
		{
			m_currentRotationTime = m_rotationLerpTotalTime;
		}
		else
		{
			m_currentRotationTime += p1;
		}
		if (!(m_currentRotationTime - m_rotationLerpTotalTime > 0f))
		{
			m_currentRotation = Mathf.Lerp(m_startRotation, m_targetRotation, Easing.Sinusoidal.Out(m_currentRotationTime / m_rotationLerpTotalTime));
			if (!float.IsNaN(m_currentRotation))
			{
				m_root.transform.rotation = Quaternion.Euler(0f, m_currentRotation, 0f);
			}
		}
	}

	protected void SmoothUpdateCameraPosition(float p1)
	{
		m_currentSmoothMoveTime += p1;
		float k = Mathf.Clamp01(m_currentSmoothMoveTime / m_smoothMoveTotalTime);
		m_position = Vector3.LerpUnclamped(m_smoothMoveStartPosition, m_smoothMoveTargetPosition, Easing.Sinusoidal.InOut(k));
		if (!IsSmoothMoving())
		{
			CameraMoveEnd();
		}
	}

	protected void CameraMoveEnd()
	{
		if (m_cameraMoveEndAction != null)
		{
			Action cameraMoveEndAction = m_cameraMoveEndAction;
			m_cameraMoveEndAction = null;
			cameraMoveEndAction();
		}
	}

	private bool CameraSmoothMove()
	{
		if (m_followActor != null)
		{
			m_smoothMoveTargetPosition = m_followActor.transform.position;
			m_smoothMoveTargetPosition.y = 0f;
			FixLookAtPostion(ref m_smoothMoveTargetPosition);
			return true;
		}
		return false;
	}

	private bool CameraSmoothRangeProtect()
	{
		Vector3 vector = MainCamera.WorldToViewportPoint(m_followActor.transform.position + new Vector3(0f, 0.5f, 0f));
		if (vector.x > m_minProtectRange.x && vector.x < m_maxProtectRange.x && vector.y > m_minProtectRange.y && vector.y < m_maxProtectRange.y)
		{
			return false;
		}
		float num = 0.5f;
		if (vector.x < m_minProtectRange.x)
		{
			m_smoothMoveTargetPosition = m_position - m_cameraRight * num;
		}
		else if (vector.x > m_maxProtectRange.x)
		{
			m_smoothMoveTargetPosition = m_position + m_cameraRight * num;
		}
		if (vector.y < m_minProtectRange.y)
		{
			m_smoothMoveTargetPosition = m_position - m_cameraForward * num;
		}
		else if (vector.y > m_maxProtectRange.y)
		{
			m_smoothMoveTargetPosition = m_position + m_cameraForward * num;
		}
		return true;
	}

	public void FixLookAtPostion(ref Vector3 p1)
	{
		if (p1.x < m_logicSceneMapField.x)
		{
			p1.x = m_logicSceneMapField.x;
		}
		else if (p1.x > m_logicSceneMapField.x + m_logicSceneMapField.width)
		{
			p1.x = m_logicSceneMapField.x + m_logicSceneMapField.width;
		}
		if (p1.z < m_logicSceneMapField.y)
		{
			p1.z = m_logicSceneMapField.y;
		}
		else if (p1.z > m_logicSceneMapField.y + m_logicSceneMapField.height)
		{
			p1.z = m_logicSceneMapField.y + m_logicSceneMapField.height;
		}
	}

	protected bool IsSmoothMoving()
	{
		if (m_smoothMoveTotalTime > 0f)
		{
			return m_currentSmoothMoveTime < m_smoothMoveTotalTime;
		}
		return false;
	}

	private bool IsSmoothRotating()
	{
		return m_currentRotationTime < m_rotationLerpTotalTime;
	}

	protected float GetCameraMoveTimeWithMoveSpeed(float p1)
	{
		float num = Vector3.Distance(m_position, m_smoothMoveTargetPosition) / p1;
		if (!(num > 0f))
		{
			return 0.01f;
		}
		return num;
	}

	protected Vector3 GetLogicMapReachablePos(Vector3 p1)
	{
		if (p1.x < m_logicSceneMapField.x)
		{
			p1.x = m_logicSceneMapField.x;
			m_touchMoveVelocity = Vector2.zero;
		}
		else if (p1.x > m_logicSceneMapField.x + m_logicSceneMapField.width)
		{
			p1.x = m_logicSceneMapField.x + m_logicSceneMapField.width;
			m_touchMoveVelocity = Vector2.zero;
		}
		if (p1.z < m_logicSceneMapField.y)
		{
			p1.z = m_logicSceneMapField.y;
			m_touchMoveVelocity = Vector2.zero;
		}
		else if (p1.z > m_logicSceneMapField.y + m_logicSceneMapField.height)
		{
			p1.z = m_logicSceneMapField.y + m_logicSceneMapField.height;
			m_touchMoveVelocity = Vector2.zero;
		}
		return p1;
	}

	protected Vector3 GetMapPhysicsPosition(Vector3 p1)
	{
		return p1;
	}

	protected virtual void UpdateLogicMapFieldRect()
	{
	}

	public bool CheckInputModule()
	{
		if (m_eventSystem.currentInputModule == null)
		{
			return false;
		}
		return true;
	}

	private bool IsTouchUI(Vector2 p1)
	{
		if (m_eventSystem == null)
		{
			if (EventSystem.current == null)
			{
				return false;
			}
			m_eventSystem = EventSystem.current;
			m_pointData = new PointerEventData(m_eventSystem);
		}
		if (!CheckInputModule())
		{
			return true;
		}
		m_pointData.Reset();
		m_pointData.position = p1;
		m_raycastResults.Clear();
		m_eventSystem.RaycastAll(m_pointData, m_raycastResults);
		int num = Physics2D.OverlapPointNonAlloc(p1, hackResults);
		for (int i = 0; i < num; i++)
		{
			RaycastResult result = new RaycastResult
			{
				gameObject = hackResults[i].gameObject
			};
			if (m_raycastResults.FindIndex((RaycastResult raycastResult) => raycastResult.gameObject == result.gameObject) < 0)
			{
				m_raycastResults.Add(result);
			}
		}
		Array.Clear(hackResults, 0, num);
		foreach (RaycastResult raycastResult in m_raycastResults)
		{
			raycastResult.gameObject.GetComponents(components);
			try
			{
				foreach (Component component in components)
				{
					if (component != null && componentTypesToDenyPassThrough.Contains(component.GetType()))
					{
						return true;
					}
				}
			}
			finally
			{
				components.Clear();
			}
		}
		return false;
	}

	private void SetupDefaultPassThroughComponents()
	{
		componentTypesToDenyPassThrough.Add(typeof(Scrollbar));
		componentTypesToDenyPassThrough.Add(typeof(Button));
		componentTypesToDenyPassThrough.Add(typeof(Dropdown));
		componentTypesToDenyPassThrough.Add(typeof(Toggle));
		componentTypesToDenyPassThrough.Add(typeof(Slider));
		componentTypesToDenyPassThrough.Add(typeof(InputField));
		componentTypesToDenyPassThrough.Add(typeof(Image));
		componentTypesToDenyPassThrough.Add(typeof(Text));
		componentTypesToDenyPassThrough.Add(typeof(EmptyImage));
		componentTypesToDenyPassThrough.Add(typeof(RawImage));
	}

	public void ProcessLock4TouchMove(TouchLockType p1, bool p2)
	{
		if (p2)
		{
			if (m_moveLocksContainer.Contains(p1))
			{
				Debug.Log($"[Error] Camera Touch Move Lock State {p1} Is Exists, Add Failed!");
			}
			else
			{
				m_moveLocksContainer.Add(p1);
			}
		}
		else if (m_moveLocksContainer.Contains(p1))
		{
			m_moveLocksContainer.Remove(p1);
		}
	}

	public void ProcessLock4TouchClick(TouchLockType p1, bool p2)
	{
		if (p2)
		{
			if (m_clickLocksContainer.Contains(p1))
			{
				Debug.Log($"[Error] Camera Touch Click Lock State {p1} Is Exists, Add Failed!");
			}
			else
			{
				m_clickLocksContainer.Add(p1);
			}
		}
		else if (m_clickLocksContainer.Contains(p1))
		{
			m_clickLocksContainer.Remove(p1);
		}
	}

	private bool IsEnableClick()
	{
		return m_clickLocksContainer.Count == 0;
	}

	private bool IsEnableMove()
	{
		return m_moveLocksContainer.Count == 0;
	}

	protected void UpdateCameraMoveDir()
	{
		if (m_cameraZoomDollyCart != null)
		{
			m_cameraForward = m_cameraZoomDollyCart.m_Path.transform.forward;
			m_cameraRight = m_cameraZoomDollyCart.m_Path.transform.right;
		}
	}
}
