using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class EventTriggerEndDragListener : MonoBehaviour, IEndDragHandler, IEventSystemHandler
{
	public delegate void VoidDelegate(GameObject _1, PointerEventData _1);

	public VoidDelegate onEndDrag;

	public static EventTriggerEndDragListener Get(GameObject _1)
	{
		EventTriggerEndDragListener eventTriggerEndDragListener = _1.GetComponent<EventTriggerEndDragListener>();
		if (eventTriggerEndDragListener == null)
		{
			eventTriggerEndDragListener = _1.AddComponent<EventTriggerEndDragListener>();
		}
		return eventTriggerEndDragListener;
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (onEndDrag != null)
		{
			onEndDrag(gameObject, _1);
		}
	}
}
