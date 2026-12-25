using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class DragRollScrollView : EventTrigger
{
	private IRollScrollView m_rollScrollView;

	protected bool m_isIndrag;

	public bool Drag()
	{
		return m_isIndrag;
	}

	public void SetRollScrollView(IRollScrollView p1)
	{
		m_rollScrollView = p1;
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		base.OnBeginDrag(p1);
		m_rollScrollView?.OnDragScrollViewBegin();
	}

	public override void OnDrag(PointerEventData p1)
	{
		base.OnDrag(p1);
		m_rollScrollView?.OnDragScrollViewMove(p1.delta);
		if (Mathf.Abs(p1.delta.y) > 0.5f)
		{
			m_isIndrag = true;
		}
	}

	public override void OnEndDrag(PointerEventData p1)
	{
		base.OnEndDrag(p1);
		m_rollScrollView?.OnDragScrollViewEnd();
		m_isIndrag = false;
	}
}
