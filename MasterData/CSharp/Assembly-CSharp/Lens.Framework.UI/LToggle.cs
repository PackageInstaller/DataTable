using System;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LToggle", 31)]
[RequireComponent(typeof(RectTransform))]
public class LToggle : LSelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement, IUnbindable
{
	private enum ToggleTriggerType
	{
		None,
		Down
	}

	[Serializable]
	public class ToggleEvent : UnityEvent2<bool>
	{
	}

	public static Action<string, string> playAudioProvider;

	[SerializeField]
	private ToggleTriggerType m_triggerAudioType = ToggleTriggerType.Down;

	[SerializeField]
	private string m_eventName;

	[SerializeField]
	private string m_enterEventName;

	[SerializeField]
	private string m_exitEventName;

	public GameObject graphic;

	public GameObject inversGraphic;

	[SerializeField]
	private LToggleGroup m_Group;

	public ToggleEvent onValueChanged = new ToggleEvent();

	[Tooltip("Is the toggle currently on or off?")]
	[SerializeField]
	private bool m_IsOn;

	public UnityEvent2 on = new UnityEvent2();

	public UnityEvent2 off = new UnityEvent2();

	public LToggleGroup group
	{
		get
		{
			return m_Group;
		}
		set
		{
			SetToggleGroup(value, setMemberValue: true);
			UpdateStatus();
		}
	}

	public bool isOn
	{
		get
		{
			return m_IsOn;
		}
		set
		{
			Set(value, sendCallback: false);
		}
	}

	protected LToggle()
	{
	}

	public virtual void Rebuild(CanvasUpdate executing)
	{
	}

	public virtual void LayoutComplete()
	{
	}

	public virtual void GraphicUpdateComplete()
	{
	}

	protected override void OnDestroy()
	{
		ClearBindings();
		base.OnDestroy();
	}

	public void ClearBindings()
	{
		if (m_Group != null)
		{
			m_Group.EnsureValidState();
		}
		onValueChanged.RemoveAllListeners();
		on.RemoveAllListeners();
		off.RemoveAllListeners();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		SetToggleGroup(m_Group, setMemberValue: false);
	}

	protected override void OnDisable()
	{
		SetToggleGroup(null, setMemberValue: false);
		base.OnDisable();
	}

	private void SetToggleGroup(LToggleGroup newGroup, bool setMemberValue)
	{
		bool sendCallback = m_Group != newGroup;
		if (m_Group != null)
		{
			m_Group.UnregisterToggle(this);
		}
		if (setMemberValue)
		{
			m_Group = newGroup;
		}
		if (newGroup != null && IsActive())
		{
			newGroup.RegisterToggle(this);
		}
		if (newGroup != null && isOn && IsActive())
		{
			newGroup.NotifyToggleOn(this, sendCallback);
		}
	}

	public void SetIsOnWithoutNotify(bool value)
	{
		Set(value, sendCallback: false);
	}

	public void Set(bool value, bool sendCallback = true)
	{
		if (m_IsOn != value)
		{
			m_IsOn = value;
			if (m_Group != null && IsActive() && (m_IsOn || (!m_Group.AnyTogglesOn() && !m_Group.allowSwitchOff)))
			{
				m_IsOn = true;
				m_Group.NotifyToggleOn(this, sendCallback);
			}
			UpdateStatus();
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Toggle.value", this);
				onValueChanged.Invoke(m_IsOn);
			}
		}
	}

	public void UpdateStatus()
	{
		if (m_IsOn)
		{
			on.Invoke();
		}
		else
		{
			off.Invoke();
		}
		if (graphic != null)
		{
			graphic.SetActive(m_IsOn);
		}
		if (inversGraphic != null)
		{
			inversGraphic.SetActive(!m_IsOn);
		}
	}

	protected override void Start()
	{
		UpdateStatus();
	}

	private void InternalToggle()
	{
		if ((!(m_Group != null) || group.allowUISwitchOff || !isOn) && IsActive() && IsInteractable())
		{
			Set(!isOn);
		}
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			InternalToggle();
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		TryPlayDownAudio();
		InternalToggle();
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (m_triggerAudioType == ToggleTriggerType.Down)
		{
			playAudioProvider?.Invoke("toggleDownAudio", m_eventName);
		}
		base.OnPointerDown(eventData);
	}

	public void TryPlayDownAudio()
	{
		if (m_triggerAudioType == ToggleTriggerType.Down)
		{
			playAudioProvider?.Invoke("toggleDownAudio", m_eventName);
		}
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		playAudioProvider?.Invoke("toggleEnterAudio", m_enterEventName);
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		base.OnPointerExit(eventData);
		playAudioProvider?.Invoke("toggleExitAudio", m_exitEventName);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		if (InputManager.IsEnableGamePad && m_ShouldAutoSubmitAfterNavigate && !UIPageAreaStateMachine.instance.isPopping)
		{
			TryPlayDownAudio();
			InternalToggle();
		}
	}
}
