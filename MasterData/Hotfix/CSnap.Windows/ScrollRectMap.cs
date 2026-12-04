using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectMap : ScrollRect
{
	public override void OnDrag(PointerEventData eventData)
	{
		if (Input.touchCount <= 1)
		{
			base.OnDrag(eventData);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		base.OnEndDrag(eventData);
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (Input.touchCount <= 1)
		{
			base.OnBeginDrag(eventData);
		}
	}
}
