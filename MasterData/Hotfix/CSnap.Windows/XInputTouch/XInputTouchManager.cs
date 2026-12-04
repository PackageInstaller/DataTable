using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace XInputTouch;

[ExecuteInEditMode]
public class XInputTouchManager : MonoBehaviour
{
	private static XInputTouchManager instance;

	public static List<XTouchInfo> Touches = new List<XTouchInfo>(10);

	public static List<XTouchInfo> InactiveTouches = new List<XTouchInfo>(10);

	public static Action<XTouchInfo> OnTouchDown;

	public static Action<XTouchInfo> OnTouchSet;

	public static Action<XTouchInfo> OnTouchUp;

	public static Action<XTouchInfo> OnTouchTap;

	public static Action<XTouchInfo> OnTouchSwipe;

	public static Action<List<XTouchInfo>> OnGesture;

	public static Action<XTouchInfo> OnTouchExpired;

	[Tooltip("This allows you to set how many seconds are required between a touch down/up for a tap to be registered.")]
	public float TapThreshold = DefaultTapThreshold;

	public static float DefaultTapThreshold = 0.2f;

	[Tooltip("This allows you to set how many pixels of movement (relative to the ReferenceDpi) are required within the TapThreshold for a swipe to be triggered.")]
	public float SwipeThreshold = 100f;

	public const float DefaultSwipeThreshold = 100f;

	[Tooltip("This allows you to set the default DPI you want the input scaling to be based on.")]
	public int ReferenceDpi = 200;

	public const int DefaultReferenceDpi = 200;

	[Tooltip("This allows you to set which layers your GUI is on, so it can be ignored by each touch.")]
	public LayerMask GuiLayers = -5;

	[Tooltip("Should each touch record snapshots of their screen positions?")]
	public bool RecordTouches = true;

	[Tooltip("This allows you to set the amount of pixels a touch must move for another snapshot to be stored.")]
	public float RecordThreshold = 5f;

	[Tooltip("This allows you to set the maximum amount of seconds that can be recorded, 0 = unlimited.")]
	public float RecordLimit = 10f;

	[Tooltip("This allows you to simulate multi touch inputs on devices that don't support them (e.g. desktop).")]
	public bool SimulateMultiTouches = true;

	[Tooltip("This allows you to set which key is required to simulate multi key twisting.")]
	public KeyCode PinchTwistKey = KeyCode.LeftControl;

	[Tooltip("This allows you to set which key is required to change the pivot point of the pinch twist gesture.")]
	public KeyCode MovePivotKey = KeyCode.LeftAlt;

	[Tooltip("This allows you to set which key is required to simulate multi key dragging.")]
	public KeyCode MultiDragKey = KeyCode.LeftAlt;

	[Tooltip("This allows you to set which texture will be used to show the simulated Touches.")]
	public Texture2D TouchTexture;

	private static int highestMouseButton = 7;

	private static Vector2 pivot = new Vector2(0.5f, 0.5f);

	private static List<RaycastResult> tempRaycastResults = new List<RaycastResult>(10);

	private static List<XTouchInfo> filteredTouches = new List<XTouchInfo>(10);

	private static PointerEventData tempPointerEventData;

	private static EventSystem tempEventSystem;

	public static float CurrentTapThreshold
	{
		get
		{
			if (!(Instance != null))
			{
				return DefaultTapThreshold;
			}
			return Instance.TapThreshold;
		}
	}

	public static float CurrentSwipeThreshold
	{
		get
		{
			if (!(Instance != null))
			{
				return 100f;
			}
			return Instance.SwipeThreshold;
		}
	}

	public static int CurrentReferenceDpi
	{
		get
		{
			if (!(Instance != null))
			{
				return 200;
			}
			return Instance.ReferenceDpi;
		}
	}

	public static LayerMask CurrentGuiLayers
	{
		get
		{
			if (!(Instance != null))
			{
				return -5;
			}
			return Instance.GuiLayers;
		}
	}

	public static XInputTouchManager Instance => instance;

	public static float ScalingFactor
	{
		get
		{
			float dpi = Screen.dpi;
			if (dpi <= 0f)
			{
				return 1f;
			}
			return (float)CurrentReferenceDpi / dpi;
		}
	}

	public static bool AnyMouseButtonSet
	{
		get
		{
			for (int i = 0; i < highestMouseButton; i++)
			{
				if (Input.GetMouseButton(i))
				{
					return true;
				}
			}
			return false;
		}
	}

	public static bool GuiInUse
	{
		get
		{
			if (GUIUtility.hotControl > 0)
			{
				return true;
			}
			for (int num = Touches.Count - 1; num >= 0; num--)
			{
				if (Touches.get_Item(num).StartedOverGui)
				{
					return true;
				}
			}
			return false;
		}
	}

