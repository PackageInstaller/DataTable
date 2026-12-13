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

	public void SetIsOn(bool _1)
	{
		m_preIsOn = !_1;
		OnValueChanged(_1);
	}

	public virtual void SetBaseColorList(Dictionary<GameObject, Color> _1)
	{
		m_baseColorList = _1;
	}

	protected override void DoStateTransition(SelectionState _1, bool _1)
	{
		base.DoStateTransition(_1, _1);
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		switch (_1)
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

	protected void SetToggleComponentColor(List<Color> _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < m_toggleComponent.Count && i < _1.Count; i++)
		{
			GameObject gameObject = m_toggleComponent.get_Item(i);
			if (!(gameObject == null))
			{
				SetGameObjectColor(gameObject, _1.get_Item(i));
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

	protected Color GetBaseStateColor(GameObject _1, int _1)
	{
		Color value = Color.clear;
		if (m_baseColorList.TryGetValue(_1, out value))
		{
			return value;
		}
		if (_1 >= m_normalStateColorList.Count)
		{
			return Color.clear;
		}
		return m_normalStateColorList.get_Item(_1);
	}

	protected void ShowOrHideObjectWhenIsOnChanged(bool _1)
	{
		if (_1)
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

	protected void SetObjectColorWhenIsOnChanged(List<ColorDesc> _1)
	{
		if (_1 == null)
		{
			return;
		}
		Dictionary<GameObject, Color> dictionary = new Dictionary<GameObject, Color>();
		foreach (ColorDesc item in _1)
		{
			if (item.go != null)
			{
				SetGameObjectColor(item.go, item.color);
				dictionary.set_Item(item.go, item.color);
			}
		}
		SetBaseColorList(dictionary);
	}

	protected void PlayTweenListWhenIsOnChanged(List<TweenMain> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (TweenMain item in _1)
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

	protected void SetGameObjectColor(GameObject _1, Color _1)
	{
		if (_1 == Color.clear)
		{
			return;
		}
		Image component = _1.GetComponent<Image>();
		if (component != null)
		{
			component.color = _1;
			return;
		}
		Text component2 = _1.GetComponent<Text>();
		if (component2 != null)
		{
			component2.color = _1;
		}
	}

	public override void OnPointerClick(PointerEventData _1)
	{
		if (OnClickBefore == null || OnClickBefore())
		{
			bool flag = isOn;
			base.OnPointerClick(_1);
			NotifyUserValueChanged(flag);
			if (!ProhibitAudio)
			{
				PlayClickSound();
			}
		}
	}

	public override void OnSubmit(BaseEventData _1)
	{
		bool flag = isOn;
		base.OnSubmit(_1);
		NotifyUserValueChanged(flag);
	}

	private void NotifyUserValueChanged(bool _1)
	{
		if (_1 != isOn && EventOnUserValueChanged != null)
		{
			EventOnUserValueChanged(isOn);
		}
	}

	protected void PlayClickSound()
	{
		string text = ((PressedAudioName.Length != 0) ? PressedAudioName : AudioUtil.GetDefaultToggleClickSoundName());
		if (WwiseAudioManager != null)
		{
			WwiseAudioManager.PlayUISound(text, gameObject);
		}
	}

	protected string GetDefaultToggleClickSoundName()
	{
		return "";
	}

	protected void OnValueChanged(bool _1)
	{
		if (m_preIsOn != _1)
		{
			m_preIsOn = _1;
			ShowOrHideObjectWhenIsOnChanged(_1);
			if (_1)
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
