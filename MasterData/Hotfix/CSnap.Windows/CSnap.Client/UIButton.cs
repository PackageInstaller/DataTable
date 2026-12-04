using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIButton : Button
{
	[SerializeField]
	private Graphic m_targetGraphic;

	[SerializeField]
	private List<ImageState> imgList;

	public bool multiTouch;

	private int? currentTouchId;

	[FormerlySerializedAs("needChangeLableColor")]
	[SerializeField]
	private bool changeLableColor;

	[SerializeField]
	private Color32 labelColor = Color.black;

	[Tooltip("Def Grey Color = (82, 82, 81, 255)")]
	[SerializeField]
	private Color32 labelColorGrey = new Color(82f, 82f, 81f, 255f);

	[SerializeField]
	private bool _isGrey;

	private Action<bool> m_customOnClick;

	public bool isLongPress;

	public float isLongPressTriggerTime = 0.5f;

	public float clickTime;

	private Action<bool> m_longPressOnClick;

	private Action<PointerEventData> m_onPointerDown;

	private Action<PointerEventData> m_onPointerUp;

	private AudioUIExtend audioUIExtend;

	private TMP_Text[] txtList;

	[SerializeField]
	private Animation m_animation;

	private UIDoTween m_uiDoTween;

	[SerializeField]
	public bool isDoubleClick;

	private float lastClickTime;

	private const float doubleClickThreshold = 0.3f;

	private Action m_doubleClickCb;

	public bool isGrey
	{
		get
		{
			return _isGrey;
		}
		set
		{
			if (_isGrey != value)
			{
				_isGrey = value;
				audioUIExtend?.SetButtonDisable(_isGrey);
				RefreshBtn();
			}
		}
	}

	public Action<bool> customOnClick
	{
		get
		{
			return m_customOnClick;
		}
		set
		{
			m_customOnClick = value;
		}
	}

	public Action<bool> longPressOnClick
	{
		get
		{
			return m_longPressOnClick;
		}
		set
		{
			m_longPressOnClick = value;
		}
	}

	public Action<PointerEventData> onPointerDown
	{
		get
		{
			return m_onPointerDown;
		}
		set
		{
			m_onPointerDown = value;
		}
	}

	public Action<PointerEventData> onPointerUp
	{
		get
		{
			return m_onPointerUp;
		}
		set
		{
			m_onPointerUp = value;
		}
	}

	public Animation Animation
	{
		get
		{
			if (m_animation == null)
			{
				m_animation = GetComponent<Animation>();
			}
			return m_animation;
		}
	}

	public UIDoTween UIDoTween
	{
		get
		{
			if (m_uiDoTween == null)
			{
				m_uiDoTween = GetComponent<UIDoTween>();
			}
			return m_uiDoTween;
		}
	}

	public Action doubleClickCb
	{
		get
		{
			return m_doubleClickCb;
		}
		set
		{
			m_doubleClickCb = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		InitConfig();
		clickTime = 0f;
		onClick.AddListener(OnClick);
	}

	public void InitConfig()
	{
		if (audioUIExtend == null)
		{
			audioUIExtend = GetComponent<AudioUIExtend>();
		}
		txtList = transform.GetComponentsInChildren<TMP_Text>();
		if (m_targetGraphic == null)
		{
			m_targetGraphic = targetGraphic;
		}
	}

	private void RefreshBtn()
	{
		if (imgList != null)
		{
			for (int i = 0; i < imgList.Count; i++)
			{
				ImageState imageState = imgList.get_Item(i);
				if (imageState.Img == null)
				{
					continue;
				}
				switch (imageState.Transition)
				{
				case eTransition.SpriteSwap:
					if (isGrey)
					{
						if (imageState.NormalSpr == null)
						{
							imageState.NormalSpr = imageState.Img.sprite;
						}
						imageState.Img.sprite = imageState.GreySpr;
					}
					else
					{
						if (imageState.GreySpr == null)
						{
							imageState.GreySpr = imageState.Img.sprite;
						}
						imageState.Img.sprite = imageState.NormalSpr;
					}
					break;
				case eTransition.ColorTint:
					if (isGrey)
					{
						if (imageState.NormalColor.a == 0)
						{
							imageState.NormalColor = imageState.Img.color;
						}
						imageState.Img.color = imageState.GreyColor;
					}
					else
					{
						if (imageState.GreyColor.a == 0)
						{
							imageState.GreyColor = imageState.Img.color;
						}
						imageState.Img.color = imageState.NormalColor;
					}
					break;
				}
			}
		}
		if (changeLableColor && txtList != null)
		{
			for (int j = 0; j < txtList.Length; j++)
			{
				txtList[j].color = (isGrey ? labelColorGrey : labelColor);
			}
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			OnPointerExit(null);
			return;
		}
		if (!multiTouch)
		{
			if (currentTouchId.HasValue)
			{
				return;
			}
			currentTouchId = eventData.pointerId;
		}
		base.OnPointerDown(eventData);
		isLongPress = true;
		clickTime = 0f;
		m_onPointerDown?.Invoke(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			OnPointerExit(null);
		}
		else if (multiTouch || !currentTouchId.HasValue || eventData.pointerId == currentTouchId)
		{
			base.OnPointerUp(eventData);
			isLongPress = false;
			clickTime = 0f;
			m_onPointerUp?.Invoke(eventData);
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (multiTouch || !currentTouchId.HasValue || eventData.pointerId == currentTouchId)
		{
			base.OnPointerClick(eventData);
			currentTouchId = null;
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (multiTouch || !currentTouchId.HasValue || eventData.pointerId == currentTouchId)
		{
			base.OnPointerEnter(eventData);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (multiTouch || !currentTouchId.HasValue || eventData == null || eventData.pointerId == currentTouchId)
		{
			base.OnPointerExit(eventData);
			currentTouchId = null;
		}
	}

	private void Update()
	{
		if (isLongPress)
		{
			clickTime += Time.deltaTime;
			if (clickTime > isLongPressTriggerTime)
			{
				m_longPressOnClick?.Invoke(isGrey);
			}
		}
	}

	private void OnClick()
	{
		customOnClick?.Invoke(isGrey);
		if (isDoubleClick)
		{
			float time = Time.time;
			if (time - lastClickTime <= 0.3f)
			{
				m_doubleClickCb?.Invoke();
			}
			lastClickTime = time;
		}
	}

	protected override void InstantClearState()
	{
		base.InstantClearState();
		if (transition == Transition.Animation)
		{
			TriggerAnimation(animationTriggers.normalTrigger);
		}
	}

	protected override void DoStateTransition(SelectionState state, bool instant)
	{
		base.DoStateTransition(state, instant);
		TriggerAnimation(state switch
		{
			SelectionState.Normal => animationTriggers.normalTrigger, 
			SelectionState.Highlighted => animationTriggers.highlightedTrigger, 
			SelectionState.Pressed => animationTriggers.pressedTrigger, 
			SelectionState.Selected => animationTriggers.selectedTrigger, 
			SelectionState.Disabled => animationTriggers.disabledTrigger, 
			_ => string.Empty, 
		});
	}

	private void TriggerAnimation(string triggername)
	{
		if (transition != Transition.Animation || string.IsNullOrEmpty(triggername) || (animator != null && animator.isActiveAndEnabled))
		{
			return;
		}
		if (UIDoTween != null && UIDoTween.enabled)
		{
			UIDoTween.PlayAnimation(triggername);
		}
		else if (Animation != null && Animation.isActiveAndEnabled)
		{
			if (Animation.isPlaying)
			{
				Animation.Stop();
			}
			Animation.Play(triggername);
		}
	}

	public Graphic GetMTargetGraphic()
	{
		return m_targetGraphic;
	}
}
