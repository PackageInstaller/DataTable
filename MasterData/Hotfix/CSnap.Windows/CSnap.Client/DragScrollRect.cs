using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CSnap.Client;

public class DragScrollRect : ScrollRect
{
	public UnityEvent OnDragBegin;

	public UnityEvent OnDragEnd;

	public UnityEvent OnDraging;

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
		if (eventData.button == PointerEventData.InputButton.Left && IsActive())
		{
			OnDragBegin?.Invoke();
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		if (eventData.button == PointerEventData.InputButton.Left && IsActive())
		{
			OnDraging?.Invoke();
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		base.OnEndDrag(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			OnDragEnd?.Invoke();
		}
	}
}
