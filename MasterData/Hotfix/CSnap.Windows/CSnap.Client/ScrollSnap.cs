namespace CSnap.Client;

public class ScrollSnap : UIComponentBase
{
	public ScrollView _scroll;

	public UIScrollView _uiScroll;

	private bool isDragging;

	public override void OnOpen()
	{
		base.OnOpen();
		if (_scroll == null)
		{
			_scroll = GetComponent<ScrollView>();
		}
		if (_uiScroll == null)
		{
			_uiScroll = GetComponent<UIScrollView>();
		}
		_uiScroll.SetDragCallback(OnBeginDrag, OnEndDrag);
	}

	private void OnBeginDrag()
	{
		isDragging = true;
	}

	private void OnEndDrag()
	{
		isDragging = false;
		SnapToNearestCell();
	}

	private void SnapToNearestCell()
	{
		if (!isDragging)
		{
			int centerIndex = _uiScroll.GetCenterIndex();
			_uiScroll.ScrollToCenter(centerIndex, playAni: true);
		}
	}
}
