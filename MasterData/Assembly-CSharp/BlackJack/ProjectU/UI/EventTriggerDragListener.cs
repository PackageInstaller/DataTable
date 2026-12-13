using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class EventTriggerDragListener : EventTrigger
{
	public delegate void VoidDelegate(GameObject _1, PointerEventData _1);

	public VoidDelegate onClick;

	public VoidDelegate onDown;

	public VoidDelegate onEnter;

	public VoidDelegate onExit;

	public VoidDelegate onUp;

	public VoidDelegate onDrag;

	public VoidDelegate onBeginDrag;

	public VoidDelegate onEndDrag;

	public static EventTriggerDragListener Get(GameObject _1)
	{
		EventTriggerDragListener eventTriggerDragListener = _1.GetComponent<EventTriggerDragListener>();
		if (eventTriggerDragListener == null)
		{
			eventTriggerDragListener = _1.AddComponent<EventTriggerDragListener>();
		}
		return eventTriggerDragListener;
	}

	public override void OnPointerClick(PointerEventData _1)
	{
		base.OnPointerClick(_1);
		if (onClick != null)
		{
			onClick(gameObject, _1);
		}
	}

	public override void OnPointerDown(PointerEventData _1)
	{
		base.OnPointerDown(_1);
		if (onDown != null)
		{
			onDown(gameObject, _1);
		}
	}

	public override void OnPointerEnter(PointerEventData _1)
	{
		base.OnPointerEnter(_1);
		if (onEnter != null)
		{
			onEnter(gameObject, _1);
		}
	}

	public override void OnPointerExit(PointerEventData _1)
	{
		base.OnPointerExit(_1);
		if (onExit != null)
		{
			onExit(gameObject, _1);
		}
	}

	public override void OnPointerUp(PointerEventData _1)
	{
		base.OnPointerUp(_1);
		if (onUp != null)
		{
			onUp(gameObject, _1);
		}
	}

	public override void OnDrag(PointerEventData _1)
	{
		base.OnDrag(_1);
		if (onDrag != null)
		{
			onDrag(gameObject, _1);
		}
	}

	public override void OnBeginDrag(PointerEventData _1)
	{
		base.OnBeginDrag(_1);
		if (onBeginDrag != null)
		{
			onBeginDrag(gameObject, _1);
		}
	}

	public override void OnEndDrag(PointerEventData _1)
	{
		base.OnEndDrag(_1);
		if (onEndDrag != null)
		{
			onEndDrag(gameObject, _1);
		}
	}
}
