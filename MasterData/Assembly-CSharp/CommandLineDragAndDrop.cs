using UnityEngine;
using UnityEngine.EventSystems;

public class CommandLineDragAndDrop : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler
{
	public Transform target;

	public CommandLineCore cliCore;

	private Vector3 dist;

	public void OnBeginDrag(PointerEventData _1)
	{
		if (cliCore.draggableWindow)
		{
			dist = target.position - Input.mousePosition;
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		if (cliCore.draggableWindow)
		{
			target.position = Input.mousePosition + dist;
		}
	}
}
