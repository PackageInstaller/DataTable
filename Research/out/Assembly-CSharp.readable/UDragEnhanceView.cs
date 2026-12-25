using UnityEngine;
using UnityEngine.EventSystems;

public class UDragEnhanceView : EventTrigger
{
	private EnhanceScrollView enhanceScrollView;

	protected bool m_isIndrag;

	public void SetScrollView(EnhanceScrollView p1)
	{
		enhanceScrollView = p1;
	}

	public bool Drag()
	{
		return m_isIndrag;
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		base.OnBeginDrag(p1);
		if (enhanceScrollView != null)
		{
			enhanceScrollView.OnDragEnhanceViewBegin();
		}
	}

	public override void OnDrag(PointerEventData p1)
	{
		base.OnDrag(p1);
		if (enhanceScrollView != null)
		{
			enhanceScrollView.OnDragEnhanceViewMove(p1.delta);
		}
		if (Mathf.Abs(p1.delta.x) > 0.5f)
		{
			m_isIndrag = true;
		}
	}

	public override void OnEndDrag(PointerEventData p1)
	{
		base.OnEndDrag(p1);
		if (enhanceScrollView != null)
		{
			enhanceScrollView.OnDragEnhanceViewEnd();
		}
		m_isIndrag = false;
	}
}
