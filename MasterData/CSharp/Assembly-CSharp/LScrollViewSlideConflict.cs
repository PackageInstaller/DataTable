using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LScrollViewSlideConflict : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private enum Direction
	{
		Horizontal,
		Vertical
	}

	private ScrollRect _parent;

	private ScrollRect self;

	private Direction _direction;

	private Direction _beginDragDirection;

	public void Awake()
	{
		self = GetComponent<ScrollRect>();
		if ((bool)transform.parent)
		{
			_parent = transform.parent.GetComponentInParent<ScrollRect>();
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if ((bool)_parent)
		{
			_beginDragDirection = ((!(Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))) ? Direction.Vertical : Direction.Horizontal);
			if (_beginDragDirection != _direction)
			{
				ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
			}
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if ((bool)_parent && _beginDragDirection != _direction)
		{
			ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.dragHandler);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if ((bool)_parent && _beginDragDirection != _direction)
		{
			ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.endDragHandler);
		}
	}

	public void OnScroll(PointerEventData data)
	{
		if ((bool)_parent && _beginDragDirection != _direction)
		{
			ExecuteEvents.Execute(_parent.gameObject, data, ExecuteEvents.scrollHandler);
		}
	}
}
