using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UIExtend/ButtonEx", 16)]
public class ButtonEx : Button
{
	private UnityEvent m_OnDoubleClick = new UnityEvent();

	private UnityEvent m_OnLongPressStart = new UnityEvent();

	private UnityEvent m_OnLongPressing = new UnityEvent();

	public UnityEvent OnClick = new UnityEvent();

	private UnityEvent m_OnLongPressEnd = new UnityEvent();

	private bool m_isPointerInside;

	private bool m_isPointerDown;

	private bool m_canTriggerLongPress;

	private int m_continueClickCount;

	private float m_continueClickDelayLeftTime;

	public float m_doubleClickDelayTime = 0.3f;

	public float m_longPressThreshhold = 0.5f;

	public float m_longPressingTriggerTimeGap = -1f;

	private float m_timeFromPressStarted;

	private bool m_isLongPressTriggered;

	private static int m_lastButtonClickFrameCount = -1;

	private float m_timeFromLastPressingTrigger;

	[Header("[按钮组件]")]
	[FormerlySerializedAs("ButtonComponent")]
	[SerializeField]
	protected List<GameObject> m_buttonComponent;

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

	[Header("[Button按下音效]")]
	[FormerlySerializedAs("PressedAudioCRI")]
	[FormerlySerializedAs("m_pressedAudioCRI")]
	[FormerlySerializedAs("m_pressedAudio")]
	[FormerlySerializedAs("PressedAudioName")]
	[SerializeField]
	protected string m_pressedAudioName;

	[Header("[是否禁止音效]")]
	[SerializeField]
	protected bool m_prohibitAudio;

	[Header("按下Tween列表")]
	[FormerlySerializedAs("PointerDownTweenList")]
	[SerializeField]
	protected List<TweenMain> m_pointerDownTweenList;

	public UnityEvent onDoubleClick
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

	public UnityEvent onLongPressStart
	{
		get
		{
			return m_OnLongPressStart;
		}
		set
		{
			m_OnLongPressStart = value;
		}
	}

	public UnityEvent onLongPressing
	{
		get
		{
			return m_OnLongPressing;
		}
		set
		{
			m_OnLongPressing = value;
		}
	}

	public UnityEvent onLongPressEnd
	{
		get
		{
			return m_OnLongPressEnd;
		}
		set
		{
			m_OnLongPressEnd = value;
		}
	}

	public bool canTriggerLongPress => m_canTriggerLongPress;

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

	protected ButtonEx()
	{
		onClick.AddListener(OnButtonClicked);
	}

	protected override void OnDisable()
	{
		ResetDoubleClickState();
		base.OnDisable();
	}

	protected void Update()
	{
		if (m_continueClickDelayLeftTime > 0f)
		{
			m_continueClickDelayLeftTime -= Time.unscaledDeltaTime;
			if (m_continueClickDelayLeftTime < 0f)
			{
				m_continueClickDelayLeftTime = 0f;
				m_continueClickCount--;
			}
		}
		if (!m_isPointerDown)
		{
			return;
		}
		if (!m_isLongPressTriggered)
		{
			if (Time.unscaledTime - m_timeFromPressStarted > m_longPressThreshhold && m_canTriggerLongPress)
			{
				m_isLongPressTriggered = true;
				m_timeFromLastPressingTrigger = 0f;
				m_OnLongPressStart.Invoke();
			}
		}
		else if (m_longPressingTriggerTimeGap <= 0f)
		{
			m_OnLongPressing.Invoke();
		}
		else
		{
			m_timeFromLastPressingTrigger += Time.unscaledDeltaTime;
			if (m_timeFromLastPressingTrigger >= m_longPressingTriggerTimeGap)
			{
				m_OnLongPressing.Invoke();
				m_timeFromLastPressingTrigger -= m_longPressingTriggerTimeGap;
			}
		}
	}

