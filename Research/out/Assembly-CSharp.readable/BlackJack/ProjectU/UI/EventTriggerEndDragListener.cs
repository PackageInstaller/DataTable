using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class EventTriggerEndDragListener : MonoBehaviour, IEndDragHandler, IEventSystemHandler
{
	public delegate void VoidDelegate(GameObject p1, PointerEventData p2);

	public VoidDelegate onEndDrag;

	public static EventTriggerEndDragListener Get(GameObject p1)
	{
		EventTriggerEndDragListener eventTriggerEndDragListener = p1.GetComponent<EventTriggerEndDragListener>();
		if (eventTriggerEndDragListener == null)
		{
			eventTriggerEndDragListener = p1.AddComponent<EventTriggerEndDragListener>();
		}
		return eventTriggerEndDragListener;
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (onEndDrag != null)
		{
			onEndDrag(gameObject, p1);
		}
	}
}