	public static Camera GetCamera(Camera currentCamera, GameObject gameObject = null)
	{
		if (currentCamera == null)
		{
			if (gameObject != null)
			{
				currentCamera = gameObject.GetComponent<Camera>();
			}
			if (currentCamera == null)
			{
				currentCamera = Camera.main;
			}
		}
		return currentCamera;
	}

	public static float GetDampenFactor(float dampening, float deltaTime)
	{
		if (dampening < 0f)
		{
			return 1f;
		}
		if (!Application.isPlaying)
		{
			return 1f;
		}
		return 1f - Mathf.Exp((0f - dampening) * deltaTime);
	}

	public static bool PointOverGui(Vector2 screenPosition)
	{
		return RaycastGui(screenPosition).Count > 0;
	}

	public static List<RaycastResult> RaycastGui(Vector2 screenPosition)
	{
		return RaycastGui(screenPosition, CurrentGuiLayers);
	}

	public static List<RaycastResult> RaycastGui(Vector2 screenPosition, LayerMask layerMask)
	{
		tempRaycastResults.Clear();
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			if (current != tempEventSystem)
			{
				tempEventSystem = current;
				if (tempPointerEventData == null)
				{
					tempPointerEventData = new PointerEventData(tempEventSystem);
				}
				else
				{
					tempPointerEventData.Reset();
				}
			}
			tempPointerEventData.position = screenPosition;
			current.RaycastAll(tempPointerEventData, tempRaycastResults);
			if (tempRaycastResults.Count > 0)
			{
				for (int num = tempRaycastResults.Count - 1; num >= 0; num--)
				{
					if (((1 << tempRaycastResults.get_Item(num).gameObject.layer) & (int)layerMask) == 0)
					{
						tempRaycastResults.RemoveAt(num);
					}
				}
			}
		}
		return tempRaycastResults;
	}

	public static List<XTouchInfo> GetTouches(bool ignoreIfStartedOverGui, bool ignoreIfOverGui, int requiredTouchCount = 0)
	{
		filteredTouches.Clear();
		for (int i = 0; i < Touches.Count; i++)
		{
			XTouchInfo xTouchInfo = Touches.get_Item(i);
			if ((!ignoreIfStartedOverGui || !xTouchInfo.StartedOverGui) && (!ignoreIfOverGui || !xTouchInfo.IsOverGui))
			{
				filteredTouches.Add(xTouchInfo);
			}
		}
		if (requiredTouchCount > 0 && filteredTouches.Count != requiredTouchCount)
		{
			filteredTouches.Clear();
			return filteredTouches;
		}
		return filteredTouches;
	}

	protected void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	protected virtual void Update()
	{
		if (Instance != null)
		{
			BeginTouches();
			PollTouches();
			EndTouches();
			UpdateEvents();
		}
	}

	private void BeginTouches()
	{
		for (int num = InactiveTouches.Count - 1; num >= 0; num--)
		{
			XTouchInfo xTouchInfo = InactiveTouches.get_Item(num);
			xTouchInfo.Age += Time.unscaledDeltaTime;
			if (!xTouchInfo.Expired && xTouchInfo.Age > TapThreshold)
			{
				xTouchInfo.Expired = true;
				if (OnTouchExpired != null)
				{
					OnTouchExpired(xTouchInfo);
				}
			}
		}
		for (int num2 = Touches.Count - 1; num2 >= 0; num2--)
		{
			XTouchInfo xTouchInfo2 = Touches.get_Item(num2);
			if (xTouchInfo2.Up)
			{
				Touches.RemoveAt(num2);
				InactiveTouches.Add(xTouchInfo2);
				xTouchInfo2.Age = 0f;
				xTouchInfo2.ClearSnapshots();
			}
			else
			{
				xTouchInfo2.LastSet = xTouchInfo2.Set;
				xTouchInfo2.LastPressure = xTouchInfo2.Pressure;
				xTouchInfo2.LastScreenPosition = xTouchInfo2.ScreenPosition;
				xTouchInfo2.Set = false;
				xTouchInfo2.Tap = false;
				xTouchInfo2.Swipe = false;
			}
		}
	}

	private void EndTouches()
	{
		for (int num = Touches.Count - 1; num >= 0; num--)
		{
			XTouchInfo xTouchInfo = Touches.get_Item(num);
			if (xTouchInfo.Up)
			{
				if (xTouchInfo.Age <= TapThreshold)
				{
					if (xTouchInfo.SwipeScreenDelta.magnitude * ScalingFactor < SwipeThreshold)
					{
						xTouchInfo.Tap = true;
						xTouchInfo.TapCount++;
					}
					else
					{
						xTouchInfo.TapCount = 0;
						xTouchInfo.Swipe = true;
					}
				}
				else
				{
					xTouchInfo.TapCount = 0;
				}
			}
			else if (!xTouchInfo.Down)
			{
				xTouchInfo.Age += Time.unscaledDeltaTime;
			}
		}
	}

	private void PollTouches()
	{
		if (Input.touchCount > 0)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
				{
					float pressure = touch.pressure;
					AddTouch(touch.fingerId, touch.position, pressure);
				}
			}
		}
		else
		{
			if (!AnyMouseButtonSet)
			{
				return;
			}
			Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
			Vector2 vector = Input.mousePosition;
			if (!rect.Contains(vector))
			{
				return;
			}
			AddTouch(-1, vector, 1f);
			if (SimulateMultiTouches)
			{
				if (Input.GetKey(MovePivotKey))
				{
					pivot.x = vector.x / (float)Screen.width;
					pivot.y = vector.y / (float)Screen.height;
				}
				if (Input.GetKey(PinchTwistKey))
				{
					Vector2 vector2 = new Vector2((float)Screen.width * pivot.x, (float)Screen.height * pivot.y);
					AddTouch(-2, vector2 - (vector - vector2), 1f);
				}
				else if (Input.GetKey(MultiDragKey))
				{
					AddTouch(-2, vector, 1f);
				}
			}
		}
	}

	private void UpdateEvents()
	{
		int count = Touches.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			XTouchInfo xTouchInfo = Touches.get_Item(i);
			if (xTouchInfo.Tap && OnTouchTap != null)
			{
				OnTouchTap(xTouchInfo);
			}
			if (xTouchInfo.Swipe && OnTouchSwipe != null)
			{
				OnTouchSwipe(xTouchInfo);
			}
			if (xTouchInfo.Down && OnTouchDown != null)
			{
				OnTouchDown(xTouchInfo);
			}
			if (xTouchInfo.Set && OnTouchSet != null)
			{
				OnTouchSet(xTouchInfo);
			}
			if (xTouchInfo.Up && OnTouchUp != null)
			{
				OnTouchUp(xTouchInfo);
			}
		}
		if (OnGesture != null)
		{
			filteredTouches.Clear();
			filteredTouches.AddRange(Touches);
			OnGesture(filteredTouches);
		}
	}

	private void AddTouch(int index, Vector2 screenPosition, float pressure)
	{
		XTouchInfo xTouchInfo = FindTouch(index);
		if (xTouchInfo == null)
		{
			int num = FindInactiveTouchIndex(index);
			if (num >= 0)
			{
				xTouchInfo = InactiveTouches.get_Item(num);
				InactiveTouches.RemoveAt(num);
				if (xTouchInfo.Age > TapThreshold)
				{
					xTouchInfo.TapCount = 0;
				}
				xTouchInfo.Age = 0f;
				xTouchInfo.Set = false;
				xTouchInfo.LastSet = false;
				xTouchInfo.Tap = false;
				xTouchInfo.Swipe = false;
				xTouchInfo.Expired = false;
			}
			else
			{
				xTouchInfo = new XTouchInfo();
				xTouchInfo.Index = index;
			}
			xTouchInfo.StartScreenPosition = screenPosition;
			xTouchInfo.LastScreenPosition = screenPosition;
			xTouchInfo.LastPressure = pressure;
			xTouchInfo.StartedOverGui = PointOverGui(screenPosition);
			Touches.Add(xTouchInfo);
		}
		xTouchInfo.Set = true;
		xTouchInfo.ScreenPosition = screenPosition;
		xTouchInfo.Pressure = pressure;
		if (!RecordTouches)
		{
			return;
		}
		if (RecordLimit > 0f && xTouchInfo.SnapshotDuration > RecordLimit)
		{
			int lowerIndex = XInputSnapShot.GetLowerIndex(xTouchInfo.Snapshots, xTouchInfo.Age - RecordLimit);
			xTouchInfo.ClearSnapshots(lowerIndex);
		}
		if (RecordThreshold > 0f)
		{
			if (xTouchInfo.Snapshots.Count == 0 || xTouchInfo.LastSnapshotScreenDelta.magnitude >= RecordThreshold)
			{
				xTouchInfo.RecordSnapshot();
			}
		}
		else
		{
			xTouchInfo.RecordSnapshot();
		}
	}

	private XTouchInfo FindTouch(int index)
	{
		for (int num = Touches.Count - 1; num >= 0; num--)
		{
			XTouchInfo xTouchInfo = Touches.get_Item(num);
			if (xTouchInfo.Index == index)
			{
				return xTouchInfo;
			}
		}
		return null;
	}

	private int FindInactiveTouchIndex(int index)
	{
		for (int num = InactiveTouches.Count - 1; num >= 0; num--)
		{
			if (InactiveTouches.get_Item(num).Index == index)
			{
				return num;
			}
		}
		return -1;
	}
}
