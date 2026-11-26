using System;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LTabItem : LSelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	public class TabClickedEvent : UnityEvent2
	{
	}

	private enum ToggleTriggerType
	{
		None,
		Down
	}

	[SerializeField]
	private bool m_IgnoreMutex;

	[SerializeField]
	[FormerlySerializedAs("id")]
	private int m_id;

	[SerializeField]
	private LTabGroup m_group;

	private bool m_isOn;

	public GameObject viewOn;

	public GameObject viewOn1;

	public GameObject viewOff;

	[SerializeField]
	private TabClickedEvent m_OnClick = new TabClickedEvent();

	public static Action<string, string> playAudioProvider;

	[SerializeField]
	private ToggleTriggerType m_triggerAudioType = ToggleTriggerType.Down;

	[SerializeField]
	private string m_eventName;

	[SerializeField]
	private string m_enterAudioName;

	[SerializeField]
	private string m_exitAudioName;

	public int id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
			if ((bool)m_group)
			{
				isOn = m_group.SelectedId == m_id;
			}
		}
	}

	public LTabGroup Group
	{
		get
		{
			return m_group;
		}
		set
		{
			if (m_group != value)
			{
				SetTabGroup(value, setMemberValue: true);
			}
		}
	}

	public bool isOn
	{
		get
		{
			return m_isOn;
		}
		set
		{
			SetIsOn(value);
		}
	}

	public TabClickedEvent onClick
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

	public event Action<bool> onViewUpdate;

	protected override void OnEnable()
	{
		base.OnEnable();
		SetTabGroup(m_group, setMemberValue: false);
		UpdateView();
	}

	protected override void OnDisable()
	{
		SetTabGroup(null, setMemberValue: false);
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		m_OnClick?.RemoveAllListeners();
		base.OnDestroy();
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (AppConfigManager.IsPcPlatformForUI && !string.IsNullOrEmpty(m_enterAudioName))
		{
			playAudioProvider?.Invoke("buttonEnterAudio", m_enterAudioName);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		base.OnPointerExit(eventData);
		if (AppConfigManager.IsPcPlatformForUI && !string.IsNullOrEmpty(m_exitAudioName))
		{
			playAudioProvider?.Invoke("buttonExitAudio", m_exitAudioName);
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		if (InputManager.IsEnableGamePad && m_ShouldAutoSubmitAfterNavigate)
		{
			OnSubmit(null);
		}
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
	}

	public bool SetIsOn(bool value, bool notify = true)
	{
		if (m_isOn == value)
		{
			return true;
		}
		if (!InternalSetIsOn(value))
		{
			return false;
		}
		if ((bool)m_group)
		{
			if (value)
			{
				m_group.OnItemSelected(this, notify);
			}
			else if (m_id == m_group.SelectedId)
			{
				m_group.DeselectAll();
			}
		}
		return true;
	}

	internal bool InternalSetIsOn(bool value)
	{
		if (m_isOn == value)
		{
			return true;
		}
		if (value && (bool)m_group && !m_group.WillSelectTab(this))
		{
			return false;
		}
		m_isOn = value;
		UpdateView();
		return true;
	}

	private void UpdateView()
	{
		if ((bool)viewOn && viewOn.activeSelf != m_isOn)
		{
			viewOn.SetActive(m_isOn);
		}
		if ((bool)viewOn1 && viewOn1.activeSelf != m_isOn)
		{
			viewOn1.SetActive(m_isOn);
		}
		bool flag = !m_isOn;
		if ((bool)viewOff && viewOff.activeSelf != flag)
		{
			viewOff.SetActive(flag);
		}
		onViewUpdate?.Invoke(m_isOn);
	}

	private void SetTabGroup(LTabGroup newGroup, bool setMemberValue)
	{
		bool notify = m_group != newGroup;
		if (m_group != null)
		{
			m_group.UnregisterItem(this);
		}
		if (setMemberValue)
		{
			m_group = newGroup;
		}
		if (newGroup != null && IsActive())
		{
			newGroup.RegisterItem(this);
			bool flag = m_id == newGroup.SelectedId;
			if (m_isOn != flag)
			{
				m_isOn = flag;
				UpdateView();
			}
		}
		if (newGroup != null && isOn && IsActive())
		{
			newGroup.OnItemSelected(this, notify);
		}
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && IsActive() && IsInteractable() && (m_IgnoreMutex || !LButton.IsButtonLocked(null)))
		{
			SetIsOn(value: true);
			LButton.LockButton(null, LButton.GlobalMutexDuration);
			m_OnClick.Invoke();
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
		if (IsActive() && IsInteractable() && (m_IgnoreMutex || !LButton.IsButtonLocked(null)) && m_triggerAudioType == ToggleTriggerType.Down)
		{
			playAudioProvider?.Invoke("toggleDownAudio", m_eventName);
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		if (IsActive() && IsInteractable() && (m_IgnoreMutex || !LButton.IsButtonLocked(null)))
		{
			SetIsOn(value: true);
			LButton.LockButton(null, LButton.GlobalMutexDuration);
			if (m_triggerAudioType == ToggleTriggerType.Down)
			{
				playAudioProvider?.Invoke("toggleDownAudio", m_eventName);
			}
			m_OnClick.Invoke();
		}
	}
}
