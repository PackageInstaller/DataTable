using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class EventTriggerListener : EventTrigger
{
	public delegate void VoidDelegate(GameObject _1);

	public VoidDelegate onClick;

	public VoidDelegate onDown;

	public VoidDelegate onUp;

	public VoidDelegate onEnter;

	public VoidDelegate onExit;

	public VoidDelegate onSelect;

	public VoidDelegate onDeselect;

	public VoidDelegate onUpdateSelect;

	public VoidDelegate onBeginDrag;

	public VoidDelegate onEndDrag;

	public static EventTriggerListener Get(GameObject _1)
	{
		EventTriggerListener eventTriggerListener = _1.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = _1.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public static EventTriggerListener Get(Transform _1)
	{
		EventTriggerListener eventTriggerListener = _1.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = _1.gameObject.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public override void OnPointerClick(PointerEventData _1)
	{
		if (UIControllerBase.CheckAndUpdateCurrFrameButtonClickStateInfo() && onClick != null)
		{
			onClick(gameObject);
		}
	}

	public override void OnPointerUp(PointerEventData _1)
	{
		if (onUp != null)
		{
			onUp(gameObject);
		}
	}

	public override void OnPointerDown(PointerEventData _1)
	{
		if (onDown != null)
		{
			onDown(gameObject);
		}
	}

	public override void OnPointerEnter(PointerEventData _1)
	{
		if (onEnter != null)
		{
			onEnter(gameObject);
		}
	}

	public override void OnPointerExit(PointerEventData _1)
	{
		if (onExit != null)
		{
			onExit(gameObject);
		}
	}

	public override void OnSelect(BaseEventData _1)
	{
		if (onSelect != null)
		{
			onSelect(gameObject);
		}
	}

	public override void OnDeselect(BaseEventData _1)
	{
		if (onDeselect != null)
		{
			onDeselect(gameObject);
		}
	}

	public override void OnBeginDrag(PointerEventData _1)
	{
		if (onBeginDrag != null)
		{
			onBeginDrag(gameObject);
		}
	}

	public override void OnEndDrag(PointerEventData _1)
	{
		if (onEndDrag != null)
		{
			onEndDrag(gameObject);
		}
	}

	public override void OnUpdateSelected(BaseEventData _1)
	{
		if (onUpdateSelect != null)
		{
			onUpdateSelect(gameObject);
		}
	}
}
