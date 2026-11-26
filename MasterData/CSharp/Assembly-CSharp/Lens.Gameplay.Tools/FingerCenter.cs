using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Tools;

[Serializable]
public class FingerCenter
{
	public bool showRay;

	public float stationaryTolerance = 1f;

	public float longTapTime = 1f;

	public float minPinchLength;

	public float doubleClickTime = 0.5f;

	public List<ScreenTouchCamera> touchCameras = new List<ScreenTouchCamera>();

	public LayerMask layer3DMask;

	public bool allowUIDetection = true;

	public EGesturePriority gesturePriority;

	public bool enableSimulate;

	public KeyCode secondFingerKey = KeyCode.LeftAlt;

	private Finger[] m_fingers = new Finger[20];

	private TwoFinger m_twoFinger = new TwoFinger();

	private List<RaycastResult> m_uiRaycastResultCache = new List<RaycastResult>();

	private PointerEventData m_uiPointerEventData;

	private EventSystem m_uiEventSystem;

	private Action<Gesture> m_createGestureHandle;

	private InputAction m_controllerCameraZoom;

	private const string ACTION_CAMERA_ZOOM = "GamepadUI/MainInput_CameraZoom";

	private Gesture m_tempGesture = new Gesture();

	private float[] m_clickTime = new float[2];

	private int[] m_clickCount = new int[2];

	private Vector3[] m_clickPos = new Vector3[2]
	{
		Vector3.zero,
		Vector3.zero
	};

	private int m_simulateCnt;

	public bool IsControllerCameraZoomPerformed
	{
		get
		{
			if (InputManager.IsEnableGamePad && m_controllerCameraZoom != null)
			{
				return m_controllerCameraZoom.ReadValue<Vector2>().y != 0f;
			}
			return false;
		}
	}

	public FingerCenter(Action<Gesture> createGestureHandle)
	{
		m_createGestureHandle = createGestureHandle;
	}

	public void InitializeCamera()
	{
		if (touchCameras.FindIndex((ScreenTouchCamera c) => c.camera == Camera.main) < 0)
		{
			touchCameras.Add(new ScreenTouchCamera(Camera.main, gui: false));
		}
		m_controllerCameraZoom = InputManager.GetAction("GamepadUI/MainInput_CameraZoom");
	}

