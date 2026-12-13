using UnityEngine;
using UnityEngine.EventSystems;

public class UDragEnhanceView : EventTrigger
{
	private EnhanceScrollView enhanceScrollView;

	protected bool m_isIndrag;

	public void SetScrollView(EnhanceScrollView _1)
	{
		enhanceScrollView = _1;
	}

	public bool Drag()
	{
		return m_isIndrag;
	}

	public override void OnBeginDrag(PointerEventData _1)
	{
		base.OnBeginDrag(_1);
		if (enhanceScrollView != null)
		{
			enhanceScrollView.OnDragEnhanceViewBegin();
		}
	}

	public override void OnDrag(PointerEventData _1)
	{
		base.OnDrag(_1);
		if (enhanceScrollView != null)
		{
			enhanceScrollView.OnDragEnhanceViewMove(_1.delta);
		}
		if (Mathf.Abs(_1.delta.x) > 0.5f)
		{
			m_isIndrag = true;
		}
	}

	public override void OnEndDrag(PointerEventData _1)
	{
		base.OnEndDrag(_1);
		if (enhanceScrollView != null)
		{
			enhanceScrollView.OnDragEnhanceViewEnd();
		}
		m_isIndrag = false;
	}
}
