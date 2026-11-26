using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

public class LGuideFxManager : MaskableGraphic, ICanvasRaycastFilter
{
	public enum GuideType
	{
		Rect,
		Circle
	}

	private enum GuideTriggerType
	{
		Click,
		LongPress,
		TimedLongPress
	}

	public delegate bool CheckHandler();

	internal sealed class GuideInputContext
	{
		private readonly LuaTable m_Table;

		private bool m_Closed;

		private bool m_Suspended;

		private bool m_Accepting;

		private bool m_Accepted;

		private bool m_Completed;

		private string m_AcceptedAction;

		private GameObject m_AcceptedTarget;

		private int m_AcceptedFrame = -1;

		private CheckHandler m_AcceptedCompletion;

		internal bool IsLive
		{
			get
			{
				if (!m_Closed)
				{
					return CallBool("isLive");
				}
				return false;
			}
		}

		internal bool IsOwnerLive => CallBool("isLive");

		internal GuideInputContext(LuaTable table)
		{
			m_Table = table;
		}

		private object[] Call(string name, params object[] args)
		{
			try
			{
				using LuaFunction luaFunction = m_Table.Get<LuaFunction>(name);
				return luaFunction?.Call(args);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return null;
			}
		}

		private bool CallBool(string name, params object[] args)
		{
			object[] array = Call(name, args);
			bool flag = default;
			int num;
			if (array != null && array.Length != 0)
			{
				object obj = array[0];
				if (obj is bool)
				{
					flag = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				num = 0;
			}
			return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		}

		internal bool CanInput(string action, GameObject target)
		{
			return CanInput(action, target, validateTarget: true);
		}

		private bool CanInput(string action, GameObject target, bool validateTarget)
		{
			if (!m_Suspended && !m_Accepting && !m_Accepted && IsLive && (!validateTarget || CanTargetReceiveInput(target)))
			{
				return CallBool("canInput", action, target);
			}
			return false;
		}

		private static bool CanTargetReceiveInput(GameObject target)
		{
			if ((object)target == null)
			{
				return true;
			}
			if (target == null || !target.activeInHierarchy)
			{
				return false;
			}
			Selectable component = target.GetComponent<Selectable>();
			if (component != null && (!component.IsActive() || !component.IsInteractable()))
			{
				return false;
			}
			LButton component2 = target.GetComponent<LButton>();
			if (!(component2 == null))
			{
				return !LButton.IsButtonLocked(component2);
			}
			return true;
		}

		internal bool TryAccept(string action, GameObject target, bool validateTarget = true)
		{
			if (!CanInput(action, target, validateTarget))
			{
				return false;
			}
			m_Accepting = true;
			bool flag;
			try
			{
				flag = CallBool("accept", action);
			}
			finally
			{
				m_Accepting = false;
			}
			if (!flag || !IsLive)
			{
				return false;
			}
			m_Accepted = true;
			m_AcceptedAction = action;
			m_AcceptedTarget = target;
			m_AcceptedFrame = Time.frameCount;
			return true;
		}

		internal bool HasAccepted(string action, GameObject target)
		{
			if (m_Accepted && m_AcceptedAction == action && m_AcceptedTarget == target)
			{
				return IsLive;
			}
			return false;
		}

		internal bool HasAcceptedPointerThisFrame(GameObject target)
		{
			if (m_AcceptedFrame == Time.frameCount)
			{
				return HasAccepted("UI/Click", target);
			}
			return false;
		}

		internal bool TryComplete(string action, GameObject target)
		{
			if (m_Completed || m_Accepting || !IsLive)
			{
				return false;
			}
			if (!HasAccepted(action, target) && !TryAccept(action, target, validateTarget: false))
			{
				return false;
			}
			m_Completed = true;
			return true;
		}

		internal void CaptureCompletion(CheckHandler completion)
		{
			if (!m_Accepted && !m_Accepting)
			{
				m_AcceptedCompletion = completion;
			}
		}

		internal bool TryRunAcceptedCompletion(string action, GameObject target)
		{
			if (!m_Accepted || m_Completed || m_AcceptedAction != action || m_AcceptedTarget != target || m_AcceptedCompletion == null || !CallBool("isLive"))
			{
				return false;
			}
			m_Completed = true;
			CheckHandler acceptedCompletion = m_AcceptedCompletion;
			m_AcceptedCompletion = null;
			if (action == "UI/Submit")
			{
				LuaShitManager.GuideManager.DoAction("setGuideNavigationGo");
			}
			acceptedCompletion();
			return true;
		}

		internal void Ready()
		{
			if (IsLive)
			{
				Call("ready");
			}
		}

		internal void SetSuspended(bool suspended)
		{
			if (m_Suspended != suspended)
			{
				m_Suspended = suspended;
			}
		}

		internal void Close()
		{
			if (!m_Closed)
			{
				m_Closed = true;
			}
		}
	}

