using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LButton", 30)]
public class LButton : LSelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, IUnbindable
{
	[Serializable]
	public class ButtonClickedEvent : UnityEvent2
	{
	}

	[Serializable]
	public class ButtonDoubleClickedEvent : UnityEvent2
	{
	}

	[Serializable]
	public class ButtonLongClickedEvent : UnityEvent2
	{
		private ButtonUpdateEvent m_UpdateEvent;

		public ButtonLongClickedEvent()
		{
		}

		public new void AddListener(UnityAction call)
		{
			AddEventListener(call);
		}

		public new void RemoveListener(UnityAction call)
		{
			RemoveEventListener(call);
		}

		public new void RemoveAllListeners()
		{
			RemoveAllEventListeners();
		}

		public ButtonLongClickedEvent(ButtonSharedContainer container, Action callBack)
		{
			m_UpdateEvent = new ButtonUpdateEvent(callBack, container);
		}

		private void AddEventListener(UnityAction call)
		{
			m_UpdateEvent?.AddEventListener();
			base.AddListener(call);
		}

		private void RemoveEventListener(UnityAction call)
		{
			m_UpdateEvent?.RemoveEventListener();
			base.RemoveListener(call);
		}

		private void RemoveAllEventListeners()
		{
			m_UpdateEvent?.RemoveAllEventListeners();
			base.RemoveAllListeners();
		}
	}

	[Serializable]
	public class ButtonLongPressedEvent : UnityEvent2
	{
		private ButtonUpdateEvent m_UpdateEvent;

		public ButtonLongPressedEvent()
		{
		}

		public new void AddListener(UnityAction call)
		{
			AddEventListener(call);
		}

		public new void RemoveListener(UnityAction call)
		{
			RemoveEventListener(call);
		}

		public new void RemoveAllListeners()
		{
			RemoveAllEventListeners();
		}

		public ButtonLongPressedEvent(ButtonSharedContainer container, Action callBack)
		{
			m_UpdateEvent = new ButtonUpdateEvent(callBack, container);
		}

		private void AddEventListener(UnityAction call)
		{
			m_UpdateEvent?.AddEventListener();
			base.AddListener(call);
		}

		private void RemoveEventListener(UnityAction call)
		{
			m_UpdateEvent?.RemoveEventListener();
			base.RemoveListener(call);
		}

		private void RemoveAllEventListeners()
		{
			m_UpdateEvent?.RemoveAllEventListeners();
			base.RemoveAllListeners();
		}
	}

	[Serializable]
	public class ButtonDownEvent : UnityEvent2
	{
	}

	[Serializable]
	public class ButtonUpEvent : UnityEvent2
	{
	}

	[Serializable]
	public class ButtonInteractiveChangeEvent : UnityEvent2
	{
	}

	[SerializeField]
	public class ButtonPointerExitEvent : UnityEvent2
	{
	}

	[SerializeField]
	public class ButtonPointerEnterEvent : UnityEvent2
	{
	}

	[Serializable]
	private struct ButtonTextControlData
	{
		public bool Enable;

		public LTextColorStyle ColorStyle;
	}

	public class ButtonSharedContainer
	{
		public int m_Count;
	}

	private class ButtonUpdateEvent
	{
		private ButtonSharedContainer m_EventNumber;

		private Action m_UpdateAction;

		public ButtonUpdateEvent(Action updateAction, ButtonSharedContainer container)
		{
			m_EventNumber = container;
			m_UpdateAction = updateAction;
		}

		public void AddEventListener()
		{
			m_EventNumber.m_Count++;
			if (m_EventNumber.m_Count == 1)
			{
				UpdateSource.AddUpdateEventHandler(m_UpdateAction, LButtonDef.C_BUTTON);
			}
		}

		public void RemoveEventListener()
		{
			m_EventNumber.m_Count--;
			if (m_EventNumber.m_Count <= 0)
			{
				UpdateSource.RemoveUpdateEventHandler(m_UpdateAction);
			}
		}

		public void RemoveAllEventListeners()
		{
			if (m_EventNumber.m_Count != 0)
			{
				m_EventNumber.m_Count = 0;
				UpdateSource.RemoveUpdateEventHandler(m_UpdateAction);
			}
		}
	}

