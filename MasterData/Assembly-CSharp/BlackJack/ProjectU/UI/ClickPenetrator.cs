using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class ClickPenetrator : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	public Action<PointerEventData> OnClick;

	public Action<PointerEventData, int> OnDragStep;

	public void OnBeginDrag(PointerEventData _1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(_1, -1);
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(_1, 0);
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(_1, 1);
		}
	}

	void IPointerClickHandler.OnPointerClick(PointerEventData _1)
	{
		if (OnClick != null && !_1.dragging)
		{
			OnClick(_1);
		}
		if (OnDragStep != null)
		{
			OnDragStep(_1, 1);
		}
	}
}