	public void SetCanTriggerLongPress(bool p1)
	{
		m_canTriggerLongPress = p1;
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

	public override void OnPointerDown(PointerEventData p1)
	{
		if (p1.button == PointerEventData.InputButton.Left)
		{
			m_isPointerDown = true;
			m_timeFromPressStarted = Time.unscaledTime;
			m_isLongPressTriggered = false;
			PlayPointerDownTween(p1: true);
			base.OnPointerDown(p1);
		}
	}

	public override void OnPointerUp(PointerEventData p1)
	{
		if (p1.button == PointerEventData.InputButton.Left)
		{
			m_isPointerDown = false;
			if (m_isPointerInside)
			{
				PlayPointerDownTween(p1: false);
			}
			if (m_isLongPressTriggered)
			{
				m_OnLongPressEnd.Invoke();
			}
			base.OnPointerUp(p1);
		}
	}

	public override void OnPointerEnter(PointerEventData p1)
	{
		m_isPointerInside = true;
		base.OnPointerEnter(p1);
	}

	public override void OnPointerExit(PointerEventData p1)
	{
		m_isPointerInside = false;
		if (m_isPointerDown)
		{
			PlayPointerDownTween(p1: false);
			m_isPointerDown = false;
			if (m_isLongPressTriggered)
			{
				m_OnLongPressEnd.Invoke();
			}
		}
		base.OnPointerExit(p1);
	}

	public override void OnPointerClick(PointerEventData p1)
	{
		if (!m_isLongPressTriggered && CheckAndUpdateCurrFrameButtonClickStateInfo())
		{
			base.OnPointerClick(p1);
		}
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
				SetButtonComponentColor(m_normalStateColorList);
			}
			else
			{
				ResetButtonCompontentToBaseColor();
			}
			break;
		case SelectionState.Pressed:
			SetButtonComponentColor(m_pressedStateColorList);
			break;
		case SelectionState.Disabled:
			SetButtonComponentColor(m_disableStateColorList);
			break;
		case SelectionState.Selected:
			break;
		}
	}

	protected override void InstantClearState()
	{
		base.InstantClearState();
		SetButtonComponentColor(m_disableStateColorList);
	}

	protected void SetButtonComponentColor(List<Color> p1)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < m_buttonComponent.Count && i < p1.Count; i++)
		{
			GameObject gameObject = m_buttonComponent.get_Item(i);
			if (!(gameObject == null))
			{
				SetGameObjectColor(gameObject, p1.get_Item(i));
			}
		}
	}

	protected void ResetButtonCompontentToBaseColor()
	{
		for (int i = 0; i < m_buttonComponent.Count; i++)
		{
			GameObject gameObject = m_buttonComponent.get_Item(i);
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

	protected void PlayPointerDownTween(bool p1)
	{
		foreach (TweenMain pointerDownTween in m_pointerDownTweenList)
		{
			if (pointerDownTween != null)
			{
				pointerDownTween.Play(localPlay: true, !p1, resetTime: false);
			}
		}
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

	protected void OnButtonClicked()
	{
		m_continueClickCount++;
		if (m_continueClickCount == 2)
		{
			ResetDoubleClickState();
			m_OnDoubleClick.Invoke();
		}
		else
		{
			m_continueClickDelayLeftTime = m_doubleClickDelayTime;
			OnClick.Invoke();
		}
		if (!ProhibitAudio)
		{
			PlayClickSound();
		}
	}

	protected void PlayClickSound()
	{
		string p = ((PressedAudioName.Length != 0) ? PressedAudioName : AudioUtil.GetDefaultButtonClickSoundName());
		if (WwiseAudioManager != null)
		{
			WwiseAudioManager.PlayUISound(p, gameObject);
		}
	}

	public static bool CheckAndUpdateCurrFrameButtonClickStateInfo()
	{
		int currFrameCount = Timer.GetCurrFrameCount();
		if (currFrameCount == m_lastButtonClickFrameCount)
		{
			return false;
		}
		m_lastButtonClickFrameCount = currFrameCount;
		return true;
	}

	protected void ResetDoubleClickState()
	{
		m_continueClickCount = 0;
		m_continueClickDelayLeftTime = 0f;
	}
}