	public void RefreshAllFingers()
	{
		int allFingersNoAlloc = GetAllFingersNoAlloc(m_fingers);
		for (int i = 0; i < allFingersNoAlloc; i++)
		{
			Finger finger = m_fingers[i];
			if (finger.phase == EPhaseType.Began)
			{
				RefreshFingerGo(finger);
			}
		}
		Finger result = null;
		Finger result2 = null;
		if (allFingersNoAlloc >= 2)
		{
			if (m_twoFinger.gesture == EGestureType.None)
			{
				for (int j = 0; j < allFingersNoAlloc; j++)
				{
					for (int k = j + 1; k < allFingersNoAlloc; k++)
					{
						Finger f = m_fingers[j];
						Finger f2 = m_fingers[k];
						if (CheckIsTwoFinger(f, f2, ref result, ref result2))
						{
							goto end_IL_0090;
						}
					}
					continue;
					end_IL_0090:
					break;
				}
			}
			else
			{
				for (int l = 0; l < allFingersNoAlloc; l++)
				{
					Finger finger2 = m_fingers[l];
					if (finger2.fingerId == m_twoFinger.finger1)
					{
						result = finger2;
					}
					else if (finger2.fingerId == m_twoFinger.finger2)
					{
						result2 = finger2;
					}
				}
			}
		}
		if (result != null && result2 != null)
		{
			RefreshTwoFinger(result, result2);
		}
		else if (m_twoFinger.gesture != EGestureType.None)
		{
			m_twoFinger.phase = EPhaseType.Ended;
			RefreshTwoFinger();
			m_twoFinger.Reset();
		}
		for (int m = 0; m < m_fingers.Length; m++)
		{
			Finger finger3 = m_fingers[m];
			if (finger3 != null && (m_twoFinger.gesture != EGestureType.Pinch || (finger3 != result && finger3 != result2)))
			{
				if (m > allFingersNoAlloc - 1)
				{
					finger3.phase = EPhaseType.Ended;
				}
				RefreshOneFinger(finger3);
				if (finger3.phase == EPhaseType.Ended)
				{
					m_fingers[m] = null;
				}
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	private bool CheckIsTwoFinger(Finger f1, Finger f2, ref Finger result1, ref Finger result2)
	{
		if ((!f1.isOverUI && !f2.isOverUI) || f1.go == f2.go)
		{
			result1 = f1;
			result2 = f2;
			return true;
		}
		return false;
	}

	public int GetFingerCount()
	{
		if (IsRealFinger())
		{
			return GetFingerCount_Real();
		}
		return GetFingerCount_Simulate();
	}

	private int GetAllFingersNoAlloc(Finger[] fingers)
	{
		if (IsRealFinger())
		{
			return GetAllFingersNoAlloc_Real(fingers);
		}
		return GetAllFingersNoAlloc_Simulate(fingers);
	}

	public bool IsRealFinger()
	{
		if (InputManager.IsEnableGamePad)
		{
			return false;
		}
		if (ScreenTouch.IsCloudTouchMode)
		{
			return Input.touchCount > 0;
		}
		return false;
	}

	public Finger GetFinger(int fingerIndex)
	{
		for (int i = 0; i < m_fingers.Length; i++)
		{
			Finger finger = m_fingers[i];
			if (finger != null && finger.fingerId == fingerIndex)
			{
				return finger;
			}
		}
		return null;
	}

	public void ResetFingers(int index = 0)
	{
		ResetFingers(m_fingers, index);
	}

	private void ResetFingers(Finger[] fingers, int index = 0)
	{
		if (index < 0)
		{
			index = 0;
		}
		for (int i = index; i < fingers.Length; i++)
		{
			fingers[i] = null;
		}
	}

	private void RefreshFingerGo(Finger finger)
	{
		finger.isOverUI = false;
		if (allowUIDetection)
		{
			finger.isOverUI = IsScreenPositionOverUI(finger.position);
			finger.go = GetFirstUIElementFromCache();
		}
		if (finger.go == null)
		{
			finger.go = GetPickedGameObject(finger);
		}
	}

	private bool FingerInTolerance(Finger finger)
	{
		return FingerInTolerance(finger.position, finger.startPosition);
	}

	private bool FingerInTolerance(Vector3 pos1, Vector3 pos2)
	{
		return (pos1 - pos2).sqrMagnitude <= stationaryTolerance * stationaryTolerance;
	}

	public GameObject GetPickedGameObject(Finger finger)
	{
		if (touchCameras.Count > 0)
		{
			for (int i = 0; i < touchCameras.Count; i++)
			{
				ScreenTouchCamera screenTouchCamera = touchCameras.get_Item(i);
				if (screenTouchCamera.camera != null && screenTouchCamera.camera.enabled)
				{
					return GetGameObjectAt(finger.position, screenTouchCamera.camera, screenTouchCamera.isUI);
				}
			}
		}
		else
		{
			Debug.LogWarning("No camera is assigned to EasyTouch");
		}
		return null;
	}

	private GameObject GetGameObjectAt(Vector2 position, Camera cam, bool isGuiCam)
	{
		Ray ray = cam.ScreenPointToRay(position);
		LayerMask layerMask = layer3DMask;
		if (showRay)
		{
			Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red);
		}
		if (Physics.Raycast(ray, out var hitInfo, float.MaxValue, layerMask))
		{
			return hitInfo.collider.gameObject;
		}
		return null;
	}

	public bool IsScreenPositionOverUI(Vector2 position)
	{
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			if (m_uiPointerEventData == null || m_uiEventSystem != current)
			{
				m_uiEventSystem = current;
				m_uiPointerEventData = new PointerEventData(m_uiEventSystem);
			}
			else
			{
				m_uiPointerEventData.Reset();
			}
			m_uiPointerEventData.position = position;
			m_uiRaycastResultCache.Clear();
			m_uiEventSystem.RaycastAll(m_uiPointerEventData, m_uiRaycastResultCache);
			return m_uiRaycastResultCache.Count > 0;
		}
		return false;
	}

	public GameObject GetFirstUIElementFromCache()
	{
		if (m_uiRaycastResultCache.Count > 0)
		{
			return m_uiRaycastResultCache.get_Item(0).gameObject;
		}
		return null;
	}

	public GameObject GetFirstUIElement(Vector2 position)
	{
		if (IsScreenPositionOverUI(position))
		{
			return GetFirstUIElementFromCache();
		}
		return null;
	}

	public GameObject GetFirstUIElement(Vector2 position, out bool isOverScrollView)
	{
		isOverScrollView = false;
		if (!IsScreenPositionOverUI(position))
		{
			return null;
		}
		for (int i = 0; i < m_uiRaycastResultCache.Count; i++)
		{
			if (ExecuteEvents.GetEventHandler<IScrollHandler>(m_uiRaycastResultCache.get_Item(i).gameObject) != null)
			{
				isOverScrollView = true;
				break;
			}
		}
		return GetFirstUIElementFromCache();
	}

	public int GetPointerEventDataPointerId()
	{
		if (m_uiPointerEventData != null)
		{
			return m_uiPointerEventData.pointerId;
		}
		return 0;
	}

	private void CreateGesture(ETouchEvent message, Finger finger)
	{
		m_tempGesture = finger.GetGesture(m_tempGesture);
		m_tempGesture.eventType = message;
		m_createGestureHandle(m_tempGesture);
	}

	public void RefreshOneFinger(Finger finger)
	{
		if (finger.phase == EPhaseType.Began)
		{
			OnePhase_Start(finger);
		}
		else if (finger.phase != EPhaseType.Ended)
		{
			OnePhase_In(finger);
		}
		else
		{
			OnePhase_End(finger);
		}
	}

	private void OnePhase_Start(Finger finger)
	{
		finger.gesture = EGestureType.Touch;
		finger.safeLongTapStarted = false;
		finger.safeLongTapExceeded = false;
		CreateGesture(ETouchEvent.On_Touch, finger);
	}

	private void OnePhase_In(Finger finger)
	{
		if (finger.phase == EPhaseType.Stationary && finger.actionTime >= longTapTime && finger.gesture == EGestureType.Touch)
		{
			finger.gesture = EGestureType.LongTap;
			CreateGesture(ETouchEvent.On_LongTapStart, finger);
		}
		if (finger.phase == EPhaseType.Moved)
		{
			CheckStayEnd(finger);
			if (finger.gesture == EGestureType.LongTap)
			{
				finger.gesture = EGestureType.Touch;
			}
			else if (finger.gesture == EGestureType.Touch)
			{
				finger.gesture = EGestureType.Drag;
				CreateGesture(ETouchEvent.On_DragStart, finger);
			}
		}
		ETouchEvent eTouchEvent = ETouchEvent.None;
		switch (finger.gesture)
		{
		case EGestureType.LongTap:
			eTouchEvent = ETouchEvent.On_LongTap;
			break;
		case EGestureType.Drag:
			eTouchEvent = ETouchEvent.On_Drag;
			break;
		}
		if (eTouchEvent != ETouchEvent.None)
		{
			CreateGesture(eTouchEvent, finger);
		}
		UpdateSafeLongTap(finger);
	}

	private void OnePhase_End(Finger finger)
	{
		CheckStayEnd(finger);
		switch (finger.gesture)
		{
		case EGestureType.Touch:
			CreateGesture(ETouchEvent.On_Click, finger);
			if (finger.clickCount >= 2)
			{
				CreateGesture(ETouchEvent.On_DoubleClick, finger);
			}
			break;
		case EGestureType.LongTap:
			CreateGesture(ETouchEvent.On_LongTapEnd, finger);
			break;
		case EGestureType.Drag:
			CreateGesture(ETouchEvent.On_DragEnd, finger);
			break;
		}
		CreateGesture(ETouchEvent.On_TouchEnd, finger);
		FinishSafeLongTap(finger);
	}

	private void UpdateSafeLongTap(Finger finger)
	{
		if (finger.safeLongTapExceeded)
		{
			return;
		}
		if ((finger.position - finger.startPosition).magnitude > ScreenTouch.DeadZoneLongTouch)
		{
			finger.safeLongTapExceeded = true;
			FinishSafeLongTap(finger);
		}
		else if (!(finger.actionTime < longTapTime))
		{
			if (!finger.safeLongTapStarted)
			{
				finger.safeLongTapStarted = true;
				CreateGesture(ETouchEvent.On_SafeLongTapStart, finger);
			}
			CreateGesture(ETouchEvent.On_SafeLongTap, finger);
		}
	}

	private void FinishSafeLongTap(Finger finger)
	{
		if (finger.safeLongTapStarted)
		{
			finger.safeLongTapStarted = false;
			CreateGesture(ETouchEvent.On_SafeLongTapEnd, finger);
		}
	}

	private void CheckStayEnd(Finger finger)
	{
		if (!finger.stayEnd)
		{
			finger.stayEnd = true;
			CreateGesture(ETouchEvent.On_StayEnd, finger);
		}
	}

	private int GetFingerCount_Real()
	{
		return Input.touchCount;
	}

	private int GetAllFingersNoAlloc_Real(Finger[] fingers)
	{
		int num = Mathf.Min(GetFingerCount_Real(), fingers.Length);
		for (int i = 0; i < num; i++)
		{
			Touch touch = Input.GetTouch(i);
			Finger finger = SwapFingerByFingerId(fingers, touch.fingerId, i);
			if (finger == null)
			{
				finger = new Finger();
				finger.fingerId = touch.fingerId;
				finger.gesture = EGestureType.None;
				finger.phase = EPhaseType.Began;
				finger.radius = touch.radius;
				fingers[i] = finger;
			}
			else
			{
				switch (touch.phase)
				{
				case UnityEngine.TouchPhase.Began:
					finger.phase = EPhaseType.Began;
					break;
				case UnityEngine.TouchPhase.Stationary:
					finger.phase = EPhaseType.Stationary;
					break;
				case UnityEngine.TouchPhase.Moved:
					finger.phase = EPhaseType.Moved;
					break;
				case UnityEngine.TouchPhase.Ended:
				case UnityEngine.TouchPhase.Canceled:
					finger.phase = EPhaseType.Ended;
					break;
				}
			}
			finger.UpdatePosition(touch.position);
			finger.UpdataActionTime(Time.realtimeSinceStartup);
			finger.clickCount = touch.tapCount;
		}
		ResetFingers(fingers, num);
		return num;
	}

	private Finger SwapFingerByFingerId(Finger[] fingers, int fingerId, int index)
	{
		for (int i = index; i < fingers.Length; i++)
		{
			Finger finger = fingers[i];
			if (finger != null && finger.fingerId == fingerId)
			{
				fingers[i] = fingers[index];
				fingers[index] = finger;
				return finger;
			}
		}
		if (fingers[index] != null)
		{
			for (int num = fingers.Length - 1; num > index; num--)
			{
				fingers[num] = fingers[num - 1];
			}
			fingers[index] = null;
		}
		return null;
	}

	private int GetFingerCount_Simulate()
	{
		int result = 0;
		if (Input.mouseScrollDelta.y != 0f)
		{
			result = 2;
		}
		else if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
		{
			result = 1;
			if (enableSimulate && (Input.GetKey(secondFingerKey) || Input.GetKeyUp(secondFingerKey)))
			{
				result = 2;
			}
		}
		else if (IsControllerCameraZoomPerformed)
		{
			result = 2;
		}
		return result;
	}

	private int GetAllFingersNoAlloc_Simulate(Finger[] fingers)
	{
		int num = GetFingerCount_Simulate();
		for (int i = 0; i < num; i++)
		{
			fingers[i] = GetMouseFinger(i, fingers[i]);
		}
		if (IsControllerCameraZoomPerformed)
		{
			for (int j = 0; j < num; j++)
			{
				fingers[j] = GetControllerFinger(j, fingers[j]);
			}
		}
		if (m_simulateCnt > 0)
		{
			num = m_simulateCnt;
			m_simulateCnt = 0;
		}
		return num;
	}

	private Finger GetMouseFinger(int fingerIndex, Finger finger)
	{
		if (finger == null)
		{
			finger = new Finger();
		}
		finger.fingerId = fingerIndex;
		Vector2 pos = ((fingerIndex != 1 || finger.gesture == EGestureType.None) ? ((Vector2)Input.mousePosition) : finger.startPosition);
		if (IsMouseFingerIn(fingerIndex))
		{
			if (finger.gesture == EGestureType.None)
			{
				finger.phase = EPhaseType.Began;
			}
			else if (finger.deltaPosition.sqrMagnitude < 1f)
			{
				finger.phase = EPhaseType.Stationary;
			}
			else
			{
				finger.phase = EPhaseType.Moved;
			}
		}
		else
		{
			finger.phase = EPhaseType.Ended;
		}
		finger.UpdatePosition(pos);
		finger.UpdataActionTime(Time.realtimeSinceStartup);
		if (finger.phase == EPhaseType.Began)
		{
			if (finger.startActionTime - m_clickTime[fingerIndex] < doubleClickTime && FingerInTolerance(finger.startPosition, m_clickPos[fingerIndex]))
			{
				m_clickCount[fingerIndex]++;
			}
			else
			{
				m_clickCount[fingerIndex] = 1;
			}
			finger.clickCount = m_clickCount[fingerIndex];
			m_clickTime[fingerIndex] = finger.startActionTime;
			m_clickPos[fingerIndex] = finger.startPosition;
		}
		return finger;
	}

	private bool IsMouseFingerStart(int fingerIndex)
	{
		if (!IsMouseScrollDelta())
		{
			if (fingerIndex != 0)
			{
				return Input.GetKeyDown(secondFingerKey);
			}
			return Input.GetMouseButtonDown(0);
		}
		return true;
	}

	private bool IsMouseFingerIn(int fingerIndex)
	{
		if (!IsMouseScrollDelta())
		{
			if (fingerIndex != 0)
			{
				return Input.GetKey(secondFingerKey);
			}
			return Input.GetMouseButton(0);
		}
		return true;
	}

	private bool IsMouseFingerEnd(int fingerIndex)
	{
		if (!IsMouseScrollDelta())
		{
			if (fingerIndex != 0)
			{
				return Input.GetKeyUp(secondFingerKey);
			}
			return Input.GetMouseButtonUp(0);
		}
		return false;
	}

	private bool IsMouseScrollDelta()
	{
		if (Input.mouseScrollDelta.y != 0f && Input.mousePosition.x <= (float)Screen.width && Input.mousePosition.y <= (float)Screen.height && Input.mousePosition.y >= 0f)
		{
			return Input.mousePosition.x >= 0f;
		}
		return false;
	}

	public void SimulateFingerTouch(Vector2 pos)
	{
		Finger finger = m_fingers[0];
		if (finger == null)
		{
			finger = new Finger();
		}
		finger.fingerId = 0;
		finger.phase = EPhaseType.Began;
		finger.UpdatePosition(pos);
		finger.UpdataActionTime(Time.realtimeSinceStartup);
		if (finger.startActionTime - m_clickTime[0] < doubleClickTime && FingerInTolerance(finger.startPosition, m_clickPos[0]))
		{
			m_clickCount[0]++;
		}
		else
		{
			m_clickCount[0] = 1;
		}
		finger.clickCount = m_clickCount[0];
		m_clickTime[0] = finger.startActionTime;
		m_clickPos[0] = finger.startPosition;
		m_fingers[0] = finger;
		m_simulateCnt = 1;
	}

	private Finger GetControllerFinger(int fingerIndex, Finger finger)
	{
		if (finger == null)
		{
			finger = new Finger();
		}
		finger.fingerId = fingerIndex;
		Vector2 pos = new Vector2(0f, 0f);
		if (m_controllerCameraZoom.ReadValue<Vector2>().magnitude > 0f)
		{
			if (finger.gesture == EGestureType.None)
			{
				finger.phase = EPhaseType.Began;
			}
			else if ((double)finger.deltaPosition.sqrMagnitude < 0.2)
			{
				finger.phase = EPhaseType.Stationary;
			}
			else
			{
				finger.phase = EPhaseType.Moved;
			}
		}
		else
		{
			finger.phase = EPhaseType.Ended;
		}
		finger.UpdatePosition(pos);
		finger.UpdataActionTime(Time.realtimeSinceStartup);
		if (finger.phase == EPhaseType.Began)
		{
			if (finger.startActionTime - m_clickTime[fingerIndex] < doubleClickTime && FingerInTolerance(finger.startPosition, m_clickPos[fingerIndex]))
			{
				m_clickCount[fingerIndex]++;
			}
			else
			{
				m_clickCount[fingerIndex] = 1;
			}
			finger.clickCount = m_clickCount[fingerIndex];
			m_clickTime[fingerIndex] = finger.startActionTime;
			m_clickPos[fingerIndex] = finger.startPosition;
		}
		return finger;
	}

	private void RefreshTwoFinger(Finger finger1, Finger finger2)
	{
		m_twoFinger.finger1 = finger1.fingerId;
		m_twoFinger.finger2 = finger2.fingerId;
		m_twoFinger.fingerId = -1;
		m_twoFinger.go = finger1.go;
		m_twoFinger.isOverUI = finger1.isOverUI;
		if (finger1.phase == EPhaseType.Ended || finger2.phase == EPhaseType.Ended)
		{
			m_twoFinger.phase = EPhaseType.Ended;
		}
		else if (m_twoFinger.gesture == EGestureType.None)
		{
			m_twoFinger.phase = EPhaseType.Began;
		}
		else if (finger1.phase == EPhaseType.Moved || finger2.phase == EPhaseType.Moved)
		{
			m_twoFinger.phase = EPhaseType.Moved;
		}
		else
		{
			m_twoFinger.phase = EPhaseType.Stationary;
		}
		Vector2 pos = (finger1.position + finger2.position) / 2f;
		m_twoFinger.UpdatePosition(pos);
		m_twoFinger.UpdataActionTime(Time.realtimeSinceStartup);
		float distance = Vector2.Distance(finger1.position, finger2.position);
		m_twoFinger.UpdataDistance(distance);
		RefreshTwoFinger();
	}

	private void RefreshTwoFinger()
	{
		if (m_twoFinger.phase == EPhaseType.Began)
		{
			TwoPhase_Start();
		}
		if (m_twoFinger.phase != EPhaseType.Ended)
		{
			TwoPhase_In();
		}
		else
		{
			TwoPhase_End();
		}
	}

	public void ShotdownTwoFinger()
	{
	}

	private void TwoPhase_Start()
	{
		m_twoFinger.gesture = EGestureType.Touch;
	}

	private void TwoPhase_In()
	{
		if (Input.mouseScrollDelta.y != 0f)
		{
			m_twoFinger.phase = EPhaseType.Moved;
			m_twoFinger.UpdataDeltaDistance(Input.mouseScrollDelta.y * 0.2f);
		}
		else if (InputManager.IsEnableGamePad)
		{
			float num = m_controllerCameraZoom?.ReadValue<Vector2>().y ?? 0f;
			if (num != 0f)
			{
				m_twoFinger.phase = EPhaseType.Moved;
				m_twoFinger.UpdataDeltaDistance(num * 0.2f);
			}
		}
		if (m_twoFinger.phase == EPhaseType.Moved && Mathf.Abs(m_twoFinger.deltaDistance) >= minPinchLength)
		{
			if (m_twoFinger.gesture != EGestureType.Pinch)
			{
				m_twoFinger.gesture = EGestureType.Pinch;
				CreateGesture(ETouchEvent.On_PinchStart, m_twoFinger);
			}
			CreateGesture(ETouchEvent.On_Pinch, m_twoFinger);
		}
	}

	private void TwoPhase_End()
	{
		if (m_twoFinger.gesture == EGestureType.Pinch)
		{
			CreateGesture(ETouchEvent.On_PinchEnd, m_twoFinger);
		}
	}
}
