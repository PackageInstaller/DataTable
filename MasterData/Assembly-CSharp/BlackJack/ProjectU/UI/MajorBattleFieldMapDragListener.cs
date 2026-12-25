using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapDragListener : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
{
	private ScrollRect m_scroll;

	private int m_pointerId;

	private bool m_dragging;

	public event Action<bool> EventOnDraggingChanged;

	public void OnBeginDrag(PointerEventData p1)
	{
		if (p1.button != PointerEventData.InputButton.Left || m_dragging)
		{
			return;
		}
		if (m_scroll == null)
		{
			m_scroll = GetComponent<ScrollRect>();
		}
		if (!(m_scroll == null) && m_scroll.IsActive() && !(m_scroll.content == null))
		{
			m_pointerId = p1.pointerId;
			m_dragging = true;
			if (EventOnDraggingChanged != null)
			{
				EventOnDraggingChanged(obj: true);
			}
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (m_dragging && p1.pointerId == m_pointerId)
		{
			CancelDrag();
		}
	}

	public void CancelDrag()
	{
		if (m_dragging)
		{
			m_dragging = false;
			if (EventOnDraggingChanged != null)
			{
				EventOnDraggingChanged(obj: false);
			}
		}
	}

	private void OnDisable()
	{
		CancelDrag();
	}

	private void OnApplicationFocus(bool p1)
	{
		if (!p1)
		{
			CancelDrag();
		}
	}
}
