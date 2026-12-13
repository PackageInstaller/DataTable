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

	public void SetRollScrollView(IRollScrollView _1)
	{
		m_rollScrollView = _1;
	}

	public override void OnBeginDrag(PointerEventData _1)
	{
		base.OnBeginDrag(_1);
		m_rollScrollView?.OnDragScrollViewBegin();
	}

	public override void OnDrag(PointerEventData _1)
	{
		base.OnDrag(_1);
		m_rollScrollView?.OnDragScrollViewMove(_1.delta);
		if (Mathf.Abs(_1.delta.y) > 0.5f)
		{
			m_isIndrag = true;
		}
	}

	public override void OnEndDrag(PointerEventData _1)
	{
		base.OnEndDrag(_1);
		m_rollScrollView?.OnDragScrollViewEnd();
		m_isIndrag = false;
	}
}
