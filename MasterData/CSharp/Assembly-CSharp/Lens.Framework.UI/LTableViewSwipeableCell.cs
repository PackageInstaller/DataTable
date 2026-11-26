using System;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LayoutElement))]
public class LTableViewSwipeableCell : LTableViewCell, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[Serializable]
	public class DragEvent : UnityEvent2<Vector2>
	{
	}

	public bool swipeGesture;

	private bool m_IsSwiping;

	[SerializeField]
	private DragEvent m_OnDrag = new DragEvent();

	[SerializeField]
	private DragEvent m_OnDragBegin = new DragEvent();

	[SerializeField]
	private DragEvent m_OnDragEnd = new DragEvent();

	public DragEvent onDrag
	{
		get
		{
			return m_OnDrag;
		}
		set
		{
			m_OnDrag = value;
		}
	}

	public DragEvent onDragBegin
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

	public DragEvent onDragEnd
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

	public void OnBeginDrag(PointerEventData eventData)
	{
		Vector2 delta = eventData.delta;
		m_IsSwiping = swipeGesture && Mathf.Abs(delta.x) > Mathf.Abs(delta.y);
		if (m_IsSwiping)
		{
			onDragBegin?.Invoke(eventData.position);
		}
		else
		{
			PassEventToParents(eventData, ExecuteEvents.beginDragHandler);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if ((bool)eventData.pointerPress)
		{
			ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerUpHandler);
			eventData.eligibleForClick = false;
			eventData.pointerPress = null;
			eventData.rawPointerPress = null;
		}
		if (m_IsSwiping)
		{
			onDrag?.Invoke(eventData.position);
		}
		else
		{
			PassEventToParents(eventData, ExecuteEvents.dragHandler);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (m_IsSwiping)
		{
			onDragEnd?.Invoke(eventData.position);
		}
		else
		{
			PassEventToParents(eventData, ExecuteEvents.endDragHandler);
		}
	}

	private GameObject _GetHandlerInParents<T>(Transform parent, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
	{
		if (!parent)
		{
			return null;
		}
		GameObject eventHandler = ExecuteEvents.GetEventHandler<T>(parent.gameObject);
		if ((bool)eventHandler && (bool)m_TableView && eventHandler == m_TableView.gameObject && m_TableView.disableScroll)
		{
			return _GetHandlerInParents(eventHandler.transform.parent, function);
		}
		return eventHandler;
	}

	private void PassEventToParents<T>(PointerEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
	{
		GameObject gameObject = _GetHandlerInParents(transform.parent, function);
		if ((bool)gameObject)
		{
			ExecuteEvents.Execute(gameObject, data, function);
		}
	}

	private void OnDestroy()
	{
		m_OnDrag?.RemoveAllListeners();
		m_OnDragBegin?.RemoveAllListeners();
		m_OnDragEnd?.RemoveAllListeners();
	}
}
