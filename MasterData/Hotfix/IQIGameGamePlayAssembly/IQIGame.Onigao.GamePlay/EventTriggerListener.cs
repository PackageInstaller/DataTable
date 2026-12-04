using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class EventTriggerListener : EventTrigger
{
	public delegate void BaseEventDelegate(GameObject go, BaseEventData eventData);

	public delegate void PointerEventDelegate(GameObject go, PointerEventData eventData);

	private PointerEventData m_lastPointerData;

	public bool DeselectTriggerEndDrag { get; set; } = true;

	public event PointerEventDelegate onClick;

	public event PointerEventDelegate onDown;

	public event PointerEventDelegate onEnter;

	public event PointerEventDelegate onExit;

	public event PointerEventDelegate onUp;

	public event BaseEventDelegate onSelect;

	public event BaseEventDelegate onUpdateSelect;

	public event BaseEventDelegate onDeselect;

	public event PointerEventDelegate onBeginDrag;

	public event PointerEventDelegate onDrag;

	public event PointerEventDelegate onEndDrag;

	private void Start()
	{
		if (!GetComponent<Selectable>())
		{
			gameObject.AddComponent<Selectable>().transition = Selectable.Transition.None;
		}
	}

	public static EventTriggerListener Get(GameObject go)
	{
		if (go == null)
		{
			LogGame.LogError("EventTriggerListener_go_is_NULL");
			return null;
		}
		EventTriggerListener eventTriggerListener = go.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = go.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public static EventTriggerListener Get(Component component)
	{
		if (component == null)
		{
			return null;
		}
		return Get(component.gameObject);
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (onBeginDrag != null)
		{
			onBeginDrag(gameObject, eventData);
		}
		m_lastPointerData = eventData;
	}

	public override void OnDrag(PointerEventData eventData)
	{
		if (onDrag != null)
		{
			onDrag(gameObject, eventData);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		if (onEndDrag != null)
		{
			onEndDrag(gameObject, eventData);
		}
		m_lastPointerData = null;
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && onClick != null)
		{
			onClick(gameObject, eventData);
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (onDown != null)
		{
			onDown(gameObject, eventData);
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (onEnter != null)
		{
			onEnter(gameObject, eventData);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (onExit != null)
		{
			onExit(gameObject, eventData);
		}
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		if (onUp != null)
		{
			onUp(gameObject, eventData);
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		if (onSelect != null)
		{
			onSelect(gameObject, eventData);
		}
	}

	public override void OnUpdateSelected(BaseEventData eventData)
	{
		if (onUpdateSelect != null)
		{
			onUpdateSelect(gameObject, eventData);
		}
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		if (onDeselect != null)
		{
			onDeselect(gameObject, eventData);
		}
		if (DeselectTriggerEndDrag && m_lastPointerData != null && m_lastPointerData.pointerDrag == gameObject)
		{
			onEndDrag?.Invoke(gameObject, m_lastPointerData);
		}
	}
}
