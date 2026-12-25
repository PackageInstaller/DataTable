using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class EventTriggerDragListener : EventTrigger
{
	public delegate void VoidDelegate(GameObject p1, PointerEventData p2);

	public VoidDelegate onClick;

	public VoidDelegate onDown;

	public VoidDelegate onEnter;

	public VoidDelegate onExit;

	public VoidDelegate onUp;

	public VoidDelegate onDrag;

	public VoidDelegate onBeginDrag;

	public VoidDelegate onEndDrag;

	public static EventTriggerDragListener Get(GameObject p1)
	{
		EventTriggerDragListener eventTriggerDragListener = p1.GetComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener == null)
		{
			eventTriggerDragListener = p1.AddComponent<EventTriggerDragListener>();
		}
		return eventTriggerDragListener;
	}

	public override void OnPointerClick(PointerEventData p1)
	{
		base.OnPointerClick(p1);
		if (onClick != null)
		{
			onClick(gameObject, p1);
		}
	}

	public override void OnPointerDown(PointerEventData p1)
	{
		base.OnPointerDown(p1);
		if (onDown != null)
		{
			onDown(gameObject, p1);
		}
	}

	public override void OnPointerEnter(PointerEventData p1)
	{
		base.OnPointerEnter(p1);
		if (onEnter != null)
		{
			onEnter(gameObject, p1);
		}
	}

	public override void OnPointerExit(PointerEventData p1)
	{
		base.OnPointerExit(p1);
		if (onExit != null)
		{
			onExit(gameObject, p1);
		}
	}

	public override void OnPointerUp(PointerEventData p1)
	{
		base.OnPointerUp(p1);
		if (onUp != null)
		{
			onUp(gameObject, p1);
		}
	}

	public override void OnDrag(PointerEventData p1)
	{
		base.OnDrag(p1);
		if (onDrag != null)
		{
			onDrag(gameObject, p1);
		}
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		base.OnBeginDrag(p1);
		if (onBeginDrag != null)
		{
			onBeginDrag(gameObject, p1);
		}
	}

	public override void OnEndDrag(PointerEventData p1)
	{
		base.OnEndDrag(p1);
		if (onEndDrag != null)
		{
			onEndDrag(gameObject, p1);
		}
	}
}
