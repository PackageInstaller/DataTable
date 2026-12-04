using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace CSnap.Client;

[RequireComponent(typeof(RaycastFilter))]
public class EventDragListener : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public class ListenDragEvent : UnityEvent<BaseEventData>
	{
	}

	public class ListenBeginDragEvent : UnityEvent<BaseEventData>
	{
	}

	public class ListenEndDragEvent : UnityEvent<BaseEventData>
	{
	}

	private ListenDragEvent _onDrag = new ListenDragEvent();

	private ListenBeginDragEvent _onBeginDrag = new ListenBeginDragEvent();

	private ListenEndDragEvent _onEndDrag = new ListenEndDragEvent();

	public ListenDragEvent onDrag => _onDrag;

	public ListenBeginDragEvent onBeginDrag => _onBeginDrag;

	public ListenEndDragEvent onEndDrag => _onEndDrag;

	void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
	{
		_onBeginDrag?.Invoke(eventData);
	}

	void IDragHandler.OnDrag(PointerEventData eventData)
	{
		_onDrag?.Invoke(eventData);
	}

	void IEndDragHandler.OnEndDrag(PointerEventData eventData)
	{
		_onEndDrag?.Invoke(eventData);
	}
}