	public bool useMask;

	public bool maskNoColor;

	public bool useEventTransfer;

	private bool m_UseEventTransfer;

	public GuideType guideType;

	public RectTransform targetArea;

	private Vector2 m_Center;

	private float m_Radius;

	private readonly Vector3[] m_WorldCorners = new Vector3[4];

	public bool autoFade;

	public Animator anim;

	public string onClickAnimName;

	private UnityEvent2 m_TargetListener;

	private Action pointerDownAciton;

	private Action pointerUpAction;

	private Action pointerEnterAction;

	private Action pointerExitAction;

	private Action pointerClickAction;

	private bool m_ClickDown;

	private float m_pressStartTime;

	private bool m_PointerIn;

	private int m_trackingFingerId = -1;

	private GuideTriggerType m_GuideTriggerType;

	private bool m_TargetTriggered;

	private CheckHandler m_ClickCheckHandler;

	private bool bindFaild;

	private Color maskColor = new Color(0f, 0f, 0f, 0.6f);

	private Color hideColor = new Color(0f, 0f, 0f, 0f);

	private GameObject m_SubmitGo;

	private PointerEventData m_SubmitEventData;

	private List<RaycastResult> m_RaycastResults = new List<RaycastResult>();

	private bool m_Selected;

	private UnityEvent2 m_SubmitListener;

	private bool m_SubmitInvoke;

	private bool m_AutoSubmit;

	private GuideInputContext m_GuideInputContext;

	private GuideInputContext m_PressInputContext;

	private Action m_GuidePointerUp;

	private Action m_GuidePointerExit;

	private GameObject m_PointerTarget;

	private bool m_GuideNavigationPending;

	private UnityAction m_GuideClickListener;

	private UnityAction m_GuideSubmitListener;

	internal GuideInputContext InputContext => m_GuideInputContext;

	public void SetGuideInputContext(LuaTable context)
	{
		GuideInputContext guideInputContext = m_GuideInputContext;
		ReleaseGuidePointer();
		if ((bool)this)
		{
			m_GuideInputContext = ((context == null) ? null : new GuideInputContext(context));
			m_GuideInputContext?.SetSuspended(!isActiveAndEnabled);
			ClearGuidePointerState();
			LGuideVirtualButton[] componentsInChildren = GetComponentsInChildren<LGuideVirtualButton>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetGuideInputContext(m_GuideInputContext);
			}
			guideInputContext?.Close();
		}
	}

	private void ClearGuidePointerState()
	{
		m_ClickDown = false;
		m_PointerIn = false;
		m_pressStartTime = 0f;
		m_trackingFingerId = -1;
		m_PressInputContext = null;
		m_GuidePointerUp = null;
		m_GuidePointerExit = null;
	}

