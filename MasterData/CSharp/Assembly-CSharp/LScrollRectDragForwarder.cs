using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class LScrollRectDragForwarder : MonoBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	private LScrollRect _self;

	private LScrollRect _parent;

	private bool ShouldForward
	{
		get
		{
			if (_self != null && _self.disableScroll)
			{
				return _parent != null;
			}
			return false;
		}
	}

	private void Awake()
	{
		_self = GetComponent<LScrollRect>();
		if ((bool)transform.parent)
		{
			_parent = transform.parent.GetComponentInParent<LScrollRect>();
		}
	}

	public void OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (ShouldForward)
		{
			ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.initializePotentialDrag);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (ShouldForward)
		{
			ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (ShouldForward)
		{
			ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.dragHandler);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (ShouldForward)
		{
			ExecuteEvents.Execute(_parent.gameObject, eventData, ExecuteEvents.endDragHandler);
		}
	}
}