	[Serializable]
	public struct ScaleTweenStateConfig
	{
		public bool enabled;

		public float targetScale;

		public float duration;

		public AnimationCurve curve;
	}

	[Serializable]
	public struct ScaleTweenInfo
	{
		public Transform scaleTran;

		public bool shouldTween;

		public ScaleTweenStateConfig downConfig;

		public ScaleTweenStateConfig upConfig;

		public ScaleTweenStateConfig hoverConfig;
	}

	[Serializable]
	public struct ColorTweenInfo
	{
		public bool shouldTween;

		public bool instant;

		public float tweenDruation;

		public Color tweenColor;
	}

	private enum ScaleTweenState
	{
		Down,
		Up,
		Hover
	}

	private enum YButtonState
	{
		Up,
		Over,
		Down,
		DisableInteractive
	}

	public static bool GlobalLongInteractable = true;

	public static bool GlobalMutexEnabled = true;

	public static float GlobalMutexDuration = 0.1f;

	private static bool s_isButtonLocked = false;

	private static float s_mutexEndTime = 0f;

	private static LButton s_currentLockedButton = null;

	private static LButtonMuteType s_currentLockedGroup = LButtonMuteType.NONE;

	public static Action<string, string> playAudioProvider;

	[SerializeField]
	private float m_DoubleTime = 0.3f;

	[SerializeField]
	private float m_LongClickTime = 0.4f;

	[SerializeField]
	private float m_LongPressTime = 0.4f;

	[SerializeField]
	private float m_LongIntervalTime = 0.1f;

	[SerializeField]
	protected bool m_IgnoreMutex;

	[SerializeField]
	protected LButtonMuteType m_MutexGroup;

	[SerializeField]
	private string m_eventName;

	[SerializeField]
	public LTriggerAudioType m_triggerAudioType = LTriggerAudioType.CLICK;

	[SerializeField]
	private string m_enterEventName;

	[SerializeField]
	private string m_exitEventName;

	[SerializeField]
	private ButtonClickedEvent m_OnClick = new ButtonClickedEvent();

	[SerializeField]
	private ButtonDoubleClickedEvent m_OnDoubleClick = new ButtonDoubleClickedEvent();

	[SerializeField]
	private ButtonLongClickedEvent m_OnLongClick;

	[SerializeField]
	private ButtonLongPressedEvent m_OnLongPress;

	[SerializeField]
	private ButtonDownEvent m_OnDown = new ButtonDownEvent();

	[SerializeField]
	private ButtonUpEvent m_OnUp = new ButtonUpEvent();

	[SerializeField]
	private ButtonInteractiveChangeEvent m_OnInteractiveChange = new ButtonInteractiveChangeEvent();

	[SerializeField]
	private ButtonPointerExitEvent m_OnPointerExit = new ButtonPointerExitEvent();

	[SerializeField]
	private ButtonPointerEnterEvent m_OnPointerEnter = new ButtonPointerEnterEvent();

	protected Vector3 rawScale;

	protected Color rawColor;

	[SerializeField]
	private bool m_EnableButtonStateTextColor;

	[SerializeField]
	private LTextColorStyle[] m_ButtonStateTextColorStyles;

	private ButtonSharedContainer m_ButtonSharedContainer = new ButtonSharedContainer();

	private bool lastIsInteractable;

	[SerializeField]
	private bool m_ClickThrough;

	[SerializeField]
	public ScaleTweenInfo m_ScaleTweenInfo;

	private bool m_IsScalePointerDown;

	private Coroutine m_ScaleTweenCoroutine;

	protected float m_firstClickTime;

	protected float m_secondClickTime;

	protected float m_firstPressTimeForClick;

	protected bool m_isLongClick;

	protected float m_firstPressTimeForPress;

	protected int m_pressCount;

	protected bool m_isFouces;

	protected bool m_isInBtn = true;

	private bool m_isPointerOver;

	private bool m_isNavSelected;

	[SerializeField]
	private LText m_Text;

	public ButtonClickedEvent onClick
	{
		get
		{
			return m_OnClick;
		}
		set
		{
			m_OnClick = value;
		}
	}

