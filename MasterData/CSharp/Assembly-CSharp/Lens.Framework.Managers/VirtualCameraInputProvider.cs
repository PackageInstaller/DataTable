using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cinemachine;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Users;

namespace Lens.Framework.Managers;

public class VirtualCameraInputProvider : MonoBehaviour, AxisState.IInputAxisProvider
{
	[Tooltip("Leave this at -1 for single-player games.  For multi-player games, set this to be the player index, and the actions will be read from that player's controls")]
	public int PlayerIndex = -1;

	[Tooltip("Vector2 action for XY movement (Action Name/Id)")]
	public string XYAxisName;

	[Tooltip("Float action for Z movement (Action Name/Id)")]
	public string ZAxisName;

	public bool ForceTouch;

	public static bool GmForceTouchMode = false;

	private static int s_touchSimulationUserCount;

	private static readonly HashSet<RectTransform> m_cameraRotateAreas = new HashSet<RectTransform>();

	public float TouchDeltaScale = 0.2f;

	private bool m_UsingTouch;

	private bool m_UsingTouchSimulation;

	public bool m_CameraEnabled;

	private int m_AppropriateFingerIndex = -1;

	private Vector2 m_AppropriateFingerPos = Vector2.zero;

	private Vector2 m_AppropriateFingerDelta = Vector2.zero;

	private bool m_isPinching;

	private bool _isMouseCameraDrag;

	private List<RaycastResult> m_TempRaycastResults = new List<RaycastResult>();

	private ICinemachineCamera m_camera;

	private InputAction m_CachedXYAction;

	private string m_CachedXYAxisName;

	public bool CinemachineOpt;

	private InputAction m_CachedControllerZoomAction;

	private const string ACTION_CAMERA_ZOOM = "GamepadUI/MainInput_CameraZoom";

	private const int NUM_AXES = 3;

	private InputAction[] m_cachedActions;

	private bool m_HasAppropriateFinger => m_AppropriateFingerIndex >= 0;

	public Vector2 LastAxisValue { get; private set; }

	private ICinemachineCamera VirtualCamera
	{
		get
		{
			if (m_camera == null)
			{
				m_camera = GetComponent<ICinemachineCamera>();
			}
			return m_camera;
		}
	}

	public float MyGetAxisValue(int axis)
	{
		float result = 0f;
		float num = 0f;
		InputAction inputAction = null;
		inputAction = ((!CinemachineOpt) ? ResolveForPlayer(axis, (axis == 2) ? ZAxisName : XYAxisName) : ResolveXYAction((axis == 2) ? ZAxisName : XYAxisName));
		if (inputAction != null)
		{
			switch (axis)
			{
			case 0:
			case 1:
				if (InputManager.IsEnableGamePad)
				{
					if (Mathf.Abs(GetControllerZoomAction()?.ReadValue<Vector2>().y ?? 0f) < CameraManager.globalConfig.CAMERA_ZOOM_CONTROLLER_THRESHOLD)
					{
						num = inputAction.ReadValue<Vector2>().get_Item(axis);
						if ((axis == 0 && CameraManager.PadCameraHorizontalFlip) || (axis == 1 && CameraManager.PadCameraVerticalFlip))
						{
							num *= -1f;
						}
						num = CameraManager.globalConfig.ConvertToGamepadAxisBaseValue(num);
						result = num * CameraManager.globalConfig.BaseSensitivity;
					}
				}
				else if (m_UsingTouch)
				{
					if (m_HasAppropriateFinger)
					{
						float num2 = m_AppropriateFingerDelta.get_Item(axis);
						m_AppropriateFingerDelta.set_Item(axis, 0f);
						num = num2;
						result = num * CameraManager.globalConfig.BaseSensitivity;
					}
					else if (IsMouseCameraDrag())
					{
						num = inputAction.ReadValue<Vector2>().get_Item(axis);
						result = num * CameraManager.globalConfig.BaseSensitivity;
					}
					else
					{
						num = 0f;
						result = 0f;
					}
				}
				else
				{
					num = inputAction.ReadValue<Vector2>().get_Item(axis);
					result = num * CameraManager.globalConfig.BaseSensitivity;
				}
				break;
			case 2:
				num = inputAction.ReadValue<float>();
				result = num * CameraManager.globalConfig.BaseSensitivity;
				break;
			}
			return result;
		}
		return 0f;
	}

