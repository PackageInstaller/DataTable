using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class EventTriggerListener : EventTrigger
{
	public delegate void VoidDelegate(GameObject p1);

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

	public static EventTriggerListener Get(GameObject p1)
	{
		EventTriggerListener eventTriggerListener = p1.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = p1.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public static EventTriggerListener Get(Transform p1)
	{
		EventTriggerListener eventTriggerListener = p1.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = p1.gameObject.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public override void OnPointerClick(PointerEventData p1)
	{
		if (UIControllerBase.CheckAndUpdateCurrFrameButtonClickStateInfo() && onClick != null)
		{
			onClick(gameObject);
		}
	}

	public override void OnPointerUp(PointerEventData p1)
	{
		if (onUp != null)
		{
			onUp(gameObject);
		}
	}

	public override void OnPointerDown(PointerEventData p1)
	{
		if (onDown != null)
		{
			onDown(gameObject);
		}
	}

	public override void OnPointerEnter(PointerEventData p1)
	{
		if (onEnter != null)
		{
			onEnter(gameObject);
		}
	}

	public override void OnPointerExit(PointerEventData p1)
	{
		if (onExit != null)
		{
			onExit(gameObject);
		}
	}

	public override void OnSelect(BaseEventData p1)
	{
		if (onSelect != null)
		{
			onSelect(gameObject);
		}
	}

	public override void OnDeselect(BaseEventData p1)
	{
		if (onDeselect != null)
		{
			onDeselect(gameObject);
		}
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		if (onBeginDrag != null)
		{
			onBeginDrag(gameObject);
		}
	}

	public override void OnEndDrag(PointerEventData p1)
	{
		if (onEndDrag != null)
		{
			onEndDrag(gameObject);
		}
	}

	public override void OnUpdateSelected(BaseEventData p1)
	{
		if (onUpdateSelect != null)
		{
			onUpdateSelect(gameObject);
		}
	}
}
