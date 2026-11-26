using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace Lens.Framework.Managers;

public class VirtualMouseInput : MonoBehaviour
{
	public enum CursorMode
	{
		SoftwareCursor,
		HardwareCursorIfAvailable
	}

	public List<GameObject> clickGameObjects = new List<GameObject>();

	private Dictionary<MouseButton, bool> m_buttonIsPressDict = new Dictionary<MouseButton, bool>();

	[Header("Cursor")]
	[Tooltip("Whether the component should set the cursor position of the hardware mouse cursor, if one is available. If so, the software cursor pointed (to by 'Cursor Graphic') will be hidden.")]
	[SerializeField]
	private CursorMode m_CursorMode;

	[Tooltip("The graphic that represents the software cursor. This is hidden if a hardware cursor (see 'Cursor Mode') is used.")]
	[SerializeField]
	private Graphic m_CursorGraphic;

	[Tooltip("The transform for the software cursor. Will only be set if a software cursor is used (see 'Cursor Mode'). Moving the cursor updates the anchored position of the transform.")]
	[SerializeField]
	private RectTransform m_CursorTransform;

	[Header("Motion")]
	[Tooltip("Speed in pixels per second with which to move the cursor. Scaled by the input from 'Stick Action'.")]
	[SerializeField]
	private float m_CursorSpeed = 400f;

	[Tooltip("Scale factor to apply to 'Scroll Wheel Action' when setting the mouse 'scrollWheel' control.")]
	[SerializeField]
	private float m_ScrollSpeed = 45f;

	[Space(10f)]
	[Tooltip("Vector2 action that moves the cursor left/right (X) and up/down (Y) on screen.")]
	[SerializeField]
	private InputActionProperty m_StickAction;

	[Tooltip("Button action that triggers a left-click on the mouse.")]
	[SerializeField]
	private InputActionProperty m_LeftButtonAction;

	[Tooltip("Button action that triggers a middle-click on the mouse.")]
	[SerializeField]
	private InputActionProperty m_MiddleButtonAction;

	[Tooltip("Button action that triggers a right-click on the mouse.")]
	[SerializeField]
	private InputActionProperty m_RightButtonAction;

	[Tooltip("Button action that triggers a forward button (button #4) click on the mouse.")]
	[SerializeField]
	private InputActionProperty m_ForwardButtonAction;

	[Tooltip("Button action that triggers a back button (button #5) click on the mouse.")]
	[SerializeField]
	private InputActionProperty m_BackButtonAction;

	[Tooltip("Vector2 action that feeds into the mouse 'scrollWheel' action (scaled by 'Scroll Speed').")]
	[SerializeField]
	private InputActionProperty m_ScrollWheelAction;

	private Canvas m_Canvas;

	private Mouse m_VirtualMouse;

	private Mouse m_SystemMouse;

	private Action m_AfterInputUpdateDelegate;

	private Action<InputAction.CallbackContext> m_ButtonActionTriggeredDelegate;

	private double m_LastTime;

	private Vector2 m_LastStickValue;

	private float m_CurrentSpeed;

	private bool m_isMoving;

	private float m_TargetMinRect = 200f;

	private GameObject m_AttrackerBt;

	private Vector2 m_AttrackerPos;

	private bool m_isEnable;

	private bool m_isShowCursor;

	private const int AutoSwitchSuppressFrames = 2;

	private PlayerInput m_autoSwitchSuppressedPlayerInput;

	private int m_autoSwitchRestoreFrame;

	public RectTransform cursorTransform
	{
		get
		{
			return m_CursorTransform;
		}
		set
		{
			m_CursorTransform = value;
		}
	}

	public float cursorSpeed
	{
		get
		{
			return m_CursorSpeed;
		}
		set
		{
			m_CursorSpeed = value;
		}
	}