	public ButtonDoubleClickedEvent onDoubleClick
	{
		get
		{
			return m_OnDoubleClick;
		}
		set
		{
			m_OnDoubleClick = value;
		}
	}

	public ButtonLongClickedEvent onLongClick
	{
		get
		{
			return m_OnLongClick;
		}
		set
		{
			m_OnLongClick = value;
		}
	}

	public ButtonLongPressedEvent onLongPress
	{
		get
		{
			return m_OnLongPress;
		}
		set
		{
			m_OnLongPress = value;
		}
	}

	public ButtonDownEvent onDown
	{
		get
		{
			return m_OnDown;
		}
		set
		{
			m_OnDown = value;
		}
	}

	public ButtonUpEvent onUp
	{
		get
		{
			return m_OnUp;
		}
		set
		{
			m_OnUp = value;
		}
	}

	public ButtonInteractiveChangeEvent onInteractiveChange
	{
		get
		{
			return m_OnInteractiveChange;
		}
		set
		{
			m_OnInteractiveChange = value;
		}
	}

	public ButtonPointerExitEvent onPointerExit
	{
		get
		{
			return m_OnPointerExit;
		}
		set
		{
			m_OnPointerExit = value;
		}
	}

	public ButtonPointerEnterEvent onPointerEnter
	{
		get
		{
			return m_OnPointerEnter;
		}
		set
		{
			m_OnPointerEnter = value;
		}
	}

	private bool IsHoverHighlighted
	{
		get
		{
			if (!m_isPointerOver)
			{
				return m_isNavSelected;
			}
			return true;
		}
	}

	protected bool shouldClick
	{
		get
		{
			if (m_OnClick.GetPersistentEventCount() <= 0)
			{
				return m_OnClick.GetListenerCount() > 0;
			}
			return true;
		}
	}

	protected bool shouldDoubleClick
	{
		get
		{
			if (m_OnDoubleClick.GetPersistentEventCount() > 0 || m_OnDoubleClick.GetListenerCount() > 0)
			{
				return m_DoubleTime > 0f;
			}
			return false;
		}
	}

	protected bool shouldLongClick
	{
		get
		{
			if (GlobalLongInteractable && (m_OnLongClick.GetPersistentEventCount() > 0 || m_OnLongClick.GetListenerCount() > 0))
			{
				return m_LongClickTime > 0f;
			}
			return false;
		}
	}

	protected bool shouldLongPress
	{
		get
		{
			if (GlobalLongInteractable && (m_OnLongPress.GetPersistentEventCount() > 0 || m_OnLongPress.GetListenerCount() > 0))
			{
				return m_LongPressTime > 0f;
			}
			return false;
		}
	}

	internal bool CanLongPressForGuide
	{
		get
		{
			if (GlobalLongInteractable)
			{
				return m_LongPressTime > 0f;
			}
			return false;
		}
	}

	private bool m_IsMutex
	{
		get
		{
			if (!m_IgnoreMutex)
			{
				return m_MutexGroup == LButtonMuteType.NONE;
			}
			return false;
		}
	}

	public static bool IsButtonLocked(LButton button)
	{
		if (!GlobalMutexEnabled)
		{
			return false;
		}
		if (s_isButtonLocked && Time.unscaledTime >= s_mutexEndTime)
		{
			s_isButtonLocked = false;
			s_currentLockedButton = null;
			s_currentLockedGroup = LButtonMuteType.NONE;
		}
		if (button != null && button.m_IgnoreMutex && button.m_MutexGroup == LButtonMuteType.NONE)
		{
			return false;
		}
		if (button != null && s_currentLockedButton == button)
		{
			return false;
		}
		if (button != null && button.m_IgnoreMutex && button.m_MutexGroup != LButtonMuteType.NONE && button.m_MutexGroup == s_currentLockedGroup)
		{
			return false;
		}
		if (s_isButtonLocked)
		{
			_ = s_currentLockedButton != null;
		}
		return s_isButtonLocked;
	}

