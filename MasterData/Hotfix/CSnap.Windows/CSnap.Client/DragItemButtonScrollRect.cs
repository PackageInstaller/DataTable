using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

public class DragItemButtonScrollRect : DragItemButton
{
	private Vector2 beginPosition = Vector2.zero;

	[SerializeField]
	private ScrollRect _scrollRect;

	private int _scrollRectStatus;

	[SerializeField]
	private bool _allowScrollUp;

	[SerializeField]
	private bool _allowScrollDown = true;

	[SerializeField]
	private bool _allowScrollLeft = true;

	[SerializeField]
	private bool _allowScrollRight = true;

	private bool _isDrag;

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1)
		{
			_scrollRectStatus = 1;
			beginPosition = new Vector2(eventData.position.x, eventData.position.y);
			_scrollRect?.OnBeginDrag(eventData);
			base.OnBeginDrag(eventData);
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1)
		{
			if (_isDrag)
			{
				_isDrag = false;
			}
			else
			{
				base.OnPointerClick(eventData);
			}
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left || GetTouchCount() > 1)
		{
			return;
		}
		if (_scrollRectStatus == 2)
		{
			_scrollRect?.OnDrag(eventData);
		}
		else if (_scrollRectStatus == 1)
		{
			if (!(eventData.position == beginPosition))
			{
				if (_allowScrollUp && eventData.position.y > beginPosition.y && Mathf.Abs(eventData.position.y - beginPosition.y) / Mathf.Abs(eventData.position.x - beginPosition.x) > Mathf.Tan(MathF.PI / 12f))
				{
					_scrollRectStatus = 0;
					_scrollRect?.OnEndDrag(eventData);
				}
				else if (_allowScrollDown && eventData.position.y < beginPosition.y && Mathf.Abs(eventData.position.y - beginPosition.y) / Mathf.Abs(eventData.position.x - beginPosition.x) > Mathf.Tan(MathF.PI / 12f))
				{
					_scrollRectStatus = 0;
					_scrollRect?.OnEndDrag(eventData);
				}
				else if (_allowScrollLeft && eventData.position.x < beginPosition.x && Mathf.Abs(eventData.position.x - beginPosition.x) / Mathf.Abs(eventData.position.y - beginPosition.y) > Mathf.Tan(MathF.PI / 12f))
				{
					_scrollRectStatus = 0;
					_scrollRect?.OnEndDrag(eventData);
				}
				else if (_allowScrollRight && eventData.position.x > beginPosition.x && Mathf.Abs(eventData.position.x - beginPosition.x) / Mathf.Abs(eventData.position.y - beginPosition.y) > Mathf.Tan(MathF.PI / 12f))
				{
					_scrollRectStatus = 0;
					_scrollRect?.OnEndDrag(eventData);
				}
				else
				{
					_scrollRectStatus = 2;
					_scrollRect?.OnDrag(eventData);
				}
				_isDrag = true;
			}
		}
		else if (_isBegin)
		{
			base.OnDrag(eventData);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		_isDrag = false;
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1)
		{
			if (_scrollRectStatus == 2)
			{
				_scrollRect?.OnEndDrag(eventData);
				_scrollRectStatus = 0;
			}
			base.OnEndDrag(eventData);
		}
	}
}