	public virtual float GetAxisValue(int axis)
	{
		if (enabled && m_CameraEnabled)
		{
			if ((axis == 0 || axis == 1) && IsCameraRotateForbidden())
			{
				ResetTouchState();
				ResetCameraInputAxis();
				return 0f;
			}
			float num = MyGetAxisValue(axis);
			switch (axis)
			{
			case 0:
				LastAxisValue = new Vector2(num, LastAxisValue.y);
				break;
			case 1:
				LastAxisValue = new Vector2(LastAxisValue.x, num);
				break;
			}
			SingletonMono<CameraManager>.Instance.OnCameraAxisInput(VirtualCamera, axis, num);
			return num;
		}
		return 0f;
	}

	private bool IsCameraRotateForbidden()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return false;
		}
		return ((mainPlayer.GetEntity<PlayerEntity>()?.data.controllingEntity)?.GetEntity<AliveEntity>())?.data.controlProperty.HasControlElement(EControlElementType.FreezeRotate) ?? false;
	}

	private void ResetCameraInputAxis()
	{
		if (VirtualCamera is CinemachineVirtualCamera cinemachineVirtualCamera)
		{
			CinemachinePOV cinemachineComponent = cinemachineVirtualCamera.GetCinemachineComponent<CinemachinePOV>();
			if (!(cinemachineComponent == null))
			{
				cinemachineComponent.m_HorizontalAxis.Reset();
				cinemachineComponent.m_VerticalAxis.Reset();
			}
		}
	}

	private void OnFingerDown(UnityEngine.InputSystem.EnhancedTouch.Finger fingerData)
	{
		try
		{
			if (m_CameraEnabled && !m_HasAppropriateFinger)
			{
				UnityEngine.InputSystem.EnhancedTouch.Touch currentTouch = fingerData.currentTouch;
				bool flag = FixedIsPointerOverUIObject(currentTouch.startScreenPosition);
				bool flag2 = IsInCameraRotateArea();
				if (!flag | flag2)
				{
					m_AppropriateFingerIndex = fingerData.index;
					m_AppropriateFingerPos = currentTouch.screenPosition;
				}
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("OnFingerDown 回调有报错：{0}", InputManager.GetFullStackTrace(ex), ELogModule.Input);
		}
	}

	private void OnFingerMove(UnityEngine.InputSystem.EnhancedTouch.Finger fingerData)
	{
		try
		{
			if (m_CameraEnabled && m_HasAppropriateFinger && fingerData.index == m_AppropriateFingerIndex)
			{
				UnityEngine.InputSystem.EnhancedTouch.Touch currentTouch = fingerData.currentTouch;
				if (!m_isPinching)
				{
					m_AppropriateFingerDelta += (currentTouch.screenPosition - m_AppropriateFingerPos) * (1080f / (float)Screen.height * TouchDeltaScale);
				}
				m_AppropriateFingerPos = currentTouch.screenPosition;
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("OnFingerMove 回调有报错：{0}", InputManager.GetFullStackTrace(ex), ELogModule.Input);
		}
	}

	private void OnFingerUp(UnityEngine.InputSystem.EnhancedTouch.Finger fingerData)
	{
		try
		{
			if (m_CameraEnabled && m_HasAppropriateFinger && fingerData.index == m_AppropriateFingerIndex)
			{
				m_AppropriateFingerIndex = -1;
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("OnFingerUp 回调有报错：{0}", InputManager.GetFullStackTrace(ex), ELogModule.Input);
		}
	}

	private void OnPinchStart(Gesture gesture)
	{
		m_isPinching = true;
	}

	private void OnPinchEnd(Gesture gesture)
	{
		m_isPinching = false;
	}

	private bool FixedIsPointerOverUIObject(Vector2 pos)
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = pos;
		m_TempRaycastResults.Clear();
		EventSystem.current.RaycastAll(pointerEventData, m_TempRaycastResults);
		return m_TempRaycastResults.Count > 0;
	}

	private bool IsMouseCameraDrag()
	{
		if (!ScreenTouch.IsCloudTouchMode || UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count > 0)
		{
			_isMouseCameraDrag = false;
			return false;
		}
		Mouse current = Mouse.current;
		if (current == null)
		{
			_isMouseCameraDrag = false;
			return false;
		}
		if (current.leftButton.wasPressedThisFrame)
		{
			_isMouseCameraDrag = !FixedIsPointerOverUIObject(current.position.ReadValue());
		}
		else if (current.leftButton.wasReleasedThisFrame)
		{
			_isMouseCameraDrag = false;
		}
		return _isMouseCameraDrag;
	}

	private void ClearCachedActions()
	{
		m_CachedXYAction = null;
		m_CachedXYAxisName = null;
		m_CachedControllerZoomAction = null;
		m_cachedActions = null;
	}

	public static void ClearAllCachedActions()
	{
		VirtualCameraInputProvider[] array = UnityEngine.Object.FindObjectsOfType<VirtualCameraInputProvider>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ClearCachedActions();
		}
	}

	protected InputAction ResolveXYAction(string actionNameOrId)
	{
		if (string.IsNullOrEmpty(actionNameOrId))
		{
			return null;
		}
		if (m_CachedXYAction != null && m_CachedXYAxisName == actionNameOrId)
		{
			return m_CachedXYAction;
		}
		m_CachedXYAction = InputManager.GetAction(actionNameOrId);
		m_CachedXYAxisName = actionNameOrId;
		return m_CachedXYAction;
	}

	protected InputAction GetControllerZoomAction()
	{
		if (m_CachedControllerZoomAction != null)
		{
			return m_CachedControllerZoomAction;
		}
		m_CachedControllerZoomAction = InputManager.GetAction("GamepadUI/MainInput_CameraZoom");
		return m_CachedControllerZoomAction;
	}

	protected InputAction ResolveForPlayer(int axis, string actionNameOrId)
	{
		if (axis < 0 || axis >= 3)
		{
			return null;
		}
		if (string.IsNullOrEmpty(actionNameOrId))
		{
			return null;
		}
		InputAction action = InputManager.GetAction(actionNameOrId);
		if (action == null)
		{
			return null;
		}
		if (m_cachedActions == null || m_cachedActions.Length != 3)
		{
			m_cachedActions = new InputAction[3];
		}
		if (m_cachedActions[axis] != null && action.id != m_cachedActions[axis].id)
		{
			m_cachedActions[axis] = null;
		}
		if (m_cachedActions[axis] == null)
		{
			m_cachedActions[axis] = action;
			if (PlayerIndex != -1)
			{
				m_cachedActions[axis] = GetFirstMatch(InputUser.all.get_Item(PlayerIndex), action);
			}
		}
		return m_cachedActions[axis];
		static InputAction GetFirstMatch(in InputUser user, InputAction inputAction)
		{
			foreach (InputAction action2 in user.actions)
			{
				if (action2.id == inputAction.id)
				{
					return action2;
				}
			}
			return null;
		}
	}

	protected virtual void OnEnable()
	{
		RuntimeConfigurationManager.OnRuntimeContextChanged += InitTouch;
		InitTouch();
	}

	private void InitTouch()
	{
		bool flag = ForceTouch || Application.isMobilePlatform || GmForceTouchMode || RuntimeConfigurationManager.GetRuntimeInputMode() == RuntimeInputMode.Touch;
		bool flag2 = flag && !Application.isMobilePlatform && (!ScreenTouch.IsCloudTouchMode || ForceTouch || GmForceTouchMode);
		if (m_UsingTouch == flag && m_UsingTouchSimulation == flag2)
		{
			return;
		}
		if (!flag)
		{
			ReleaseTouch();
			return;
		}
		if (m_UsingTouch)
		{
			ReleaseTouch();
		}
		m_UsingTouch = true;
		ResetTouchState();
		EnhancedTouchSupport.Enable();
		UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerDown += OnFingerDown;
		UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerMove += OnFingerMove;
		UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerUp += OnFingerUp;
		ScreenTouch.On_PinchStart += OnPinchStart;
		ScreenTouch.On_PinchEnd += OnPinchEnd;
		if (flag2)
		{
			s_touchSimulationUserCount++;
			m_UsingTouchSimulation = true;
			if (s_touchSimulationUserCount == 1)
			{
				TouchSimulation.Enable();
			}
		}
	}

	private void ReleaseTouch()
	{
		if (!m_UsingTouch)
		{
			return;
		}
		UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerDown -= OnFingerDown;
		UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerMove -= OnFingerMove;
		UnityEngine.InputSystem.EnhancedTouch.Touch.onFingerUp -= OnFingerUp;
		ScreenTouch.On_PinchStart -= OnPinchStart;
		ScreenTouch.On_PinchEnd -= OnPinchEnd;
		if (m_UsingTouchSimulation)
		{
			s_touchSimulationUserCount--;
			m_UsingTouchSimulation = false;
			if (s_touchSimulationUserCount == 0)
			{
				TouchSimulation.Disable();
			}
		}
		EnhancedTouchSupport.Disable();
		m_UsingTouch = false;
		ResetTouchState();
	}

	private void ResetTouchState()
	{
		m_AppropriateFingerIndex = -1;
		m_AppropriateFingerPos = Vector2.zero;
		m_AppropriateFingerDelta = Vector2.zero;
		m_isPinching = false;
		_isMouseCameraDrag = false;
	}

	public static void SetGmForceTouchMode(bool enable)
	{
		if (GmForceTouchMode == enable)
		{
			return;
		}
		GmForceTouchMode = enable;
		VirtualCameraInputProvider[] array = UnityEngine.Object.FindObjectsOfType<VirtualCameraInputProvider>();
		foreach (VirtualCameraInputProvider virtualCameraInputProvider in array)
		{
			if (virtualCameraInputProvider.isActiveAndEnabled)
			{
				virtualCameraInputProvider.InitTouch();
			}
		}
	}

	public static void RegisterCameraRotateArea(RectTransform rect)
	{
		if (rect != null)
		{
			m_cameraRotateAreas.Add(rect);
		}
	}

	public static void UnregisterCameraRotateArea(RectTransform rect)
	{
		if (rect != null)
		{
			m_cameraRotateAreas.Remove(rect);
		}
	}

	private bool IsInCameraRotateArea()
	{
		if (m_cameraRotateAreas.Count == 0)
		{
			return false;
		}
		foreach (RaycastResult tempRaycastResult in m_TempRaycastResults)
		{
			Transform parent = tempRaycastResult.gameObject.transform;
			while (parent != null)
			{
				foreach (RectTransform cameraRotateArea in m_cameraRotateAreas)
				{
					if (!(cameraRotateArea == null) && parent == cameraRotateArea)
					{
						return true;
					}
				}
				parent = parent.parent;
			}
		}
		return false;
	}

	protected virtual void OnDisable()
	{
		RuntimeConfigurationManager.OnRuntimeContextChanged -= InitTouch;
		ClearCachedActions();
		ReleaseTouch();
	}

	protected virtual void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
		{
			ResetTouchState();
			ClearCachedActions();
		}
	}

	public void SetEnable(bool enable)
	{
		if (enable != m_CameraEnabled)
		{
			m_CameraEnabled = enable;
			ResetTouchState();
		}
	}
}
