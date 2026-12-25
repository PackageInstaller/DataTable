using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class ClickPenetrator : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	public Action<PointerEventData> OnClick;

	public Action<PointerEventData, int> OnDragStep;

	public void OnBeginDrag(PointerEventData p1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(p1, -1);
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(p1, 0);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (OnDragStep != null)
		{
			OnDragStep(p1, 1);
		}
	}

	void IPointerClickHandler.OnPointerClick(PointerEventData p1)
	{
		if (OnClick != null && !p1.dragging)
		{
			OnClick(p1);
		}
		if (OnDragStep != null)
		{
			OnDragStep(p1, 1);
		}
	}
}