	protected override void OnDisable()
	{
		GuideInputContext guideInputContext = m_GuideInputContext;
		if (guideInputContext != null)
		{
			guideInputContext.SetSuspended(suspended: true);
			LGuideVirtualButton[] componentsInChildren = GetComponentsInChildren<LGuideVirtualButton>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetGuideInputContext(guideInputContext);
			}
			if (guideInputContext.IsLive && guideInputContext == m_GuideInputContext && m_SubmitGo != null)
			{
				m_SubmitGo.GetComponent<LGuideVirtualButton>()?.SetGuideInputContext(guideInputContext);
			}
		}
		base.OnDisable();
		ReleaseGuidePointer();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_GuideInputContext?.SetSuspended(suspended: false);
		if (m_GuideInputContext != null && m_Selected && m_SubmitGo != null)
		{
			m_GuideNavigationPending = true;
		}
		ResetMask(isInit: true);
	}

	public void InitGuide(GameObject target = null)
	{
		m_GuideTriggerType = GuideTriggerType.Click;
		m_TargetTriggered = false;
		FreshData();
		BindHandler(target);
		ResetMask();
		m_GuideInputContext?.Ready();
	}

	public bool InitLongPressGuide(GameObject target)
	{
		m_GuideTriggerType = GuideTriggerType.LongPress;
		m_TargetTriggered = false;
		useMask = true;
		useEventTransfer = true;
		FreshData();
		BindHandler(target);
		ResetMask();
		bool result = !bindFaild;
		GuideInputContext guideInputContext = m_GuideInputContext;
		if (guideInputContext != null)
		{
			guideInputContext.Ready();
			return result;
		}
		return result;
	}

	public bool InitTimedLongPressGuide(GameObject target)
	{
		m_GuideTriggerType = GuideTriggerType.TimedLongPress;
		m_TargetTriggered = false;
		useMask = true;
		useEventTransfer = true;
		FreshData();
		BindHandler(target);
		ResetMask();
		bool result = !bindFaild;
		GuideInputContext guideInputContext = m_GuideInputContext;
		if (guideInputContext != null)
		{
			guideInputContext.Ready();
			return result;
		}
		return result;
	}

	public bool IsPressingForGuide()
	{
		if (m_GuideTriggerType == GuideTriggerType.TimedLongPress && m_ClickDown)
		{
			if (m_GuideInputContext != null)
			{
				if (m_PressInputContext == m_GuideInputContext)
				{
					return m_GuideInputContext.CanInput("UI/Click", m_PointerTarget);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public float GetPressDurationForGuide()
	{
		if (!IsPressingForGuide())
		{
			return 0f;
		}
		return Time.unscaledTime - m_pressStartTime;
	}

	public void ReleasePressForGuide()
	{
		ReleaseLongPressPointer();
	}

	protected override void OnDestroy()
	{
		m_GuideInputContext?.Close();
		StopAllCoroutines();
		m_TargetListener?.RemoveListener(OnClickListener);
		if (m_GuideClickListener != null)
		{
			m_TargetListener?.RemoveListener(m_GuideClickListener);
		}
		ReleaseGuidePointer();
		pointerDownAciton = null;
		pointerUpAction = null;
		pointerEnterAction = null;
		pointerExitAction = null;
		pointerClickAction = null;
		m_ClickCheckHandler = null;
		if (m_SubmitGo != null)
		{
			InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnSubmit);
			m_SubmitGo = null;
			m_SubmitListener?.RemoveListener(OnSubmitListener);
			if (m_GuideSubmitListener != null)
			{
				m_SubmitListener?.RemoveListener(m_GuideSubmitListener);
			}
			if (m_Selected)
			{
				ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			}
		}
	}

	public void ResetMask(bool isInit = false)
	{
		if (useMask)
		{
			CanvasScaler componentInParent = GetComponentInParent<CanvasScaler>();
			if (componentInParent != null)
			{
				Vector2 size = componentInParent.transform.GetComponent<RectTransform>().rect.size;
				rectTransform.sizeDelta = new Vector2(size.x * 1.5f, size.y * 1.5f);
			}
			else
			{
				rectTransform.sizeDelta = new Vector2(Screen.width, Screen.height);
			}
			if (isInit)
			{
				rectTransform.sizeDelta = new Vector2(99999f, 99999f);
			}
			if (rectTransform.parent.GetComponent<RectTransform>() != null)
			{
				rectTransform.rotation = Quaternion.identity;
			}
			rectTransform.position = Vector3.zero;
			color = (maskNoColor ? hideColor : maskColor);
			rectTransform.SetLocalPosition(rectTransform.localPosition.x, rectTransform.localPosition.y, 0f);
		}
		else
		{
			color = hideColor;
		}
		CanvasGroup component = GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.blocksRaycasts = useMask;
		}
	}

	private void FreshData()
	{
		m_ClickDown = false;
		m_PointerIn = false;
		m_trackingFingerId = -1;
		m_pressStartTime = 0f;
		UpdatePosition();
		m_ClickCheckHandler = null;
	}

	private void UpdatePosition()
	{
		if (!(targetArea == null))
		{
			switch (guideType)
			{
			case GuideType.Rect:
				m_Center = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, targetArea.position);
				break;
			case GuideType.Circle:
			{
				m_Center = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, targetArea.position);
				targetArea.GetWorldCorners(m_WorldCorners);
				Vector2 a = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, m_WorldCorners[0]);
				Vector2 b = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, m_WorldCorners[3]);
				m_Radius = Vector2.Distance(a, b) / 2f;
				break;
			}
			}
		}
	}

	private void Update()
	{
		UpdatePosition();
		GuideInputContext guideInputContext = m_GuideInputContext;
		if (guideInputContext != null && m_Selected && InputManager.IsEnableGamePad && m_SubmitGo != null && guideInputContext.CanInput("UI/Submit", m_SubmitGo) && (bool)this)
		{
			if (m_GuideNavigationPending)
			{
				m_GuideNavigationPending = false;
				OnControlSchemeChange(null);
			}
			else if (m_AutoSubmit && m_SubmitInvoke && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == m_SubmitGo)
			{
				OnSubmitListener();
			}
		}
	}

	private GameObject BindHandler(GameObject target)
	{
		m_PointerTarget = target;
		if (target == null)
		{
			return null;
		}
		m_UseEventTransfer = useEventTransfer && useMask;
		EventSystem current = EventSystem.current;
		PointerEventData uiPointerEventData = new PointerEventData(current)
		{
			position = m_Center
		};
		GameObject handler = ExecuteEvents.GetEventHandler<Selectable>(target);
		if (handler != null)
		{
			m_PointerTarget = handler;
			handler.GetComponent<LGuideVirtualButton>()?.SetGuideInputContext(m_GuideInputContext);
		}
		bindFaild = false;
		if (handler != null)
		{
			if (m_UseEventTransfer)
			{
				pointerDownAciton = () =>
				{
					ExecuteEvents.Execute(handler, uiPointerEventData, ExecuteEvents.pointerDownHandler);
				};
				pointerUpAction = () =>
				{
					ExecuteEvents.Execute(handler, uiPointerEventData, ExecuteEvents.pointerUpHandler);
				};
				pointerEnterAction = () =>
				{
					ExecuteEvents.Execute(handler, uiPointerEventData, ExecuteEvents.pointerEnterHandler);
				};
				pointerExitAction = () =>
				{
					ExecuteEvents.Execute(handler, uiPointerEventData, ExecuteEvents.pointerExitHandler);
				};
				pointerClickAction = () =>
				{
					ExecuteEvents.Execute(handler, uiPointerEventData, ExecuteEvents.pointerClickHandler);
				};
			}
			m_TargetListener = null;
			if (m_GuideTriggerType == GuideTriggerType.LongPress)
			{
				LButton component = handler.GetComponent<LButton>();
				if (component != null && component.CanLongPressForGuide)
				{
					m_TargetListener = component.onLongPress;
				}
			}
			else
			{
				LButton component2 = handler.GetComponent<LButton>();
				if (component2 == null)
				{
					LToggle component3 = handler.GetComponent<LToggle>();
					if (component3 != null)
					{
						m_TargetListener = (component3.isOn ? component3.off : component3.on);
					}
					else
					{
						LTabItem component4 = handler.GetComponent<LTabItem>();
						if (component4 != null)
						{
							m_TargetListener = component4.onClick;
						}
					}
				}
				else if (component2.onClick != null)
				{
					m_TargetListener = component2.onClick;
				}
				else if (component2.onDoubleClick != null)
				{
					m_TargetListener = component2.onDoubleClick;
				}
				else if (component2.onLongClick != null)
				{
					m_TargetListener = component2.onLongClick;
				}
				else if (component2.onLongPress != null)
				{
					m_TargetListener = component2.onLongPress;
				}
			}
			if (m_GuideTriggerType == GuideTriggerType.TimedLongPress)
			{
				bindFaild = false;
			}
			else if (m_TargetListener != null)
			{
				GuideInputContext context = m_GuideInputContext;
				if (context == null)
				{
					m_TargetListener.AddListener(OnClickListener);
				}
				else
				{
					GameObject targetHandler = handler;
					m_GuideClickListener = () =>
					{
						if (!context.TryRunAcceptedCompletion("UI/Click", targetHandler) && (bool)this)
						{
							OnClickListener();
						}
					};
					m_TargetListener.AddListener(m_GuideClickListener);
				}
			}
			else
			{
				bindFaild = true;
			}
		}
		else
		{
			if (m_UseEventTransfer)
			{
				m_UseEventTransfer = false;
			}
			bindFaild = true;
		}
		return handler;
	}

	private void OnClickListener()
	{
		if (!this || InputManager.IsEnableGamePad)
		{
			return;
		}
		GuideInputContext guideInputContext = m_GuideInputContext;
		if ((guideInputContext != null && !guideInputContext.TryComplete("UI/Click", m_PointerTarget)) || !this)
		{
			return;
		}
		if (guideInputContext != null)
		{
			CheckHandler clickCheckHandler = m_ClickCheckHandler;
			if (autoFade && gameObject.activeInHierarchy)
			{
				StartCoroutine(PlayAndStop());
			}
			if (m_GuideTriggerType == GuideTriggerType.LongPress)
			{
				if (m_TargetTriggered)
				{
					return;
				}
				m_TargetTriggered = true;
				ReleaseGuidePointer();
			}
			if (guideInputContext.IsOwnerLive)
			{
				clickCheckHandler?.Invoke();
			}
			return;
		}
		if (m_GuideTriggerType == GuideTriggerType.LongPress)
		{
			if (m_TargetTriggered)
			{
				return;
			}
			m_TargetTriggered = true;
			ReleaseLongPressPointer();
		}
		TriggerClickCheck();
	}

	private void TriggerClickCheck()
	{
		if (autoFade && transform.gameObject.activeInHierarchy)
		{
			StartCoroutine(PlayAndStop());
		}
		if (m_ClickCheckHandler != null)
		{
			m_ClickCheckHandler();
		}
	}

	private void ReleaseLongPressPointer()
	{
		ReleaseGuidePointer();
	}

	private void ReleaseGuidePointer()
	{
		bool flag = m_GuideInputContext == null;
		Action action;
		if (flag)
		{
			action = ((m_ClickDown && m_UseEventTransfer) ? pointerUpAction : null);
		}
		else
		{
			action = m_GuidePointerUp;
		}
		object obj;
		if (flag)
		{
			obj = ((m_PointerIn && m_UseEventTransfer) ? pointerExitAction : null);
		}
		else
		{
			obj = m_GuidePointerExit;
		}
		ClearGuidePointerState();
		action?.Invoke();
		((Action)obj)?.Invoke();
	}

	private bool HandleGuidePointer(Vector2 position, bool isPointerIn)
	{
		GuideInputContext guideInputContext = m_GuideInputContext;
		GameObject pointerTarget = m_PointerTarget;
		bool flag = m_UseEventTransfer;
		if ((!flag & isPointerIn) && guideInputContext.HasAcceptedPointerThisFrame(pointerTarget))
		{
			return false;
		}
		if (!guideInputContext.CanInput("UI/Click", pointerTarget))
		{
			if ((bool)this)
			{
				ReleaseGuidePointer();
			}
			return true;
		}
		if (!this)
		{
			return true;
		}
		if (!flag && pointerTarget == null && m_ClickCheckHandler == null)
		{
			return !isPointerIn;
		}
		if (!GetBtnState(position, isPointerIn, out var btnState))
		{
			if (!flag)
			{
				return !isPointerIn;
			}
			return true;
		}
		if (!isPointerIn)
		{
			if (m_ClickDown && (btnState == -1 || m_GuideTriggerType != GuideTriggerType.Click))
			{
				ReleaseGuidePointer();
				return true;
			}
			if (!m_ClickDown && m_PointerIn)
			{
				m_PointerIn = false;
				Action guidePointerExit = m_GuidePointerExit;
				m_GuidePointerExit = null;
				guidePointerExit?.Invoke();
			}
			return true;
		}
		if (flag && !m_PointerIn)
		{
			m_PointerIn = true;
			Action action = pointerEnterAction;
			if (action != null)
			{
				m_GuidePointerExit = pointerExitAction;
				action();
			}
			if (!this || guideInputContext != m_GuideInputContext || !guideInputContext.IsLive)
			{
				return true;
			}
		}
		if (!m_ClickDown && btnState == 1)
		{
			m_ClickDown = true;
			m_pressStartTime = Time.unscaledTime;
			m_PressInputContext = guideInputContext;
			Action action2 = pointerDownAciton;
			if (flag && guideInputContext.CanInput("UI/Click", pointerTarget) && action2 != null)
			{
				m_GuidePointerUp = pointerUpAction;
				action2();
			}
			return flag;
		}
		if (m_ClickDown && btnState == -1)
		{
			if (m_PressInputContext != guideInputContext)
			{
				ReleaseGuidePointer();
				return true;
			}
			if (m_GuideTriggerType != GuideTriggerType.Click)
			{
				ReleaseGuidePointer();
				return flag;
			}
			Action action3 = pointerClickAction;
			Action guidePointerUp = m_GuidePointerUp;
			Action guidePointerExit2 = m_GuidePointerExit;
			CheckHandler clickCheckHandler = m_ClickCheckHandler;
			bool flag2 = bindFaild;
			ClearGuidePointerState();
			guideInputContext.CaptureCompletion(clickCheckHandler);
			if (!guideInputContext.TryAccept("UI/Click", pointerTarget))
			{
				guidePointerUp?.Invoke();
				guidePointerExit2?.Invoke();
				return true;
			}
			if ((bool)this && autoFade && gameObject.activeInHierarchy)
			{
				StartCoroutine(PlayAndStop());
			}
			if (flag2)
			{
				guidePointerUp?.Invoke();
				guidePointerExit2?.Invoke();
				if (guideInputContext.TryComplete("UI/Click", pointerTarget))
				{
					clickCheckHandler?.Invoke();
				}
			}
			else if (flag)
			{
				guidePointerUp?.Invoke();
				if (guideInputContext.HasAccepted("UI/Click", pointerTarget))
				{
					action3?.Invoke();
				}
				guidePointerExit2?.Invoke();
			}
			return flag;
		}
		return flag;
	}

	private IEnumerator PlayAndStop()
	{
		anim.Play(onClickAnimName);
		yield return new UnityEngine.WaitForSeconds((float)anim.GetClipLength(onClickAnimName) / 1000f);
		transform.parent.gameObject.SetActive(value: false);
	}

	public void AddClickCheckHandler(CheckHandler action)
	{
		m_ClickCheckHandler = (CheckHandler)System.Delegate.Combine(m_ClickCheckHandler, action);
	}

	public void RemoveClickCheckHandler(CheckHandler action)
	{
		m_ClickCheckHandler = (CheckHandler)System.Delegate.Remove(m_ClickCheckHandler, action);
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		bool flag = false;
		switch (guideType)
		{
		case GuideType.Rect:
			flag = RectTransformUtility.RectangleContainsScreenPoint(targetArea, sp, eventCamera);
			break;
		case GuideType.Circle:
			flag = Vector2.Distance(sp, m_Center) <= m_Radius;
			break;
		}
		if (m_GuideInputContext != null)
		{
			return HandleGuidePointer(sp, flag);
		}
		if (!GetBtnState(sp, flag, out var btnState))
		{
			if (!m_UseEventTransfer)
			{
				return !flag;
			}
			return true;
		}
		if (flag)
		{
			if (m_UseEventTransfer && !m_PointerIn)
			{
				m_PointerIn = true;
				pointerEnterAction?.Invoke();
			}
			if (m_ClickDown && btnState == -1)
			{
				m_ClickDown = false;
				m_pressStartTime = 0f;
				if (bindFaild)
				{
					if (m_GuideTriggerType == GuideTriggerType.Click)
					{
						OnClickListener();
					}
				}
				else if (m_UseEventTransfer)
				{
					Action action = pointerUpAction;
					Action obj = ((m_GuideTriggerType == GuideTriggerType.Click) ? pointerClickAction : null);
					action?.Invoke();
					obj?.Invoke();
					return true;
				}
			}
			if (!m_ClickDown && btnState == 1)
			{
				m_ClickDown = true;
				m_pressStartTime = Time.unscaledTime;
				if (m_UseEventTransfer)
				{
					pointerDownAciton?.Invoke();
				}
			}
		}
		else if ((m_GuideTriggerType == GuideTriggerType.LongPress || m_GuideTriggerType == GuideTriggerType.TimedLongPress) && m_ClickDown)
		{
			ReleaseLongPressPointer();
		}
		else
		{
			if (!m_ClickDown && m_UseEventTransfer && m_PointerIn)
			{
				m_PointerIn = false;
				pointerExitAction?.Invoke();
			}
			if (m_ClickDown)
			{
				switch (btnState)
				{
				case -1:
					m_ClickDown = false;
					m_pressStartTime = 0f;
					if (m_UseEventTransfer)
					{
						m_PointerIn = false;
						Action action2 = pointerUpAction;
						Action action3 = pointerExitAction;
						action2?.Invoke();
						action3?.Invoke();
						return true;
					}
					break;
				case 1:
					ReleaseGuidePointer();
					return true;
				}
			}
		}
		if (m_UseEventTransfer)
		{
			return true;
		}
		return !flag;
	}

	private bool GetBtnState(Vector2 sp, bool isIn, out int btnState)
	{
		btnState = 0;
		bool flag = false;
		Touchscreen current = Touchscreen.current;
		if (current != null)
		{
			foreach (TouchControl touch in current.touches)
			{
				TouchPressControl press = touch.press;
				if (!press.isPressed && !press.wasReleasedThisFrame)
				{
					continue;
				}
				flag = true;
				if (Vector2.Distance(touch.position.ReadValue(), sp) > 5f)
				{
					continue;
				}
				int num = touch.touchId.ReadValue();
				if (m_trackingFingerId != -1)
				{
					if (num == m_trackingFingerId)
					{
						if (press.wasReleasedThisFrame)
						{
							btnState = -1;
							m_trackingFingerId = -1;
						}
						return true;
					}
				}
				else if (isIn)
				{
					m_trackingFingerId = num;
					if (press.wasPressedThisFrame)
					{
						btnState = 1;
					}
					return true;
				}
			}
		}
		if (flag)
		{
			return false;
		}
		m_trackingFingerId = -1;
		Mouse current3 = Mouse.current;
		if (current3 != null)
		{
			if (current3.leftButton.wasPressedThisFrame)
			{
				btnState = 1;
			}
			else if (current3.leftButton.wasReleasedThisFrame)
			{
				btnState = -1;
			}
		}
		return true;
	}

	private Vector2 WorldToScreenPoints(Canvas canvas, Vector3 world)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, world);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.GetComponent<RectTransform>(), screenPoint, canvas.worldCamera, out var localPoint);
		return localPoint;
	}

	public void TriggerSelectGoForGamepad(GameObject go)
	{
		if (go == null || EventSystem.current == null)
		{
			return;
		}
		GameObject eventHandler = ExecuteEvents.GetEventHandler<Selectable>(go);
		if (eventHandler == null)
		{
			Selectable[] componentsInChildren = go.GetComponentsInChildren<Selectable>();
			foreach (Selectable selectable in componentsInChildren)
			{
				if (selectable.IsInteractable())
				{
					eventHandler = selectable.gameObject;
					break;
				}
			}
		}
		if (eventHandler == null)
		{
			RaycastResults();
			foreach (RaycastResult raycastResult in m_RaycastResults)
			{
				eventHandler = ExecuteEvents.GetEventHandler<Selectable>(raycastResult.gameObject);
				if (eventHandler != null)
				{
					break;
				}
			}
		}
		if (eventHandler != null)
		{
			GuideInputContext guideInputContext = m_GuideInputContext;
			if (guideInputContext == null || guideInputContext.CanInput("UI/Submit", eventHandler))
			{
				EventSystem.current.SetSelectedGameObject(eventHandler);
			}
		}
	}

	public void InitSubmitForGamepad(GameObject go, bool isSelect, bool isAutoSubmit)
	{
		if (go != null && go == m_SubmitGo)
		{
			return;
		}
		m_SubmitGo = ExecuteEvents.GetEventHandler<ISubmitHandler>(go);
		bool flag = isSelect;
		if ((m_SubmitGo != null) & isSelect)
		{
			ILNavigation component = m_SubmitGo.GetComponent<ILNavigation>();
			if (component != null)
			{
				flag = component.IsNavigationEnabled();
			}
		}
		else
		{
			flag = false;
		}
		if (!flag && m_SubmitGo == null && go != null)
		{
			Selectable[] componentsInChildren = go.GetComponentsInChildren<Selectable>();
			foreach (Selectable selectable in componentsInChildren)
			{
				if (selectable is ILNavigation iLNavigation && iLNavigation.IsNavigationEnabled())
				{
					m_SubmitGo = selectable.gameObject;
					if (m_SubmitGo != null)
					{
						break;
					}
				}
			}
		}
		if (m_SubmitGo == null)
		{
			RaycastResults();
			foreach (RaycastResult raycastResult in m_RaycastResults)
			{
				m_SubmitGo = ExecuteEvents.GetEventHandler<ISubmitHandler>(raycastResult.gameObject);
				if (m_SubmitGo != null)
				{
					break;
				}
			}
		}
		if (m_SubmitGo == null)
		{
			return;
		}
		m_Selected = isSelect;
		m_SubmitGo.GetComponent<LGuideVirtualButton>()?.SetGuideInputContext(m_GuideInputContext);
		GuideInputContext guideInputContext = m_GuideInputContext;
		if (guideInputContext != null)
		{
			m_AutoSubmit = isAutoSubmit;
			InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnSubmit);
			InputManager.AddKeyListener(EInputKeyType.ESubmit, OnSubmit);
			if (!isSelect)
			{
				BindSubmitListener();
				guideInputContext.Ready();
				return;
			}
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			guideInputContext.Ready();
			if ((bool)this)
			{
				OnControlSchemeChange(null);
			}
		}
		else if (!isSelect)
		{
			InputManager.AddKeyListener(EInputKeyType.ESubmit, OnSubmit);
		}
		else
		{
			m_SubmitListener = null;
			m_AutoSubmit = isAutoSubmit;
			OnControlSchemeChange(null);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
	}

	private void OnSubmit(bool _)
	{
		if (!InputManager.IsEnableGamePad || m_SubmitGo == null)
		{
			return;
		}
		if (m_SubmitEventData == null)
		{
			m_SubmitEventData = new PointerEventData(EventSystem.current);
		}
		m_SubmitEventData.position = m_Center;
		GameObject submitGo = m_SubmitGo;
		PointerEventData submitEventData = m_SubmitEventData;
		GuideInputContext guideInputContext = m_GuideInputContext;
		guideInputContext?.CaptureCompletion(m_ClickCheckHandler);
		if (guideInputContext == null || !(submitGo.GetComponent<LGuideVirtualButton>() == null) || guideInputContext.TryAccept("UI/Submit", submitGo))
		{
			if (guideInputContext != null && guideInputContext.HasAccepted("UI/Submit", submitGo) && (bool)this && autoFade && gameObject.activeInHierarchy)
			{
				StartCoroutine(PlayAndStop());
			}
			ExecuteEvents.Execute(submitGo, submitEventData, ExecuteEvents.submitHandler);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		if (!m_Selected || !InputManager.IsEnableGamePad || m_SubmitGo == null || EventSystem.current == null || (!m_SubmitInvoke && m_SubmitListener != null))
		{
			return;
		}
		GuideInputContext guideInputContext = m_GuideInputContext;
		if (guideInputContext != null && !guideInputContext.CanInput("UI/Submit", m_SubmitGo))
		{
			m_GuideNavigationPending = true;
		}
		else
		{
			if (!this || m_SubmitGo.GetComponent<ILNavigation>() == null)
			{
				return;
			}
			if (guideInputContext != null)
			{
				m_GuideNavigationPending = false;
				if (m_SubmitListener == null)
				{
					BindSubmitListener();
				}
				if (m_AutoSubmit && EventSystem.current.currentSelectedGameObject == m_SubmitGo)
				{
					OnSubmitListener();
					return;
				}
				GameObject submitGo = m_SubmitGo;
				bool autoSubmit = m_AutoSubmit;
				EventSystem current = EventSystem.current;
				guideInputContext.CaptureCompletion(m_ClickCheckHandler);
				if (!autoSubmit || guideInputContext.TryAccept("UI/Submit", submitGo))
				{
					if (autoSubmit && (bool)this && autoFade && gameObject.activeInHierarchy)
					{
						StartCoroutine(PlayAndStop());
					}
					LuaShitManager.GuideManager.DoAction("setGuideNavigationGo", submitGo, autoSubmit, LuaCallMode.Self);
					if (guideInputContext.IsLive && current != null)
					{
						current.SetSelectedGameObject(submitGo);
					}
				}
			}
			else
			{
				if (m_AutoSubmit && EventSystem.current.currentSelectedGameObject == m_SubmitGo)
				{
					OnSubmitListener();
				}
				else
				{
					LuaShitManager.GuideManager.DoAction("setGuideNavigationGo", m_SubmitGo, m_AutoSubmit, LuaCallMode.Self);
					EventSystem.current.SetSelectedGameObject(m_SubmitGo);
				}
				if (m_SubmitListener == null)
				{
					BindSubmitListener();
				}
			}
		}
	}

	private void BindSubmitListener()
	{
		if (!m_AutoSubmit)
		{
			LButton component = m_SubmitGo.GetComponent<LButton>();
			if (component == null)
			{
				LToggle component2 = m_SubmitGo.GetComponent<LToggle>();
				if (component2 != null)
				{
					m_SubmitListener = (component2.isOn ? component2.off : component2.on);
				}
				else
				{
					LTabItem component3 = m_SubmitGo.GetComponent<LTabItem>();
					if (component3 != null)
					{
						m_SubmitListener = component3.onClick;
					}
				}
			}
			else if (component.onClick != null)
			{
				m_SubmitListener = component.onClick;
			}
		}
		else
		{
			LSelectable component4 = m_SubmitGo.GetComponent<LSelectable>();
			if (component4 != null)
			{
				m_SubmitListener = component4.onSelected;
			}
		}
		m_SubmitInvoke = false;
		if (m_SubmitListener == null)
		{
			return;
		}
		m_SubmitInvoke = true;
		GuideInputContext context = m_GuideInputContext;
		if (context == null)
		{
			m_SubmitListener.AddListener(OnSubmitListener);
			return;
		}
		GameObject target = m_SubmitGo;
		m_GuideSubmitListener = () =>
		{
			if (!context.TryRunAcceptedCompletion("UI/Submit", target) && (bool)this)
			{
				OnSubmitListener();
			}
		};
		m_SubmitListener.AddListener(m_GuideSubmitListener);
	}

	private void OnSubmitListener()
	{
		if (!this)
		{
			return;
		}
		GuideInputContext guideInputContext = m_GuideInputContext;
		GameObject submitGo = m_SubmitGo;
		bool flag = guideInputContext?.HasAccepted("UI/Submit", submitGo) ?? false;
		if (!InputManager.IsEnableGamePad || (!m_SubmitInvoke && m_SubmitListener != null) || (!flag && !IsSubmitPressedForFrame()) || (guideInputContext != null && !guideInputContext.TryComplete("UI/Submit", submitGo)) || !this)
		{
			return;
		}
		if (guideInputContext == null)
		{
			TriggerClickCheck();
			if ((bool)this)
			{
				LuaShitManager.GuideManager.DoAction("setGuideNavigationGo");
				if ((bool)this)
				{
					m_SubmitInvoke = false;
				}
			}
		}
		else
		{
			m_SubmitInvoke = false;
			LuaShitManager.GuideManager.DoAction("setGuideNavigationGo");
			if ((bool)this)
			{
				TriggerClickCheck();
			}
		}
	}

	private void RaycastResults()
	{
		if (m_SubmitEventData == null)
		{
			m_SubmitEventData = new PointerEventData(EventSystem.current);
		}
		m_SubmitEventData.position = m_Center;
		m_SubmitEventData.button = PointerEventData.InputButton.Left;
		m_RaycastResults.Clear();
		if (!(EventSystem.current == null))
		{
			EventSystem.current.RaycastAll(m_SubmitEventData, m_RaycastResults);
		}
	}

	private bool IsSubmitPressedForFrame()
	{
		if (m_AutoSubmit)
		{
			return true;
		}
		if (EventSystem.current != null)
		{
			InputSystemUIInputModule component = EventSystem.current.GetComponent<InputSystemUIInputModule>();
			if (component != null && component.submit != null)
			{
				InputAction action = component.submit.action;
				if (action != null)
				{
					return action.WasPressedThisFrame();
				}
			}
		}
		return false;
	}
}
