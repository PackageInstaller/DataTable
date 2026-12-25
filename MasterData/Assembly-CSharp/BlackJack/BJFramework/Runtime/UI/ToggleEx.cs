using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UIExtend/ToggleEx", 16)]
public class ToggleEx : Toggle
{
	[Serializable]
	public class ColorDesc
	{
		public GameObject go;

		public Color color;
	}

	public Func<bool> OnClickBefore;

	[Header("[按钮组件]")]
	[FormerlySerializedAs("ButtonComponent")]
	[SerializeField]
	protected List<GameObject> m_toggleComponent;

	[FormerlySerializedAs("NormalStateColorList")]
	[SerializeField]
	protected List<Color> m_normalStateColorList;

	[FormerlySerializedAs("PressedStateColorList")]
	[SerializeField]
	protected List<Color> m_pressedStateColorList;

	[FormerlySerializedAs("DisableStateColorList")]
	[SerializeField]
	protected List<Color> m_disableStateColorList;

	protected Dictionary<GameObject, Color> m_baseColorList;

	[Header("[Unity按下音效]")]
	[FormerlySerializedAs("PressedAudioClip")]
	[SerializeField]
	protected AudioClip m_pressedAudioClip;

	[Header("[按下音效]")]
	[FormerlySerializedAs("PressedAudioCRI")]
	[FormerlySerializedAs("m_pressedAudioCRI")]
	[FormerlySerializedAs("m_pressedAudio")]
	[FormerlySerializedAs("PressedAudioName")]
	[SerializeField]
	protected string m_pressedAudioName;

	[Header("[是否禁止音效]")]
	[SerializeField]
	protected bool m_prohibitAudio;

	[Header("[On状态需要隐藏对象列表]")]
	[FormerlySerializedAs("OnStateHideList")]
	[SerializeField]
	protected List<GameObject> m_onStateHideObjectList;

	[Header("[On状态颜色改变列表]")]
	[FormerlySerializedAs("OnStateColorList")]
	[SerializeField]
	protected List<ColorDesc> m_onStateColorList;

	[Header("[On状态Tween列表]")]
	[FormerlySerializedAs("OnStateTweenList")]
	[SerializeField]
	protected List<TweenMain> m_onStateTweenList;

	[Header("[Off状态需要隐藏对象列表]")]
	[FormerlySerializedAs("OffStateHideList")]
	[SerializeField]
	protected List<GameObject> m_offStateHideObjectList;

	[Header("[Off状态颜色改变列表]")]
	[FormerlySerializedAs("OffStateColorList")]
	[SerializeField]
	protected List<ColorDesc> m_offStateColorList;

	[Header("[Off状态Tween列表]")]
	[FormerlySerializedAs("OffStateTweenList")]
	[SerializeField]
	protected List<TweenMain> m_offStateTweenList;

	protected bool m_preIsOn;

	public bool DisableTween { get; set; }

	public AudioClip PressedAudioClip => m_pressedAudioClip;

	public string PressedAudioName
	{
		get
		{
			return m_pressedAudioName;
		}
		set
		{
			m_pressedAudioName = value;
		}
	}

	public bool ProhibitAudio
	{
		get
		{
			return m_prohibitAudio;
		}
		set
		{
			m_prohibitAudio = value;
		}
	}

	private static IWwiseAudioManager WwiseAudioManager
	{
		get
		{
			if (GameManager.Instance == null || AudioManager4Wwise.Instance == null)
			{
				return null;
			}
			return AudioManager4Wwise.Instance;
		}
	}

	public event Action<bool> EventOnUserValueChanged;

	protected override void Awake()
	{
		m_preIsOn = isOn;
		onValueChanged.AddListener(OnValueChanged);
		DisableTween = false;
	}

	public void SetNormalState()
	{
		DoStateTransition(SelectionState.Normal, false);
	}

	public void SetPressedState()
	{
		DoStateTransition(SelectionState.Pressed, false);
	}

	public void SetDisableState()
	{
		DoStateTransition(SelectionState.Disabled, false);
	}

	public void SetIsOn(bool p1)
	{
		m_preIsOn = !p1;
		OnValueChanged(p1);
	}

	public virtual void SetBaseColorList(Dictionary<GameObject, Color> p1)
	{
		m_baseColorList = p1;
	}

	protected override void DoStateTransition(SelectionState p1, bool p2)
	{
		base.DoStateTransition(p1, p2);
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		switch (p1)
		{
		case SelectionState.Normal:
		case SelectionState.Highlighted:
			if (m_baseColorList == null)
			{
				SetToggleComponentColor(m_normalStateColorList);
			}
			else
			{
				ResetToggleCompontentToBaseColor();
			}
			break;
		case SelectionState.Pressed:
			SetToggleComponentColor(m_pressedStateColorList);
			break;
		case SelectionState.Disabled:
			SetToggleComponentColor(m_disableStateColorList);
			break;
		case SelectionState.Selected:
			break;
		}
	}

	protected override void InstantClearState()
	{
		base.InstantClearState();
		SetToggleComponentColor(m_disableStateColorList);
	}

