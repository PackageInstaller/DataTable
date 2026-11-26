using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class ScreenTouch : MonoBehaviour
{
	public delegate void TouchHandler(Gesture gesture);

	private static HashSet<ScreenTouchType> allCacheTouchType = new HashSet<ScreenTouchType>(Enum.GetValues(typeof(ScreenTouchType)).Cast<ScreenTouchType>());

	private static HashSet<ScreenTouchType> forbidTouchType = new HashSet<ScreenTouchType>();

	public bool printEvent;

	public FingerCenter center;

	private static ScreenTouch m_instance;

	public static float DeadZoneLongTouch = 16f;

	public static bool IsCloudTouchMode
	{
		get
		{
			if (RuntimeConfigurationManager.IsCloudGame && AppConfigManager.IsPcPlatform && AppConfigManager.IsMobilePlatformForUI)
			{
				return RuntimeConfigurationManager.GetRuntimeInputMode() == RuntimeInputMode.Touch;
			}
			return false;
		}
	}

	public static ScreenTouch instance
	{
		get
		{
			if (!m_instance)
			{
				m_instance = UnityEngine.Object.FindObjectOfType(typeof(ScreenTouch)) as ScreenTouch;
				if (!m_instance)
				{
					m_instance = new GameObject("ScreenTouch").AddComponent<ScreenTouch>();
				}
			}
			return m_instance;
		}
	}

	public static event TouchHandler On_Touch;

	public static event TouchHandler On_Click;

	public static event TouchHandler On_DoubleClick;

	public static event TouchHandler On_LongTapStart;

	public static event TouchHandler On_LongTap;

	public static event TouchHandler On_LongTapEnd;

	public static event TouchHandler On_SafeLongTapStart;

	public static event TouchHandler On_SafeLongTap;

	public static event TouchHandler On_SafeLongTapEnd;

	public static event TouchHandler On_DragStart;

	public static event TouchHandler On_Drag;

	public static event TouchHandler On_DragEnd;

	public static event TouchHandler On_PinchStart;

	public static event TouchHandler On_Pinch;

	public static event TouchHandler On_PinchEnd;

	public static event TouchHandler OnUI_Touch;

	public static event TouchHandler OnUI_StayEnd;

	public static event TouchHandler OnUI_Click;

	public static event TouchHandler OnUI_DoubleClick;

	public static event TouchHandler OnUI_LongTapStart;

	public static event TouchHandler OnUI_LongTap;

	public static event TouchHandler OnUI_LongTapEnd;

	public static event TouchHandler OnUI_SafeLongTapStart;

	public static event TouchHandler OnUI_SafeLongTap;

	public static event TouchHandler OnUI_SafeLongTapEnd;

	public static event TouchHandler OnUI_DragStart;

	public static event TouchHandler OnUI_Drag;

	public static event TouchHandler OnUI_DragEnd;

	public static event TouchHandler OnUI_PinchStart;

	public static event TouchHandler OnUI_Pinch;

	public static event TouchHandler OnUI_PinchEnd;

	public static event TouchHandler OnUI_TouchEnd;

	public static event TouchHandler On_TouchEnd;

	public ScreenTouch()
	{
		center = new FingerCenter(OnCreateGesture);
		forbidTouchType.Clear();
	}

	private void Awake()
	{
		m_instance = this;
	}

	private void Start()
	{
		center.InitializeCamera();
	}

	private void Update()
	{
		if (!(m_instance != this))
		{
			center.RefreshAllFingers();
		}
	}

	private void OnCreateGesture(Gesture gesture)
	{
		if (printEvent)
		{
			if (gesture.isOverUI)
			{
				Debug.LogError($"UI {center.GetFingerCount()} : {gesture.eventType}");
			}
			else
			{
				Debug.LogError($"Scene {center.GetFingerCount()} : {gesture.eventType}");
			}
		}
		switch (gesture.eventType)
		{
		case ETouchEvent.On_Touch:
			if (gesture.isOverUI)
			{
				if (gesture != null && gesture.go != null)
				{
					SingletonMono<InputManager>.Instance.SetFullGameObjectPath(gesture.go);
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UITouch))
				{
					OnUI_Touch?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null && gesture.go != null)
				{
					SingletonMono<InputManager>.Instance.SetFullGameObjectPath(gesture.go);
				}
				if (!forbidTouchType.Contains(ScreenTouchType.Touch))
				{
					On_Touch?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_StayEnd:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIStayEnd))
				{
					OnUI_StayEnd?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_Click:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIClick))
				{
					OnUI_Click?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.Click))
				{
					On_Click?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_DoubleClick:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIDoubleClick))
				{
					OnUI_DoubleClick?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.DoubleClick))
				{
					On_DoubleClick?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_LongTapStart:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UILongTapStart))
				{
					OnUI_LongTapStart?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.LongTapStart))
				{
					On_LongTapStart?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_LongTap:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UILongTap))
				{
					OnUI_LongTap?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.LongTap))
				{
					On_LongTap?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_LongTapEnd:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UILongTapEnd))
				{
					OnUI_LongTapEnd?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.LongTapEnd))
				{
					On_LongTapEnd?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_SafeLongTapStart:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UISafeLongTapStart))
				{
					OnUI_SafeLongTapStart?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.SafeLongTapStart))
				{
					On_SafeLongTapStart?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_SafeLongTap:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UISafeLongTap))
				{
					OnUI_SafeLongTap?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.SafeLongTap))
				{
					On_SafeLongTap?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_SafeLongTapEnd:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UISafeLongTapEnd))
				{
					OnUI_SafeLongTapEnd?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.SafeLongTapEnd))
				{
					On_SafeLongTapEnd?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_DragStart:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIDragStart))
				{
					OnUI_DragStart?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.DragStart))
				{
					On_DragStart?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_Drag:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIDrag))
				{
					OnUI_Drag?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.Drag))
				{
					On_Drag?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_DragEnd:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIDragEnd))
				{
					OnUI_DragEnd?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.DragEnd))
				{
					On_DragEnd?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_PinchStart:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIPinchStart))
				{
					OnUI_PinchStart?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.PinchStart))
				{
					On_PinchStart?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_Pinch:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIPinch))
				{
					OnUI_Pinch?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.Pinch))
				{
					On_Pinch?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_PinchEnd:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UIPinchEnd))
				{
					OnUI_PinchEnd?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.PinchEnd))
				{
					On_PinchEnd?.Invoke(gesture);
				}
			}
			break;
		case ETouchEvent.On_TouchEnd:
			if (gesture.isOverUI)
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.UITouchEnd))
				{
					OnUI_TouchEnd?.Invoke(gesture);
				}
			}
			else
			{
				if (gesture != null)
				{
					_ = gesture.go != null;
				}
				if (!forbidTouchType.Contains(ScreenTouchType.TouchEnd))
				{
					On_TouchEnd?.Invoke(gesture);
				}
			}
			break;
		}
	}

	public static void SimulateTouch(Vector2 pos)
	{
		instance.center.SimulateFingerTouch(pos);
	}

	public static void AddForbidTouchType(ScreenTouchType touchType)
	{
		forbidTouchType.Add(touchType);
	}

	public static void RemoveForbidTouchType(ScreenTouchType touchType)
	{
		forbidTouchType.Remove(touchType);
	}

	public static void UnForbidTouchType()
	{
		forbidTouchType.Clear();
	}

	public static bool IsFingerOverUIElement(int fingerIndex)
	{
		Finger finger = instance.center.GetFinger(fingerIndex);
		if (finger != null)
		{
			return instance.center.IsScreenPositionOverUI(finger.position);
		}
		return false;
	}

	public static bool IsScreenPositionOverUI(Vector2 position)
	{
		return instance.center.IsScreenPositionOverUI(position);
	}

	public static GameObject GetCurrentPickedUIElement(int fingerIndex, bool isTwoFinger)
	{
		Finger finger = instance.center.GetFinger(fingerIndex);
		if (finger != null)
		{
			return instance.center.GetFirstUIElement(finger.position);
		}
		return null;
	}

	public static GameObject GetCurrentPickedObject(int fingerIndex, bool isTwoFinger)
	{
		Finger finger = instance.center.GetFinger(fingerIndex);
		if (finger != null)
		{
			return instance.center.GetPickedGameObject(finger);
		}
		return null;
	}

	public static int GetTouchCount()
	{
		return instance.center.GetFingerCount();
	}

	public static void SetEnabled(bool enable)
	{
		instance.enabled = enable;
	}

	public static bool GetEnabled()
	{
		return instance.enabled;
	}

	public static void SetEnableUIDetection(bool enable)
	{
		instance.center.allowUIDetection = enable;
	}

	public static bool GetEnableUIDetection()
	{
		return instance.center.allowUIDetection;
	}

	public static void Set3DPickableLayer(int mask)
	{
		instance.center.layer3DMask = mask;
	}

	public static int Get3DPickableLayer()
	{
		return instance.center.layer3DMask;
	}

	public static void SetStationaryTolerance(float tolerance)
	{
		instance.center.stationaryTolerance = tolerance;
	}

	public static float GetStationaryTolerance()
	{
		return instance.center.stationaryTolerance;
	}

	public static void SetLongTapTime(float time)
	{
		instance.center.longTapTime = time;
	}

	public static float GetlongTapTime()
	{
		return instance.center.longTapTime;
	}

	public static void SetDoubleClickTime(float time)
	{
		instance.center.doubleClickTime = time;
	}

	public static float GetDoubleTapTime()
	{
		return instance.center.doubleClickTime;
	}

	public static bool GetSecondeFingerSimulation()
	{
		return instance.center.enableSimulate;
	}

	public static void SetSecondFingerSimulation(bool value)
	{
		instance.center.enableSimulate = value;
	}

	public static int GetPointerId()
	{
		return instance.center.GetPointerEventDataPointerId();
	}
}