	public CursorMode cursorMode
	{
		get
		{
			return m_CursorMode;
		}
		set
		{
			if (m_CursorMode == value)
			{
				return;
			}
			if (m_CursorMode == CursorMode.HardwareCursorIfAvailable && m_SystemMouse != null)
			{
				SuppressAutoSwitchControlSchemes();
				InputSystem.EnableDevice(m_SystemMouse);
				m_SystemMouse = null;
			}
			m_CursorMode = value;
			if (m_CursorMode == CursorMode.HardwareCursorIfAvailable)
			{
				TryEnableHardwareCursor();
			}
			else if (m_CursorGraphic != null)
			{
				m_CursorGraphic.enabled = m_isShowCursor;
				if (m_VirtualMouse != null)
				{
					UpdateCursorTransform(m_VirtualMouse.position.value);
				}
			}
		}
	}

	public bool isUsingSystemCursor => m_SystemMouse != null;

	public Graphic cursorGraphic
	{
		get
		{
			return m_CursorGraphic;
		}
		set
		{
			m_CursorGraphic = value;
			TryFindCanvas();
		}
	}

	public float scrollSpeed
	{
		get
		{
			return m_ScrollSpeed;
		}
		set
		{
			m_ScrollSpeed = value;
		}
	}

	public Mouse virtualMouse => m_VirtualMouse;

	public InputActionProperty stickAction
	{
		get
		{
			return m_StickAction;
		}
		set
		{
			SetAction(ref m_StickAction, value);
		}
	}