	public static void LockButton(LButton sourceButton, float duration = -1f)
	{
		if (GlobalMutexEnabled)
		{
			s_isButtonLocked = true;
			s_currentLockedButton = sourceButton;
			s_currentLockedGroup = ((sourceButton != null) ? sourceButton.m_MutexGroup : LButtonMuteType.NONE);
			if (duration > 0f)
			{
				s_mutexEndTime = Time.unscaledTime + duration;
			}
			else if (duration == -1f)
			{
				s_mutexEndTime = float.MaxValue;
			}
		}
	}

	public static void LockAllButtons(float duration = -1f)
	{
		s_isButtonLocked = true;
		s_currentLockedButton = null;
		s_currentLockedGroup = LButtonMuteType.NONE;
		if (duration > 0f)
		{
			s_mutexEndTime = Time.unscaledTime + duration;
		}
		else if (duration == -1f)
		{
			s_mutexEndTime = float.MaxValue;
		}
	}

	public static void UnlockButton()
	{
		s_isButtonLocked = false;
		s_mutexEndTime = 0f;
		s_currentLockedButton = null;
		s_currentLockedGroup = LButtonMuteType.NONE;
	}

	protected override void Awake()
	{
		base.Awake();
		UpdateRawScale();
		UpdateRawColor();
		m_OnLongClick = new ButtonLongClickedEvent(m_ButtonSharedContainer, UpdateFunc);
		m_OnLongPress = new ButtonLongPressedEvent(m_ButtonSharedContainer, UpdateFunc);
	}

	protected override void OnDestroy()
	{
		ClearBindings();
	}

	public void ClearBindings()
	{
		m_OnLongClick?.RemoveAllListeners();
		m_OnLongPress?.RemoveAllListeners();
		m_OnClick?.RemoveAllListeners();
		m_OnDown?.RemoveAllListeners();
		m_OnUp?.RemoveAllListeners();
		m_OnPointerEnter?.RemoveAllListeners();
		m_OnPointerExit?.RemoveAllListeners();
		m_OnInteractiveChange?.RemoveAllListeners();
	}

	public virtual void UpdateRawScale()
	{
		if (m_ScaleTweenInfo.scaleTran != null)
		{
			rawScale = m_ScaleTweenInfo.scaleTran.localScale;
		}
		else
		{
			rawScale = transform.localScale;
		}
	}

	public virtual void UpdateRawColor()
	{
		if (targetGraphic != null)
		{
			rawColor = targetGraphic.color;
		}
	}

	public override bool IsInteractable()
	{
		bool flag = base.IsInteractable();
		if (lastIsInteractable != flag)
		{
			lastIsInteractable = flag;
		}
		return flag;
	}

	protected virtual void OnInteractableChange(bool isInteractable)
	{
		RefreshButtonTextStyle(YButtonState.Up);
		m_OnInteractiveChange?.Invoke();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		RefreshButtonTextStyle(YButtonState.Up);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		StopAllCoroutines();
		m_ScaleTweenCoroutine = null;
		m_IsScalePointerDown = false;
		m_firstPressTimeForPress = 0f;
		m_firstPressTimeForClick = 0f;
		m_pressCount = 0;
		m_isFouces = false;
		m_isPointerOver = false;
		m_isNavSelected = false;
		if (m_ScaleTweenInfo.shouldTween)
		{
			if (m_ScaleTweenInfo.scaleTran != null)
			{
				m_ScaleTweenInfo.scaleTran.localScale = rawScale;
			}
			else
			{
				transform.localScale = rawScale;
			}
		}
	}

