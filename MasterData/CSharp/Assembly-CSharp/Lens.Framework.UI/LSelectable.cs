using System;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LSelectable : Selectable, ILNavigation
{
	[Serializable]
	public class SelectableSelectedEvent : UnityEvent2
	{
	}

	[Serializable]
	public class SelectableSelectedEventWithData : UnityEvent2<BaseEventData>
	{
	}

	public delegate bool HorizontalNavigationHandler(LSelectable source, MoveDirection direction, out Selectable target);

	[Header("Selected Indicator Settings")]
	[SerializeField]
	[Tooltip("选中框类型")]
	private ESelectableIndicatorType m_IndicatorType = ESelectableIndicatorType.BigCorner;

	[SerializeField]
	[Tooltip("选中框缩放（相对于按钮大小）")]
	private Vector3 m_IndicatorScale = Vector3.one;

	[SerializeField]
	[Tooltip("选中框位置偏移")]
	private Vector3 m_IndicatorOffset = Vector3.zero;

	[SerializeField]
	[Tooltip("选中框旋转（欧拉角）")]
	private Vector3 m_IndicatorRotator = Vector3.zero;

	[SerializeField]
	[Tooltip("选中框外边距")]
	private float m_IndicatorPadding = 10f;

	[SerializeField]
	private SelectableSelectedEvent m_OnSelected = new SelectableSelectedEvent();

	private SelectableSelectedEventWithData m_OnSelectedWithData = new SelectableSelectedEventWithData();

	[SerializeField]
	private SelectableSelectedEvent m_OnDeselected = new SelectableSelectedEvent();

	[SerializeField]
	private bool m_ShouldBeManaged = true;

	protected bool m_ShouldAutoSubmitAfterNavigate;

	[SerializeField]
	protected ESelectablePointEventType m_SelectablePointEventType;

	private bool m_navigationApplied;

	public ESelectableIndicatorType IndicatorType => m_IndicatorType;

	public Vector3 IndicatorScale => m_IndicatorScale;

	public Vector3 IndicatorOffset => m_IndicatorOffset;

	public Vector3 IndicatorRotator => m_IndicatorRotator;

	public float IndicatorPadding => m_IndicatorPadding;

	public SelectableSelectedEvent onSelected
	{
		get
		{
			return m_OnSelected;
		}
		set
		{
			m_OnSelected = value;
		}
	}

	public SelectableSelectedEventWithData onSelectedWithData
	{
		get
		{
			return m_OnSelectedWithData;
		}
		set
		{
			m_OnSelectedWithData = value;
		}
	}

	public SelectableSelectedEvent onDeselected
	{
		get
		{
			return m_OnDeselected;
		}
		set
		{
			m_OnDeselected = value;
		}
	}

	public HorizontalNavigationHandler horizontalNavigationOverride { get; set; }

	public bool AutoSubmitAfterNavigate => m_ShouldAutoSubmitAfterNavigate;

	public event Action<MoveDirection, Selectable> OnFindSelectable;

	protected override void Awake()
	{
		base.Awake();
		if (!m_navigationApplied)
		{
			Navigation navigation = base.navigation;
			navigation.mode = Navigation.Mode.None;
			base.navigation = navigation;
		}
	}

	protected override void OnDestroy()
	{
		onSelected.RemoveAllListeners();
		onDeselected.RemoveAllListeners();
		onSelectedWithData.RemoveAllListeners();
		base.OnDestroy();
	}

	public virtual void SetNavigation(bool enabled)
	{
		Navigation navigation = base.navigation;
		navigation.mode = (enabled ? Navigation.Mode.Automatic : Navigation.Mode.None);
		base.navigation = navigation;
		m_navigationApplied = enabled;
	}

	public virtual void SetNavigation(Navigation nav)
	{
		navigation = nav;
		m_navigationApplied = nav.mode != Navigation.Mode.None;
	}

	public virtual bool IsNavigationEnabled()
	{
		return navigation.mode != Navigation.Mode.None;
	}

	public virtual void SetShouldBeManaged(bool shouldBeNavigated)
	{
		m_ShouldBeManaged = shouldBeNavigated;
	}

	public virtual bool ShouldBeManaged()
	{
		return m_ShouldBeManaged;
	}

	public void SetAutoSubmitAfterNavigate(bool isEnabled)
	{
		m_ShouldAutoSubmitAfterNavigate = isEnabled;
	}

	protected override void DoStateTransition(SelectionState state, bool instant)
	{
		if (state == SelectionState.Selected && InputManager.IsEnableGamePad)
		{
			state = SelectionState.Highlighted;
		}
		base.DoStateTransition(state, instant);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		m_OnSelected?.Invoke();
		m_OnSelectedWithData?.Invoke(eventData);
		if (InputManager.IsEnableGamePad && (m_SelectablePointEventType == ESelectablePointEventType.PointEnterWhenSelect || m_SelectablePointEventType == ESelectablePointEventType.Both))
		{
			PointerEventData eventData2 = new PointerEventData(EventSystem.current);
			OnPointerEnter(eventData2);
		}
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		m_OnDeselected?.Invoke();
		if (InputManager.IsEnableGamePad && (m_SelectablePointEventType == ESelectablePointEventType.PointExitWhenDeselect || m_SelectablePointEventType == ESelectablePointEventType.Both))
		{
			PointerEventData eventData2 = new PointerEventData(EventSystem.current);
			OnPointerExit(eventData2);
		}
	}

	public virtual void Deselect()
	{
		if (!(EventSystem.current == null) && EventSystem.current.currentSelectedGameObject == gameObject)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	public virtual void SetIndicatorType(ESelectableIndicatorType type)
	{
		m_IndicatorType = type;
	}

	public virtual void SetIndicatorScale(Vector2 scale)
	{
		m_IndicatorScale = scale;
	}

	public virtual void SetIndicatorOffset(Vector2 offset)
	{
		m_IndicatorOffset = offset;
	}

	public virtual void SetIndicatorRotator(Vector3 rotator)
	{
		m_IndicatorRotator = rotator;
	}

	public virtual void SetIndicatorPadding(float padding)
	{
		m_IndicatorPadding = padding;
	}

	public virtual void SetNavigateHighlighted(bool highlighted)
	{
	}

	public override Selectable FindSelectableOnLeft()
	{
		if (horizontalNavigationOverride != null && horizontalNavigationOverride(this, MoveDirection.Left, out var target))
		{
			return target;
		}
		Selectable selectable = base.FindSelectableOnLeft();
		OnFindSelectable?.Invoke(MoveDirection.Left, selectable);
		return selectable;
	}

	public override Selectable FindSelectableOnRight()
	{
		if (horizontalNavigationOverride != null && horizontalNavigationOverride(this, MoveDirection.Right, out var target))
		{
			return target;
		}
		Selectable selectable = base.FindSelectableOnRight();
		OnFindSelectable?.Invoke(MoveDirection.Right, selectable);
		return selectable;
	}

	public override Selectable FindSelectableOnUp()
	{
		Selectable selectable = base.FindSelectableOnUp();
		OnFindSelectable?.Invoke(MoveDirection.Up, selectable);
		return selectable;
	}

	public override Selectable FindSelectableOnDown()
	{
		Selectable selectable = base.FindSelectableOnDown();
		OnFindSelectable?.Invoke(MoveDirection.Down, selectable);
		return selectable;
	}
}