	public InputActionProperty leftButtonAction
	{
		get
		{
			return m_LeftButtonAction;
		}
		set
		{
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_LeftButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			}
			SetAction(ref m_LeftButtonAction, value);
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_LeftButtonAction, m_ButtonActionTriggeredDelegate);
			}
		}
	}

	public InputActionProperty rightButtonAction
	{
		get
		{
			return m_RightButtonAction;
		}
		set
		{
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_RightButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			}
			SetAction(ref m_RightButtonAction, value);
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_RightButtonAction, m_ButtonActionTriggeredDelegate);
			}
		}
	}

	public InputActionProperty middleButtonAction
	{
		get
		{
			return m_MiddleButtonAction;
		}
		set
		{
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_MiddleButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			}
			SetAction(ref m_MiddleButtonAction, value);
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_MiddleButtonAction, m_ButtonActionTriggeredDelegate);
			}
		}
	}

	public InputActionProperty forwardButtonAction
	{
		get
		{
			return m_ForwardButtonAction;
		}
		set
		{
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_ForwardButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			}
			SetAction(ref m_ForwardButtonAction, value);
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_ForwardButtonAction, m_ButtonActionTriggeredDelegate);
			}
		}
	}

	public InputActionProperty backButtonAction
	{
		get
		{
			return m_BackButtonAction;
		}
		set
		{
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_BackButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			}
			SetAction(ref m_BackButtonAction, value);
			if (m_ButtonActionTriggeredDelegate != null)
			{
				SetActionCallback(m_BackButtonAction, m_ButtonActionTriggeredDelegate);
			}
		}
	}

	public InputActionProperty scrollWheelAction
	{
		get
		{
			return m_ScrollWheelAction;
		}
		set
		{
			SetAction(ref m_ScrollWheelAction, value);
		}
	}

	public bool IsToggleVirtualCursorEnabled { get; set; } = true;

	public bool IsAutoAttachEnabled { get; set; } = true;

	public bool isEnabled => m_isEnable;

	public bool isShowCursor => m_isShowCursor;

	protected void OnEnable()
	{
		if (m_CursorMode == CursorMode.HardwareCursorIfAvailable)
		{
			TryEnableHardwareCursor();
		}
		if (m_VirtualMouse == null)
		{
			m_VirtualMouse = (Mouse)InputSystem.AddDevice("VirtualMouse");
		}
		else if (!m_VirtualMouse.added)
		{
			InputSystem.AddDevice(m_VirtualMouse);
		}
		if (m_AfterInputUpdateDelegate == null)
		{
			m_AfterInputUpdateDelegate = OnAfterInputUpdate;
		}
		InputSystem.onAfterUpdate += m_AfterInputUpdateDelegate;
		if (m_ButtonActionTriggeredDelegate == null)
		{
			m_ButtonActionTriggeredDelegate = OnButtonActionTriggered;
		}
		SetActionCallback(m_LeftButtonAction, m_ButtonActionTriggeredDelegate);
		SetActionCallback(m_RightButtonAction, m_ButtonActionTriggeredDelegate);
		SetActionCallback(m_MiddleButtonAction, m_ButtonActionTriggeredDelegate);
		SetActionCallback(m_ForwardButtonAction, m_ButtonActionTriggeredDelegate);
		SetActionCallback(m_BackButtonAction, m_ButtonActionTriggeredDelegate);
		m_StickAction.action?.Enable();
		m_LeftButtonAction.action?.Enable();
		m_RightButtonAction.action?.Enable();
		m_MiddleButtonAction.action?.Enable();
		m_ForwardButtonAction.action?.Enable();
		m_BackButtonAction.action?.Enable();
		m_ScrollWheelAction.action?.Enable();
		if (m_Canvas == null)
		{
			TryFindCanvas();
		}
		if (m_CursorTransform != null)
		{
			InputState.Change(state: new Vector2(Screen.width / 2, Screen.height / 2), control: m_VirtualMouse.position);
		}
		m_CurrentSpeed = m_CursorSpeed / 3f;
	}

	protected void OnDisable()
	{
		if (m_VirtualMouse != null && m_VirtualMouse.added)
		{
			InputSystem.RemoveDevice(m_VirtualMouse);
		}
		if (m_SystemMouse != null)
		{
			InputSystem.EnableDevice(m_SystemMouse);
			m_SystemMouse = null;
		}
		if (m_AfterInputUpdateDelegate != null)
		{
			InputSystem.onAfterUpdate -= m_AfterInputUpdateDelegate;
		}
		m_StickAction.action?.Disable();
		m_LeftButtonAction.action?.Disable();
		m_RightButtonAction.action?.Disable();
		m_MiddleButtonAction.action?.Disable();
		m_ForwardButtonAction.action?.Disable();
		m_BackButtonAction.action?.Disable();
		m_ScrollWheelAction.action?.Disable();
		if (m_ButtonActionTriggeredDelegate != null)
		{
			SetActionCallback(m_LeftButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			SetActionCallback(m_RightButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			SetActionCallback(m_MiddleButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			SetActionCallback(m_ForwardButtonAction, m_ButtonActionTriggeredDelegate, install: false);
			SetActionCallback(m_BackButtonAction, m_ButtonActionTriggeredDelegate, install: false);
		}
		m_LastTime = 0.0;
		m_LastStickValue = default;
		RestoreAutoSwitchControlSchemes(isForce: true);
	}

	public bool GetVirtualMouseButton(MouseButton mouseButton)
	{
		bool value;
		return m_buttonIsPressDict.TryGetValue(mouseButton, out value) & value;
	}

	private void TryFindCanvas()
	{
		m_Canvas = m_CursorGraphic?.GetComponentInParent<Canvas>();
	}

	private void TryEnableHardwareCursor()
	{
		ReadOnlyArray<InputDevice> devices = InputSystem.devices;
		for (int i = 0; i < devices.Count; i++)
		{
			InputDevice inputDevice = devices.get_Item(i);
			if (inputDevice.native && inputDevice is Mouse systemMouse)
			{
				m_SystemMouse = systemMouse;
				break;
			}
		}
		if (m_SystemMouse == null)
		{
			if (m_CursorGraphic != null)
			{
				m_CursorGraphic.enabled = m_isShowCursor;
			}
			return;
		}
		InputSystem.DisableDevice(m_SystemMouse);
		if (m_VirtualMouse != null)
		{
			m_SystemMouse.WarpCursorPosition(m_VirtualMouse.position.value);
		}
		if (m_CursorGraphic != null)
		{
			m_CursorGraphic.enabled = false;
		}
	}

	public void MoveToNewPosition(Vector2 newPosition, Vector2 deltaPosition)
	{
		if (m_Canvas != null)
		{
			Rect pixelRect = m_Canvas.pixelRect;
			newPosition.x = Mathf.Clamp(newPosition.x, pixelRect.xMin, pixelRect.xMax);
			newPosition.y = Mathf.Clamp(newPosition.y, pixelRect.yMin, pixelRect.yMax);
		}
		InputState.Change(m_VirtualMouse.position, newPosition);
		InputState.Change(m_VirtualMouse.delta, deltaPosition);
		if (m_CursorMode == CursorMode.SoftwareCursor || (m_CursorMode == CursorMode.HardwareCursorIfAvailable && m_SystemMouse == null))
		{
			UpdateCursorTransform(newPosition);
		}
		m_SystemMouse?.WarpCursorPosition(newPosition);
	}

	private void UpdateCursorTransform(Vector2 screenPosition)
	{
		if (!(m_CursorTransform == null))
		{
			if (m_Canvas != null)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas.transform as RectTransform, screenPosition, (m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : m_Canvas.worldCamera, out var localPoint);
				m_CursorTransform.localPosition = localPoint;
			}
			else
			{
				m_CursorTransform.anchoredPosition = screenPosition;
			}
		}
	}

	public void RefreshPosition()
	{
		Vector2 vector = new Vector2(Screen.width / 2, Screen.height / 2);
		Vector2 value = m_VirtualMouse.position.value;
		Vector2 deltaPosition = vector - value;
		m_AttrackerBt = null;
		MoveToNewPosition(vector, deltaPosition);
	}

	private void UpdateMotion()
	{
		if (m_VirtualMouse == null)
		{
			return;
		}
		InputAction action = m_StickAction.action;
		if (action == null)
		{
			return;
		}
		Vector2 lastStickValue = action.ReadValue<Vector2>();
		if (Mathf.Approximately(0f, lastStickValue.x) && Mathf.Approximately(0f, lastStickValue.y))
		{
			m_LastTime = 0.0;
			m_LastStickValue = default;
			m_CurrentSpeed = m_CursorSpeed / 3f;
			if (IsAutoAttachEnabled)
			{
				if (m_AttrackerBt == null)
				{
					if (m_isMoving)
					{
						m_isMoving = false;
						m_AttrackerBt = GetUIObjectAtScreenPosition(m_VirtualMouse.position.value);
						if (m_AttrackerBt != null)
						{
							RectTransform component = m_AttrackerBt.GetComponent<RectTransform>();
							Vector3[] array = new Vector3[4];
							component.GetWorldCorners(array);
							Vector3 worldPoint = (array[0] + array[2]) / 2f;
							Canvas componentInParent = component.GetComponentInParent<Canvas>();
							if (componentInParent != null)
							{
								m_AttrackerPos = RectTransformUtility.WorldToScreenPoint(componentInParent.worldCamera, worldPoint);
							}
						}
					}
				}
				else
				{
					Vector2 value = m_VirtualMouse.position.value;
					if (Vector2.Distance(value, m_AttrackerPos) > 5f)
					{
						m_AttrackerBt = null;
						Vector2 vector = Vector2.MoveTowards(value, m_AttrackerPos, m_CursorSpeed * Time.deltaTime);
						Vector2 deltaPosition = vector - value;
						MoveToNewPosition(vector, deltaPosition);
					}
				}
			}
		}
		else
		{
			m_AttrackerBt = null;
			m_isMoving = true;
			double currentTime = InputState.currentTime;
			if (Mathf.Approximately(0f, m_LastStickValue.x) && Mathf.Approximately(0f, m_LastStickValue.y))
			{
				m_LastTime = currentTime;
			}
			float deltaTime = Time.deltaTime;
			if (m_CurrentSpeed < m_CursorSpeed)
			{
				m_CurrentSpeed *= 1f + deltaTime;
			}
			Vector2 vector2 = new Vector2(m_CurrentSpeed * lastStickValue.x * deltaTime, m_CurrentSpeed * lastStickValue.y * deltaTime);
			Vector2 newPosition = m_VirtualMouse.position.value + vector2;
			MoveToNewPosition(newPosition, vector2);
			m_LastStickValue = lastStickValue;
			m_LastTime = currentTime;
		}
		InputAction action2 = m_ScrollWheelAction.action;
		if (action2 != null)
		{
			Vector2 state = action2.ReadValue<Vector2>();
			state.x *= m_ScrollSpeed;
			state.y *= m_ScrollSpeed;
			InputState.Change(m_VirtualMouse.scroll, state);
		}
	}

	public GameObject GetUIObjectAtScreenPosition(Vector2 screenPosition)
	{
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			position = screenPosition
		};
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = list.get_Item(i).gameObject;
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (component.GetComponent<LSelectable>() != null && component.rect.width < m_TargetMinRect && component.rect.height < m_TargetMinRect)
			{
				return gameObject;
			}
		}
		return null;
	}

	private static int GetDepth(LSelectable Selectable)
	{
		int num = 0;
		Transform transform = Selectable.GetComponent<RectTransform>();
		while (transform != null && transform.parent != null)
		{
			num += transform.GetSiblingIndex();
			transform = transform.parent;
		}
		return num;
	}

	private void OnButtonActionTriggered(InputAction.CallbackContext context)
	{
		if (m_VirtualMouse == null || !m_isShowCursor || !m_isEnable)
		{
			return;
		}
		InputAction action = context.action;
		MouseButton? mouseButton = null;
		PointerEventData.InputButton? inputButton = null;
		if (action == m_LeftButtonAction.action)
		{
			mouseButton = MouseButton.Left;
			inputButton = PointerEventData.InputButton.Left;
		}
		else if (action == m_RightButtonAction.action)
		{
			mouseButton = MouseButton.Right;
			inputButton = PointerEventData.InputButton.Right;
		}
		else if (action == m_MiddleButtonAction.action)
		{
			mouseButton = MouseButton.Middle;
			inputButton = PointerEventData.InputButton.Middle;
		}
		else if (action == m_ForwardButtonAction.action)
		{
			mouseButton = MouseButton.Forward;
		}
		else if (action == m_BackButtonAction.action)
		{
			mouseButton = MouseButton.Back;
		}
		if (!mouseButton.HasValue)
		{
			return;
		}
		bool flag = context.control.IsPressed();
		m_VirtualMouse.CopyState<MouseState>(out var state);
		state.WithButton(mouseButton.Value, flag);
		InputState.Change(m_VirtualMouse, state);
		m_buttonIsPressDict.set_Item(mouseButton.Value, flag);
		if (!inputButton.HasValue)
		{
			return;
		}
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			position = m_VirtualMouse.position.ReadValue(),
			button = inputButton.Value
		};
		foreach (GameObject clickGameObject in clickGameObjects)
		{
			GameObject eventHandler = ExecuteEvents.GetEventHandler<Selectable>(clickGameObject);
			Canvas canvas = eventHandler?.GetComponentInParent<Canvas>();
			if (!(canvas == null) && RectTransformUtility.RectangleContainsScreenPoint(eventHandler.transform as RectTransform, m_VirtualMouse.position.ReadValue(), (canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera))
			{
				ExecuteEvents.Execute(eventHandler, eventData, ExecuteEvents.pointerClickHandler);
			}
		}
	}

	private static void SetActionCallback(InputActionProperty field, Action<InputAction.CallbackContext> callback, bool install = true)
	{
		InputAction action = field.action;
		if (action != null)
		{
			if (install)
			{
				action.started += callback;
				action.canceled += callback;
			}
			else
			{
				action.started -= callback;
				action.canceled -= callback;
			}
		}
	}

	private static void SetAction(ref InputActionProperty field, InputActionProperty value)
	{
		InputActionProperty inputActionProperty = field;
		field = value;
		if (!(inputActionProperty.reference == null))
		{
			return;
		}
		InputAction action = inputActionProperty.action;
		if (action != null && action.enabled)
		{
			action.Disable();
			if (value.reference == null)
			{
				value.action?.Enable();
			}
		}
	}

	private void SuppressAutoSwitchControlSchemes()
	{
		if (InputManager.IsEnableGamePad)
		{
			PlayerInput playerInput = InputManager.PlayerInput;
			if (!(playerInput == null) && !playerInput.neverAutoSwitchControlSchemes)
			{
				playerInput.neverAutoSwitchControlSchemes = true;
				m_autoSwitchSuppressedPlayerInput = playerInput;
				m_autoSwitchRestoreFrame = Time.frameCount + 2;
			}
		}
	}

	private void RestoreAutoSwitchControlSchemes(bool isForce)
	{
		if (!(m_autoSwitchSuppressedPlayerInput == null) && (isForce || Time.frameCount >= m_autoSwitchRestoreFrame))
		{
			m_autoSwitchSuppressedPlayerInput.neverAutoSwitchControlSchemes = false;
			m_autoSwitchSuppressedPlayerInput = null;
		}
	}

	public void SetVirtualMouseEnable(bool isEnable, bool isForce = false)
	{
		_ = m_isEnable;
		if (m_isEnable == isEnable)
		{
			return;
		}
		m_isEnable = isEnable;
		InputSystemUIInputModule inputSystemUIInputModule = GameObject.Find("EventSystem")?.GetComponent<InputSystemUIInputModule>();
		if (isEnable)
		{
			if (inputSystemUIInputModule != null)
			{
				inputSystemUIInputModule.move = null;
				inputSystemUIInputModule.submit = null;
			}
		}
		else
		{
			if (m_VirtualMouse != null && !InputManager.IsEnableGamePad && m_VirtualMouse.added)
			{
				InputState.Change(m_VirtualMouse.position, new Vector2(-1f, -1f));
			}
			UpdateUINavigationForCursorState();
		}
	}

	private void UpdateUINavigationForCursorState()
	{
		InputSystemUIInputModule inputSystemUIInputModule = GameObject.Find("EventSystem")?.GetComponent<InputSystemUIInputModule>();
		if (!(inputSystemUIInputModule == null))
		{
			if (!m_isEnable || !m_isShowCursor)
			{
				InputActionReference inputActionReference = ScriptableObject.CreateInstance<InputActionReference>();
				inputActionReference.Set(inputSystemUIInputModule.actionsAsset, "UI", "Navigate");
				inputSystemUIInputModule.move = inputActionReference;
				InputActionReference inputActionReference2 = ScriptableObject.CreateInstance<InputActionReference>();
				inputActionReference2.Set(inputSystemUIInputModule.actionsAsset, "UI", "Submit");
				inputSystemUIInputModule.submit = inputActionReference2;
			}
			else
			{
				inputSystemUIInputModule.move = null;
				inputSystemUIInputModule.submit = null;
			}
		}
	}

	public void SyncVirtualMouseLoc()
	{
		foreach (InputDevice device in InputSystem.devices)
		{
			if (!device.native || !(device is Mouse mouse))
			{
				continue;
			}
			if (m_isShowCursor)
			{
				InputState.Change(m_VirtualMouse.position, mouse.position.value);
				if (m_Canvas != null)
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas.transform as RectTransform, mouse.position.value, (m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : m_Canvas.worldCamera, out var localPoint);
					m_CursorTransform.localPosition = localPoint;
				}
			}
			else if (InputManager.IsEnableGamePad)
			{
				mouse.WarpCursorPosition(m_VirtualMouse.position.value);
			}
			break;
		}
	}

	public void SetCursorVisible(bool isShow)
	{
		bool flag = m_isShowCursor;
		isShow = m_isEnable & isShow;
		if (m_isShowCursor != isShow)
		{
			m_isShowCursor = isShow;
		}
		m_CursorGraphic.enabled = isShow && m_SystemMouse == null;
		if (isShow)
		{
			Vector2 vector = ((m_VirtualMouse != null) ? m_VirtualMouse.position.value : default(Vector2));
			if (!flag || vector.x < 0f || vector.y < 0f)
			{
				RefreshPosition();
			}
		}
		else if (m_VirtualMouse != null && !InputManager.IsEnableGamePad && m_VirtualMouse.added)
		{
			InputState.Change(m_VirtualMouse.position, new Vector2(-1f, -1f));
		}
		UpdateUINavigationForCursorState();
	}

	private void OnAfterInputUpdate()
	{
		if (m_isEnable && m_isShowCursor)
		{
			UpdateMotion();
		}
	}

	private void LateUpdate()
	{
		RestoreAutoSwitchControlSchemes(isForce: false);
		if (m_isEnable && m_isShowCursor)
		{
			Vector2 value = virtualMouse.position.value;
			value.x = Mathf.Clamp(value.x, 0f, Screen.width);
			value.y = Mathf.Clamp(value.y, 0f, Screen.height);
			InputState.Change(virtualMouse.position, value);
		}
	}
}