	protected void SetToggleComponentColor(List<Color> p1)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < m_toggleComponent.Count && i < p1.Count; i++)
		{
			GameObject gameObject = m_toggleComponent.get_Item(i);
			if (!(gameObject == null))
			{
				SetGameObjectColor(gameObject, p1.get_Item(i));
			}
		}
	}

	protected void ResetToggleCompontentToBaseColor()
	{
		for (int i = 0; i < m_toggleComponent.Count; i++)
		{
			GameObject gameObject = m_toggleComponent.get_Item(i);
			if (!(gameObject == null))
			{
				Color baseStateColor = GetBaseStateColor(gameObject, i);
				SetGameObjectColor(gameObject, baseStateColor);
			}
		}
	}

	protected Color GetBaseStateColor(GameObject p1, int p2)
	{
		Color value = Color.clear;
		if (m_baseColorList.TryGetValue(p1, out value))
		{
			return value;
		}
		if (p2 >= m_normalStateColorList.Count)
		{
			return Color.clear;
		}
		return m_normalStateColorList.get_Item(p2);
	}

	protected void ShowOrHideObjectWhenIsOnChanged(bool p1)
	{
		if (p1)
		{
			if (m_offStateHideObjectList != null)
			{
				foreach (GameObject offStateHideObject in m_offStateHideObjectList)
				{
					if (offStateHideObject != null && !offStateHideObject.activeSelf)
					{
						offStateHideObject.SetActive(value: true);
					}
				}
			}
			if (m_onStateHideObjectList == null)
			{
				return;
			}
			{
				foreach (GameObject onStateHideObject in m_onStateHideObjectList)
				{
					if (onStateHideObject != null && onStateHideObject.activeSelf)
					{
						onStateHideObject.SetActive(value: false);
					}
				}
				return;
			}
		}
		if (m_onStateHideObjectList != null)
		{
			foreach (GameObject onStateHideObject2 in m_onStateHideObjectList)
			{
				if (onStateHideObject2 != null && !onStateHideObject2.activeSelf)
				{
					onStateHideObject2.SetActive(value: true);
				}
			}
		}
		if (m_offStateHideObjectList == null)
		{
			return;
		}
		foreach (GameObject offStateHideObject2 in m_offStateHideObjectList)
		{
			if (offStateHideObject2 != null && offStateHideObject2.activeSelf)
			{
				offStateHideObject2.SetActive(value: false);
			}
		}
	}

	protected void SetObjectColorWhenIsOnChanged(List<ColorDesc> p1)
	{
		if (p1 == null)
		{
			return;
		}
		Dictionary<GameObject, Color> dictionary = new Dictionary<GameObject, Color>();
		foreach (ColorDesc item in p1)
		{
			if (item.go != null)
			{
				SetGameObjectColor(item.go, item.color);
				dictionary.set_Item(item.go, item.color);
			}
		}
		SetBaseColorList(dictionary);
	}

	protected void PlayTweenListWhenIsOnChanged(List<TweenMain> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (TweenMain item in p1)
		{
			if (item != null)
			{
				if (DisableTween)
				{
					item.ResetToBeginning();
					item.Play();
					item.SetToFinish();
				}
				else
				{
					item.ResetToBeginning();
					item.Play();
				}
			}
		}
	}

	public void ResetOnColor()
	{
		SetObjectColorWhenIsOnChanged(m_onStateColorList);
	}

	public void ResetOffColor()
	{
		SetObjectColorWhenIsOnChanged(m_offStateColorList);
	}

	public void UpdateShowOrHideObj()
	{
		ShowOrHideObjectWhenIsOnChanged(isOn);
	}

	protected void SetGameObjectColor(GameObject p1, Color p2)
	{
		if (p2 == Color.clear)
		{
			return;
		}
		Image component = p1.GetComponent<Image>();
		if (component != null)
		{
			component.color = p2;
			return;
		}
		Text component2 = p1.GetComponent<Text>();
		if (component2 != null)
		{
			component2.color = p2;
		}
	}

	public override void OnPointerClick(PointerEventData p1)
	{
		if (OnClickBefore == null || OnClickBefore())
		{
			bool p2 = isOn;
			base.OnPointerClick(p1);
			NotifyUserValueChanged(p2);
			if (!ProhibitAudio)
			{
				PlayClickSound();
			}
		}
	}

	public override void OnSubmit(BaseEventData p1)
	{
		bool p2 = isOn;
		base.OnSubmit(p1);
		NotifyUserValueChanged(p2);
	}

	private void NotifyUserValueChanged(bool p1)
	{
		if (p1 != isOn && EventOnUserValueChanged != null)
		{
			EventOnUserValueChanged(isOn);
		}
	}

	protected void PlayClickSound()
	{
		string p = ((PressedAudioName.Length != 0) ? PressedAudioName : AudioUtil.GetDefaultToggleClickSoundName());
		if (WwiseAudioManager != null)
		{
			WwiseAudioManager.PlayUISound(p, gameObject);
		}
	}

	protected string GetDefaultToggleClickSoundName()
	{
		return "";
	}

	protected void OnValueChanged(bool p1)
	{
		if (m_preIsOn != p1)
		{
			m_preIsOn = p1;
			ShowOrHideObjectWhenIsOnChanged(p1);
			if (p1)
			{
				SetObjectColorWhenIsOnChanged(m_onStateColorList);
				PlayTweenListWhenIsOnChanged(m_onStateTweenList);
			}
			else
			{
				SetObjectColorWhenIsOnChanged(m_offStateColorList);
				PlayTweenListWhenIsOnChanged(m_offStateTweenList);
			}
		}
	}
}
