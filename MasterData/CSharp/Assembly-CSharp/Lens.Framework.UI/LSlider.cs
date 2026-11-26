using System;
using Lens.Framework.Managers;
using Lens.Framework.UI.CoroutineTween;
using Lens.Framework.UI.Events;
using Lens.Framework.UI.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LSlider", 33)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class LSlider : LSelectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement, IBeginDragHandler, IEndDragHandler
{
	[Serializable]
	public class TweenCompleteEvent : UnityEvent2
	{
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
	public class DragBeginEvent : UnityEvent2
	{
	}

	[Serializable]
	public class DragEndEvent : UnityEvent2
	{
	}

	public enum Direction
	{
		LeftToRight,
		RightToLeft,
		BottomToTop,
		TopToBottom
	}

	public enum TextType
	{
		Percent,
		Value,
		CurAndMax
	}

	[Serializable]
	public class SliderEvent : UnityEvent<float>
	{
	}

	private enum ToggleTriggerType
	{
		None,
		Down,
		Up,
		Both
	}

	private enum Axis
	{
		Horizontal,
		Vertical
	}

	[SerializeField]
	private bool m_Tween;

	[SerializeField]
	private float m_TweenDuration = 0.135f;

	[SerializeField]
	private bool m_LimitToHide;

	[SerializeField]
	private TweenCompleteEvent m_OnTweenComplete = new TweenCompleteEvent();

	[SerializeField]
	private ButtonDownEvent m_OnDown = new ButtonDownEvent();

	[SerializeField]
	private ButtonUpEvent m_OnUp = new ButtonUpEvent();

	[SerializeField]
	private DragBeginEvent m_OnDragBegin = new DragBeginEvent();

	[SerializeField]
	private DragEndEvent m_OnDragEnd = new DragEndEvent();

	[SerializeField]
	private RectTransform m_FillRect;

	[SerializeField]
	private RectTransform m_HandleRect;

	[SerializeField]
	private Text m_Text;

	[SerializeField]
	private LTextMeshProUGUI m_TextMeshPro;

	[Space]
	[SerializeField]
	private TextType m_TextType;

	[SerializeField]
	private Direction m_Direction;

	public static Action<string, string> playAudioProvider;

	[SerializeField]
	private ToggleTriggerType m_triggerAudioType = ToggleTriggerType.Both;

	public string eventDownName;

	public string eventUpName;

	[SerializeField]
	private float m_MinValue;

	[SerializeField]
	private float m_MaxValue = 1f;

	[SerializeField]
	private float m_MinViewValue;

	[SerializeField]
	private bool m_WholeNumbers;

	[SerializeField]
	protected float m_Value;

	[Space]
	[SerializeField]
	private SliderEvent m_OnValueChanged = new SliderEvent();

	private Image m_FillImage;

	private Transform m_FillTransform;

	private RectTransform m_FillContainerRect;

	private Transform m_HandleTransform;

	private RectTransform m_HandleContainerRect;

	private Vector2 m_Offset = Vector2.zero;

	private DrivenRectTransformTracker m_Tracker;

	private bool m_DelayedUpdateVisuals;

	private YTweenRunner<YFloatTween> m_ValueTweenRunner;

	private float m_AutoDeltaValue;

	private float m_LastApplyDeltaTime;

	private const float AUTO_DELTA_INTERVAL = 0.167f;

	public bool tween
	{
		get
		{
			return m_Tween;
		}
		set
		{
			m_Tween = value;
		}
	}

	public float tweenDuration
	{
		get
		{
			return m_TweenDuration;
		}
		set
		{
			m_TweenDuration = value;
		}
	}

	public bool limitToHide
	{
		get
		{
			return m_LimitToHide;
		}
		set
		{
			m_LimitToHide = value;
		}
	}

	public TweenCompleteEvent onTweenComplete
	{
		get
		{
			return m_OnTweenComplete;
		}
		set
		{
			m_OnTweenComplete = value;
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

	public DragBeginEvent onDragBegin
	{
		get
		{
			return m_OnDragBegin;
		}
		set
		{
			m_OnDragBegin = value;
		}
	}

	public DragEndEvent onDragEnd
	{
		get
		{
			return m_OnDragEnd;
		}
		set
		{
			m_OnDragEnd = value;
		}
	}

	public RectTransform fillRect
	{
		get
		{
			return m_FillRect;
		}
		set
		{
			if (SetPropertyUtility.SetClass(ref m_FillRect, value))
			{
				UpdateCachedReferences();
				UpdateVisuals();
			}
		}
	}

	public RectTransform handleRect
	{
		get
		{
			return m_HandleRect;
		}
		set
		{
			if (SetPropertyUtility.SetClass(ref m_HandleRect, value))
			{
				UpdateCachedReferences();
				UpdateVisuals();
			}
		}
	}

	public Text text
	{
		get
		{
			return m_Text;
		}
		set
		{
			if (SetPropertyUtility.SetClass(ref m_Text, value))
			{
				UpdateVisuals();
			}
		}
	}

	public LTextMeshProUGUI textMeshPro
	{
		get
		{
			return m_TextMeshPro;
		}
		set
		{
			if (SetPropertyUtility.SetClass(ref m_TextMeshPro, value))
			{
				UpdateVisuals();
			}
		}
	}

	public Direction direction
	{
		get
		{
			return m_Direction;
		}
		set
		{
			if (SetPropertyUtility.SetStruct(ref m_Direction, value))
			{
				UpdateVisuals();
			}
		}
	}

	public float minValue
	{
		get
		{
			return m_MinValue;
		}
		set
		{
			if (SetPropertyUtility.SetStruct(ref m_MinValue, value))
			{
				Set(m_Value);
				UpdateVisuals();
			}
		}
	}

	public float maxValue
	{
		get
		{
			if (wholeNumbers)
			{
				return Mathf.Round(m_MaxValue);
			}
			return m_MaxValue;
		}
		set
		{
			if (SetPropertyUtility.SetStruct(ref m_MaxValue, value))
			{
				Set(m_Value);
				UpdateVisuals();
			}
		}
	}

	public float minViewValue
	{
		get
		{
			if (wholeNumbers)
			{
				return Mathf.Round(m_MinViewValue);
			}
			return m_MinViewValue;
		}
		set
		{
			if (SetPropertyUtility.SetStruct(ref m_MinViewValue, value))
			{
				Set(m_Value);
				UpdateVisuals();
			}
		}
	}

	public bool wholeNumbers
	{
		get
		{
			return m_WholeNumbers;
		}
		set
		{
			if (SetPropertyUtility.SetStruct(ref m_WholeNumbers, value))
			{
				Set(m_Value);
				UpdateVisuals();
			}
		}
	}

	public virtual float value
	{
		get
		{
			if (wholeNumbers)
			{
				return Mathf.Round(m_Value);
			}
			return m_Value;
		}
		set
		{
			Set(value);
		}
	}

	public float normalizedValue
	{
		get
		{
			if (Mathf.Approximately(minValue, maxValue))
			{
				return 0f;
			}
			return Mathf.InverseLerp(minValue, maxValue, value);
		}
		set
		{
			this.value = Mathf.Lerp(minValue, maxValue, value);
		}
	}

	private float m_viewNormalizedValue
	{
		get
		{
			if (Mathf.Approximately(minValue, maxValue))
			{
				return 0f;
			}
			return Mathf.InverseLerp(minValue, maxValue, (value < minViewValue) ? minViewValue : value);
		}
	}

	public SliderEvent onValueChanged
	{
		get
		{
			return m_OnValueChanged;
		}
		set
		{
			m_OnValueChanged = value;
		}
	}

	private float stepSize
	{
		get
		{
			if (!wholeNumbers)
			{
				return (maxValue - minValue) * 0.1f;
			}
			return 1f;
		}
	}

	public float GamepadStepSize { get; set; } = 1f;

	private Axis axis
	{
		get
		{
			if (m_Direction != Direction.LeftToRight && m_Direction != Direction.RightToLeft)
			{
				return Axis.Vertical;
			}
			return Axis.Horizontal;
		}
	}

	private bool reverseValue
	{
		get
		{
			if (m_Direction != Direction.RightToLeft)
			{
				return m_Direction == Direction.TopToBottom;
			}
			return true;
		}
	}

	public virtual void SetValueWithoutNotify(float input)
	{
		Set(input, sendCallback: false);
	}

	protected LSlider()
	{
		if (m_ValueTweenRunner == null)
		{
			m_ValueTweenRunner = new YTweenRunner<YFloatTween>();
		}
		m_ValueTweenRunner.Init(this);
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

	protected override void OnEnable()
	{
		base.OnEnable();
		UpdateCachedReferences();
		Set(m_Value, sendCallback: false);
		UpdateVisuals();
	}

	protected override void OnDisable()
	{
		m_Tracker.Clear();
		base.OnDisable();
	}

	public void ClearBindings()
	{
		m_OnDown?.RemoveAllListeners();
		m_OnUp?.RemoveAllListeners();
		m_OnDragBegin?.RemoveAllListeners();
		m_OnDragEnd?.RemoveAllListeners();
		m_OnValueChanged?.RemoveAllListeners();
		m_OnTweenComplete?.RemoveAllListeners();
	}

	protected override void OnDestroy()
	{
		ClearBindings();
		base.OnDestroy();
	}

	protected virtual void Update()
	{
		if (m_DelayedUpdateVisuals)
		{
			m_DelayedUpdateVisuals = false;
			Set(m_Value, sendCallback: false);
			UpdateVisuals();
		}
		if (!Mathf.Approximately(m_AutoDeltaValue, 0f) && Time.time - m_LastApplyDeltaTime >= 0.167f)
		{
			float num = Mathf.Clamp(value + m_AutoDeltaValue, minValue, maxValue);
			if (num != value)
			{
				Set(num);
			}
			m_LastApplyDeltaTime = Time.time;
		}
	}

	protected override void OnDidApplyAnimationProperties()
	{
		m_Value = ClampValue(m_Value);
		float num = normalizedValue;
		if (m_FillContainerRect != null)
		{
			if (!(m_FillImage != null) || m_FillImage.type != Image.Type.Filled)
			{
				num = (reverseValue ? (1f - m_FillRect.anchorMin.get_Item((int)axis)) : m_FillRect.anchorMax.get_Item((int)axis));
			}
			else
			{
				num = m_FillImage.fillAmount;
			}
		}
		else if (m_HandleContainerRect != null)
		{
			num = (reverseValue ? (1f - m_HandleRect.anchorMin.get_Item((int)axis)) : m_HandleRect.anchorMin.get_Item((int)axis));
		}
		UpdateVisuals();
		if (num != normalizedValue)
		{
			UISystemProfilerApi.AddMarker("Slider.value", this);
			onValueChanged.Invoke(m_Value);
		}
	}

	private void UpdateCachedReferences()
	{
		if ((bool)m_FillRect && m_FillRect != (RectTransform)transform)
		{
			m_FillTransform = m_FillRect.transform;
			m_FillImage = m_FillRect.GetComponent<Image>();
			if (m_FillTransform.parent != null)
			{
				m_FillContainerRect = m_FillTransform.parent.GetComponent<RectTransform>();
			}
		}
		else
		{
			m_FillRect = null;
			m_FillContainerRect = null;
			m_FillImage = null;
		}
		if ((bool)m_HandleRect && m_HandleRect != (RectTransform)transform)
		{
			m_HandleTransform = m_HandleRect.transform;
			if (m_HandleTransform.parent != null)
			{
				m_HandleContainerRect = m_HandleTransform.parent.GetComponent<RectTransform>();
			}
		}
		else
		{
			m_HandleRect = null;
			m_HandleContainerRect = null;
		}
	}

	private float ClampValue(float input)
	{
		float num = Mathf.Clamp(input, minValue, maxValue);
		if (wholeNumbers)
		{
			num = Mathf.Round(num);
		}
		return num;
	}

	protected virtual void Set(float input, bool sendCallback = true)
	{
		float num = ClampValue(input);
		if (m_Value != num)
		{
			m_ValueTweenRunner.StopTween();
			if (tween)
			{
				TweenValue(num);
			}
			else
			{
				m_Value = num;
				UpdateVisuals();
			}
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Slider.value", this);
				m_OnValueChanged.Invoke(num);
			}
		}
	}

	protected void TweenValue(float newValue)
	{
		YFloatTween info = default;
		info.duration = tweenDuration;
		info.startValue = m_Value;
		info.targetValue = newValue;
		info.AddOnChangedCallback((float val, bool finish) =>
		{
			m_Value = val;
			UpdateVisuals();
			if (finish)
			{
				onTweenComplete?.Invoke();
			}
		});
		m_ValueTweenRunner.StartTween(info);
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		if (IsActive())
		{
			UpdateVisuals();
		}
	}

	private void UpdateVisuals()
	{
		m_Tracker.Clear();
		if (m_FillContainerRect != null)
		{
			m_Tracker.Add(this, m_FillRect, DrivenTransformProperties.Anchors);
			Vector2 zero = Vector2.zero;
			Vector2 one = Vector2.one;
			if (m_FillImage != null && m_FillImage.type == Image.Type.Filled)
			{
				m_FillImage.fillAmount = m_viewNormalizedValue;
			}
			else if (reverseValue)
			{
				zero.set_Item((int)axis, 1f - m_viewNormalizedValue);
			}
			else
			{
				one.set_Item((int)axis, m_viewNormalizedValue);
			}
			m_FillRect.anchorMin = zero;
			m_FillRect.anchorMax = one;
			if (limitToHide && fillRect.gameObject.activeSelf != m_Value > minViewValue)
			{
				fillRect.gameObject.SetActive(m_Value > minViewValue);
			}
		}
		if (m_HandleContainerRect != null)
		{
			m_Tracker.Add(this, m_HandleRect, DrivenTransformProperties.Anchors);
			Vector2 zero2 = Vector2.zero;
			Vector2 one2 = Vector2.one;
			Axis index = axis;
			float num;
			one2.set_Item((int)axis, num = (reverseValue ? (1f - m_viewNormalizedValue) : m_viewNormalizedValue));
			zero2.set_Item((int)index, num);
			m_HandleRect.anchorMin = zero2;
			m_HandleRect.anchorMax = one2;
		}
		if (m_Text != null || m_TextMeshPro != null)
		{
			string text = "";
			switch (m_TextType)
			{
			case TextType.Percent:
				text = $"{Mathf.FloorToInt((reverseValue ? (1f - normalizedValue) : normalizedValue) * 100f)}%";
				break;
			case TextType.Value:
				text = $"{value}";
				break;
			case TextType.CurAndMax:
				text = $"{value}/{maxValue}";
				break;
			}
			if (m_Text != null)
			{
				m_Text.text = text;
			}
			if (m_TextMeshPro != null)
			{
				m_TextMeshPro.text = text;
			}
		}
	}

	private void UpdateDrag(PointerEventData eventData, Camera cam)
	{
		RectTransform rectTransform = m_HandleContainerRect ?? m_FillContainerRect;
		if (rectTransform != null && rectTransform.rect.size.get_Item((int)axis) > 0f)
		{
			Vector2 position = Vector2.zero;
			if (MultipleDisplayUtilities2.GetRelativeMousePositionForDrag(eventData, ref position) && RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, position, cam, out var localPoint))
			{
				localPoint -= rectTransform.rect.position;
				float num = Mathf.Clamp01((localPoint - m_Offset).get_Item((int)axis) / rectTransform.rect.size.get_Item((int)axis));
				normalizedValue = (reverseValue ? (1f - num) : num);
			}
		}
	}

	private bool MayDrag(PointerEventData eventData)
	{
		if (IsActive() && IsInteractable())
		{
			return eventData.button == PointerEventData.InputButton.Left;
		}
		return false;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (!MayDrag(eventData))
		{
			return;
		}
		if (m_triggerAudioType == ToggleTriggerType.Down || m_triggerAudioType == ToggleTriggerType.Both)
		{
			playAudioProvider?.Invoke("sliderDownAudio", eventDownName);
		}
		base.OnPointerDown(eventData);
		m_Offset = Vector2.zero;
		if (m_HandleContainerRect != null && RectTransformUtility.RectangleContainsScreenPoint(m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.enterEventCamera))
		{
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.pressEventCamera, out var localPoint))
			{
				m_Offset = localPoint;
			}
		}
		else
		{
			UpdateDrag(eventData, eventData.pressEventCamera);
		}
		m_OnDown.Invoke();
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		if (MayDrag(eventData))
		{
			if (m_triggerAudioType == ToggleTriggerType.Up || m_triggerAudioType == ToggleTriggerType.Both)
			{
				playAudioProvider?.Invoke("sliderUpAudio", eventUpName);
			}
			base.OnPointerUp(eventData);
			m_OnUp.Invoke();
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (MayDrag(eventData))
		{
			UpdateDrag(eventData, eventData.pressEventCamera);
		}
	}

	public override void OnMove(AxisEventData eventData)
	{
		if (!IsActive() || !IsInteractable() || InputManager.IsEnableGamePad)
		{
			base.OnMove(eventData);
			return;
		}
		switch (eventData.moveDir)
		{
		case MoveDirection.Left:
			if (axis == Axis.Horizontal && FindSelectableOnLeft() == null)
			{
				Set(reverseValue ? (value + stepSize) : (value - stepSize));
			}
			else
			{
				base.OnMove(eventData);
			}
			break;
		case MoveDirection.Right:
			if (axis == Axis.Horizontal && FindSelectableOnRight() == null)
			{
				Set(reverseValue ? (value - stepSize) : (value + stepSize));
			}
			else
			{
				base.OnMove(eventData);
			}
			break;
		case MoveDirection.Up:
			if (axis == Axis.Vertical && FindSelectableOnUp() == null)
			{
				Set(reverseValue ? (value - stepSize) : (value + stepSize));
			}
			else
			{
				base.OnMove(eventData);
			}
			break;
		case MoveDirection.Down:
			if (axis == Axis.Vertical && FindSelectableOnDown() == null)
			{
				Set(reverseValue ? (value + stepSize) : (value - stepSize));
			}
			else
			{
				base.OnMove(eventData);
			}
			break;
		}
	}

	public override Selectable FindSelectableOnLeft()
	{
		if (navigation.mode == Navigation.Mode.Automatic && axis == Axis.Horizontal)
		{
			return null;
		}
		return base.FindSelectableOnLeft();
	}

	public override Selectable FindSelectableOnRight()
	{
		if (navigation.mode == Navigation.Mode.Automatic && axis == Axis.Horizontal)
		{
			return null;
		}
		return base.FindSelectableOnRight();
	}

	public override Selectable FindSelectableOnUp()
	{
		if (navigation.mode == Navigation.Mode.Automatic && axis == Axis.Vertical)
		{
			return null;
		}
		return base.FindSelectableOnUp();
	}

	public override Selectable FindSelectableOnDown()
	{
		if (navigation.mode == Navigation.Mode.Automatic && axis == Axis.Vertical)
		{
			return null;
		}
		return base.FindSelectableOnDown();
	}

	public virtual void OnInitializePotentialDrag(PointerEventData eventData)
	{
		eventData.useDragThreshold = false;
	}

	public void SetDirection(Direction direction, bool includeRectLayouts)
	{
		Axis axis = this.axis;
		bool flag = reverseValue;
		this.direction = direction;
		if (includeRectLayouts)
		{
			if (this.axis != axis)
			{
				RectTransformUtility.FlipLayoutAxes(transform as RectTransform, keepPositioning: true, recursive: true);
			}
			if (reverseValue != flag)
			{
				RectTransformUtility.FlipLayoutOnAxis(transform as RectTransform, (int)this.axis, keepPositioning: true, recursive: true);
			}
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		m_OnDragBegin?.Invoke();
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		m_OnDragEnd?.Invoke();
	}

	public void SetAutoDeltaValue(float newDeltaValue, bool changeImmediate = true)
	{
		m_AutoDeltaValue = newDeltaValue;
		if (changeImmediate)
		{
			Set(value + newDeltaValue);
			m_LastApplyDeltaTime = Time.time;
		}
	}
}