	protected LButton()
	{
		m_ScaleTweenInfo.shouldTween = true;
		m_ScaleTweenInfo.downConfig = new ScaleTweenStateConfig
		{
			enabled = true,
			targetScale = 0.98f,
			duration = 0.033f,
			curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f)
		};
		m_ScaleTweenInfo.upConfig = new ScaleTweenStateConfig
		{
			enabled = true,
			targetScale = 1f,
			duration = 0.066f,
			curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f)
		};
		m_ScaleTweenInfo.hoverConfig = new ScaleTweenStateConfig
		{
			enabled = false,
			targetScale = 1.02f,
			duration = 0.033f,
			curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f)
		};
	}

	public override void SetNavigateHighlighted(bool highlighted)
	{
		NotifyNavSelected(highlighted);
	}

	private void PlayHighlightEnterAudio()
	{
		if (AppConfigManager.IsPcPlatformForUI && Application.isFocused)
		{
			playAudioProvider?.Invoke("buttonEnterAudio", m_enterEventName);
		}
	}

	private void PlayHighlightExitAudio()
	{
		if (AppConfigManager.IsPcPlatformForUI && Application.isFocused)
		{
			playAudioProvider?.Invoke("buttonExitAudio", m_exitEventName);
		}
	}

	private void ApplyHighlightEnter()
	{
		if (!AppConfigManager.IsPcPlatformForUI || Application.isFocused)
		{
			RefreshButtonTextStyle(YButtonState.Over);
			m_isInBtn = true;
			PlayHighlightEnterAudio();
			if (!m_IsScalePointerDown)
			{
				ScaleTween(ScaleTweenState.Hover);
			}
			onPointerEnter.Invoke();
		}
	}

	private void ApplyHighlightExit()
	{
		if (!AppConfigManager.IsPcPlatformForUI || Application.isFocused)
		{
			RefreshButtonTextStyle(YButtonState.Up);
			m_isInBtn = false;
			PlayHighlightExitAudio();
			if (!m_IsScalePointerDown)
			{
				ScaleTween(ScaleTweenState.Up);
			}
			onPointerExit.Invoke();
		}
	}

	private void NotifyPointerOver(bool isOver)
	{
		if (m_isPointerOver != isOver)
		{
			bool isHoverHighlighted = IsHoverHighlighted;
			m_isPointerOver = isOver;
			if (!isHoverHighlighted && IsHoverHighlighted)
			{
				ApplyHighlightEnter();
			}
			else if (isHoverHighlighted && !IsHoverHighlighted)
			{
				ApplyHighlightExit();
			}
		}
	}

	private void NotifyNavSelected(bool isSelected)
	{
		if (m_isNavSelected == isSelected)
		{
			return;
		}
		bool isNavSelected = m_isNavSelected;
		m_isNavSelected = isSelected;
		if (m_isPointerOver)
		{
			if (isSelected && !isNavSelected)
			{
				ApplyHighlightEnter();
			}
			else if (!isSelected & isNavSelected)
			{
				PlayHighlightExitAudio();
			}
		}
		else if (!isNavSelected && m_isNavSelected)
		{
			ApplyHighlightEnter();
		}
		else if (isNavSelected && !m_isNavSelected)
		{
			ApplyHighlightExit();
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (!AppConfigManager.IsPcPlatformForUI || Application.isFocused)
		{
			base.OnPointerEnter(eventData);
			if (m_pressCount > 0)
			{
				m_isFouces = true;
			}
			NotifyPointerOver(isOver: true);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		base.OnPointerExit(eventData);
		if (m_firstPressTimeForPress != 0f)
		{
			OnPointerUp(eventData);
		}
		NotifyPointerOver(isOver: false);
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
		if (IsActive() && IsInteractable() && ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this)))
		{
			if (shouldLongClick)
			{
				m_firstPressTimeForClick = Time.unscaledTime;
			}
			if (shouldLongPress)
			{
				m_firstPressTimeForPress = Time.unscaledTime;
				m_isFouces = true;
			}
			OnDown();
			m_IsScalePointerDown = true;
			ScaleTween(ScaleTweenState.Down);
		}
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
		if (m_firstPressTimeForClick != 0f)
		{
			m_firstPressTimeForClick = 0f;
			m_isLongClick = false;
		}
		if (m_firstPressTimeForPress != 0f)
		{
			m_firstPressTimeForPress = 0f;
			m_pressCount = 0;
			m_isFouces = false;
		}
		OnUp();
		m_IsScalePointerDown = false;
		ScaleTween(ScaleTweenState.Up);
	}

	private void ScaleTween(ScaleTweenState state)
	{
		if (!IsInteractable() || !m_ScaleTweenInfo.shouldTween)
		{
			return;
		}
		bool checkHoverAfter = false;
		ScaleTweenStateConfig config;
		switch (state)
		{
		default:
			return;
		case ScaleTweenState.Down:
			config = m_ScaleTweenInfo.downConfig;
			break;
		case ScaleTweenState.Up:
			config = m_ScaleTweenInfo.upConfig;
			checkHoverAfter = true;
			break;
		case ScaleTweenState.Hover:
			config = m_ScaleTweenInfo.hoverConfig;
			break;
		}
		if (config.enabled)
		{
			if (m_ScaleTweenCoroutine != null)
			{
				StopCoroutine(m_ScaleTweenCoroutine);
			}
			m_ScaleTweenCoroutine = StartCoroutine(DoScaleTween(config, checkHoverAfter));
		}
	}

	private float GetCurrentScaleFactor()
	{
		Transform transform = ((m_ScaleTweenInfo.scaleTran != null) ? m_ScaleTweenInfo.scaleTran : base.transform);
		if (!(rawScale.x > 0f))
		{
			return 1f;
		}
		return transform.localScale.x / rawScale.x;
	}

	private IEnumerator DoScaleTween(ScaleTweenStateConfig config, bool checkHoverAfter)
	{
		if (checkHoverAfter && m_isInBtn && m_ScaleTweenInfo.hoverConfig.enabled)
		{
			ScaleTween(ScaleTweenState.Hover);
			yield break;
		}
		float from = GetCurrentScaleFactor();
		float to = config.targetScale;
		float duration = Mathf.Max(config.duration, 0.001f);
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.unscaledDeltaTime;
			float num = Mathf.Clamp01(elapsed / duration);
			float t = ((config.curve != null && config.curve.length > 0) ? config.curve.Evaluate(num) : num);
			SetScale(Mathf.Lerp(from, to, t));
			yield return null;
		}
		SetScale(to);
		m_ScaleTweenCoroutine = null;
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !IsInteractable() || ((!m_IgnoreMutex || m_MutexGroup != LButtonMuteType.NONE) && IsButtonLocked(this)))
		{
			return;
		}
		if (m_firstClickTime > 0f)
		{
			m_secondClickTime = eventData.clickTime;
			if (m_secondClickTime - m_firstClickTime <= m_DoubleTime)
			{
				OnDoubleClick();
				m_firstClickTime = 0f;
				m_secondClickTime = 0f;
				return;
			}
			m_firstClickTime = 0f;
			m_secondClickTime = 0f;
		}
		if (shouldDoubleClick)
		{
			m_firstClickTime = eventData.clickTime;
		}
		else if (m_isLongClick)
		{
			OnLongClick();
			m_isLongClick = false;
		}
		else
		{
			OnClick();
		}
		if (!m_ClickThrough)
		{
			return;
		}
		PointerEventData eventData2 = new PointerEventData(EventSystem.current)
		{
			position = eventData.position
		};
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData2, list);
		foreach (RaycastResult item in list)
		{
			if (!(item.gameObject == gameObject))
			{
				LButton component = item.gameObject.GetComponent<LButton>();
				if (component != null)
				{
					component.onClick.Invoke();
					break;
				}
			}
		}
	}

	private void UpdateFunc()
	{
		if (m_firstClickTime > 0f && Time.unscaledTime - m_firstClickTime > m_DoubleTime)
		{
			if (m_isLongClick)
			{
				OnLongClick();
				m_isLongClick = false;
			}
			else
			{
				OnClick();
			}
			m_firstClickTime = 0f;
		}
		if (m_firstPressTimeForClick > 0f && Time.unscaledTime - m_firstPressTimeForClick >= m_LongClickTime)
		{
			m_isLongClick = true;
			m_firstPressTimeForClick = 0f;
		}
		if (!(m_firstPressTimeForPress > 0f))
		{
			return;
		}
		float num = Time.unscaledTime - m_firstPressTimeForPress;
		if (m_pressCount == 0)
		{
			if (num >= m_LongPressTime)
			{
				m_pressCount++;
				OnLongPress();
			}
		}
		else if (num >= m_LongPressTime + m_LongIntervalTime * (float)m_pressCount)
		{
			m_pressCount++;
			if (m_isFouces)
			{
				OnLongPress();
			}
		}
	}

	private void AddUIInputEvent(UnityEvent2 action, bool isMutex)
	{
		if (InputManager.UseActionMutexGroup)
		{
			InputManager.AddUIInputEvent(action, isMutex);
		}
		else
		{
			InputManager.AddUIInputEvent(action);
		}
	}

	public void TryPlayAudio(LTriggerAudioType targetAudioType)
	{
		if (m_triggerAudioType == targetAudioType)
		{
			string text = targetAudioType switch
			{
				LTriggerAudioType.DOWN => "buttonDownAudio", 
				LTriggerAudioType.CLICK => "buttonClickAudio", 
				LTriggerAudioType.DOUBLE_CLICK => "buttonDoubleClickAudio", 
				LTriggerAudioType.LONG_CLICK => "buttonLongClickAudio", 
				LTriggerAudioType.LONG_PRESS => "buttonLongPressAudio", 
				LTriggerAudioType.UP => "buttonUpAudio", 
				_ => null, 
			};
			if (text != null)
			{
				playAudioProvider?.Invoke(text, m_eventName);
			}
		}
	}

	private void OnClick()
	{
		TryPlayAudio(LTriggerAudioType.CLICK);
		if ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this))
		{
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnClick, m_IsMutex);
		}
	}

	private void OnDoubleClick()
	{
		TryPlayAudio(LTriggerAudioType.DOUBLE_CLICK);
		if ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this))
		{
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnDoubleClick, m_IsMutex);
		}
	}

	private void OnLongClick()
	{
		TryPlayAudio(LTriggerAudioType.LONG_CLICK);
		if ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this))
		{
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnLongClick, m_IsMutex);
		}
	}

	private void OnLongPress()
	{
		TryPlayAudio(LTriggerAudioType.LONG_PRESS);
		if ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this))
		{
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnLongPress, m_IsMutex);
		}
	}

	private void OnDown()
	{
		TryPlayAudio(LTriggerAudioType.DOWN);
		RefreshButtonTextStyle(YButtonState.Down);
		if ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this))
		{
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnDown, m_IsMutex);
		}
	}

	private void OnUp()
	{
		TryPlayAudio(LTriggerAudioType.UP);
		RefreshButtonTextStyle(YButtonState.Over);
		if ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this))
		{
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnUp, m_IsMutex);
		}
	}

	private void SetScale(float f)
	{
		if (m_ScaleTweenInfo.scaleTran != null)
		{
			m_ScaleTweenInfo.scaleTran.localScale = new Vector3(rawScale.x * f, rawScale.y * f, 1f);
		}
		else
		{
			transform.localScale = new Vector3(rawScale.x * f, rawScale.y * f, 1f);
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		TryPlayAudio(LTriggerAudioType.CLICK);
		TryPlayAudio(LTriggerAudioType.UP);
		TryPlayAudio(LTriggerAudioType.DOWN);
		Press();
		if (IsActive() && IsInteractable() && ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this)))
		{
			ScaleTween(ScaleTweenState.Down);
			DoStateTransition(SelectionState.Pressed, instant: false);
			StartCoroutine(OnFinishSubmit());
		}
	}

	private void Press()
	{
		if (IsActive() && IsInteractable() && ((m_IgnoreMutex && m_MutexGroup == LButtonMuteType.NONE) || !IsButtonLocked(this)))
		{
			UISystemProfilerApi.AddMarker("Button.onClick", this);
			LockButton(this, GlobalMutexDuration);
			AddUIInputEvent(m_OnClick, m_IsMutex);
		}
	}

	private IEnumerator OnFinishSubmit()
	{
		float fadeTime = colors.fadeDuration;
		float elapsedTime = 0f;
		while (elapsedTime < fadeTime)
		{
			elapsedTime += Time.unscaledDeltaTime;
			yield return null;
		}
		ScaleTween(ScaleTweenState.Up);
		DoStateTransition(currentSelectionState, instant: false);
	}

	public void BindInputKeyToSimulateClick(EInputKeyType targetInputKey)
	{
		InputManager.AddKeyListener(targetInputKey, OnInputActionTrigger_Click);
	}

	public void UnbindInputKeyToSimulateClick(EInputKeyType targetInputKey)
	{
		InputManager.RemoveKeyListener(targetInputKey, OnInputActionTrigger_Click);
	}

	public void BindInputKeyToSimulateDown(EInputKeyType targetInputKey)
	{
		InputManager.AddKeyListener(targetInputKey, OnInputActionTrigger_Down);
	}

	public void UnbindInputKeyToSimulateDown(EInputKeyType targetInputKey)
	{
		InputManager.RemoveKeyListener(targetInputKey, OnInputActionTrigger_Down);
	}

	public void BindInputKeyToSimulateUp(EInputKeyType targetInputKey)
	{
		InputManager.AddKeyListener(targetInputKey, OnInputActionTrigger_Up);
	}

	public void UnbindInputKeyToSimulateUp(EInputKeyType targetInputKey)
	{
		InputManager.RemoveKeyListener(targetInputKey, OnInputActionTrigger_Up);
	}

	private void OnInputActionTrigger_Click(bool isPress)
	{
		if (isPress && InputManager.IsEnableGamePad)
		{
			SimulateClick();
		}
	}

	private void OnInputActionTrigger_Down(bool isPress)
	{
		if (isPress && InputManager.IsEnableGamePad)
		{
			SimulateDown();
		}
	}

	private void OnInputActionTrigger_Up(bool isPress)
	{
		if (!isPress && InputManager.IsEnableGamePad)
		{
			SimulateUp();
		}
	}

	public void SimulateClick()
	{
		if (IsActive() && IsInteractable())
		{
			TryPlayAudio(LTriggerAudioType.CLICK);
			ScaleTween(ScaleTweenState.Down);
			DoStateTransition(SelectionState.Pressed, instant: false);
			StartCoroutine(OnFinishSubmit());
		}
	}

	public void SimulateDown()
	{
		if (IsActive() && IsInteractable())
		{
			TryPlayAudio(LTriggerAudioType.DOWN);
			ScaleTween(ScaleTweenState.Down);
			DoStateTransition(SelectionState.Pressed, instant: false);
		}
	}

	public void SimulateUp()
	{
		if (IsActive() && IsInteractable())
		{
			TryPlayAudio(LTriggerAudioType.UP);
			ScaleTween(ScaleTweenState.Up);
			DoStateTransition(currentSelectionState, instant: false);
		}
	}

	public void PerformClick()
	{
		SimulateClick();
		onClick?.Invoke();
	}

	private void RefreshButtonTextStyle(YButtonState state)
	{
		LText text = m_Text;
		if (!m_EnableButtonStateTextColor || text == null)
		{
			return;
		}
		if (!IsInteractable())
		{
			LTextColorStyle buttonStateColorStyle = GetButtonStateColorStyle(YButtonState.DisableInteractive, lookUpAValidStyle: false);
			if (buttonStateColorStyle != null)
			{
				ApplyButtonTextColor(buttonStateColorStyle, m_Text);
				return;
			}
			state = YButtonState.Up;
		}
		LTextColorStyle buttonStateColorStyle2 = GetButtonStateColorStyle(state, lookUpAValidStyle: true);
		ApplyButtonTextColor(buttonStateColorStyle2, m_Text);
	}

	private void ApplyButtonTextColor(LTextColorStyle colorStyle, LText text)
	{
		if (colorStyle != null)
		{
			colorStyle.Apply(text);
		}
	}

	private LTextColorStyle GetButtonStateColorStyle(YButtonState state, bool lookUpAValidStyle)
	{
		int num = Math.Max(0, Math.Min((int)state, m_ButtonStateTextColorStyles.Length));
		if (!lookUpAValidStyle)
		{
			return m_ButtonStateTextColorStyles[num];
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			if (m_ButtonStateTextColorStyles[num2] != null)
			{
				return m_ButtonStateTextColorStyles[num2];
			}
		}
		return null;
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		if (InputManager.IsEnableGamePad)
		{
			NotifyNavSelected(isSelected: true);
		}
		if (InputManager.IsEnableGamePad && m_ShouldAutoSubmitAfterNavigate && !UIPageAreaStateMachine.instance.isPopping)
		{
			OnSubmit(null);
		}
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		NotifyNavSelected(isSelected: false);
		base.OnDeselect(eventData);
	}
}
