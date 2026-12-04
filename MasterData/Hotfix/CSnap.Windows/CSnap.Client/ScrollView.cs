using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

[DisallowMultipleComponent]
public class ScrollView : ScrollRect
{
	public bool inRefresh;

	private Action onRefreshView;

	private Action onBeginDrag;

	private Action onEndDrag;

	public void InitScrollView(bool isvertical, Action refreshCallback)
	{
		vertical = isvertical;
		horizontal = !isvertical;
		viewport.pivot = Vector2.up;
		content.pivot = Vector2.up;
		content.anchorMin = Vector2.up;
		content.anchorMax = Vector2.up;
		content.anchoredPosition = Vector2.zero;
		onRefreshView = refreshCallback;
	}

	public void SetDragCallback(Action beginDragCallback, Action endDragCallback)
	{
		onBeginDrag = beginDragCallback;
		onEndDrag = endDragCallback;
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
		onBeginDrag?.Invoke();
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		base.OnEndDrag(eventData);
		onEndDrag?.Invoke();
	}

	protected override void SetContentAnchoredPosition(Vector2 position)
	{
		base.SetContentAnchoredPosition(position);
		if (!inRefresh)
		{
			onRefreshView?.Invoke();
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		onRefreshView?.Invoke();
	}

	protected override void SetNormalizedPosition(float value, int axis)
	{
		base.SetNormalizedPosition(value, axis);
		if (!inRefresh)
		{
			onRefreshView?.Invoke();
		}
	}
}
