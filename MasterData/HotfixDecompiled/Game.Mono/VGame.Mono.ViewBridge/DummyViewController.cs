namespace VGame.Mono.ViewBridge
{
	public class DummyViewController : MonoBehaviour, IEnhancedScrollerDelegate
	{
		private ScrollerView _scrollerView;

		public void Start()
		{
			int num = 1;
			EnhancedScroller enhancedScroller = default;
			while (true)
			{
				switch (num)
				{
				default:
					_scrollerView = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<ScrollerView>();
					enhancedScroller = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<EnhancedScroller>();
					if ((UnityEngine.Object)(enhancedScroller) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((EnhancedScroller)(enhancedScroller)).Delegate = (IEnhancedScrollerDelegate)(this);
					((EnhancedScroller)(enhancedScroller)).ReloadData((1913848805));
					return;
				}
				num = 0;
			}
		}

		public int GetNumberOfCells(EnhancedScroller scroller)
		{
			return _scrollerView.cells.Count;
		}

		public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
		{
			int num = 0;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((RectTransform)(rectTransform)).sizeDelta.x;
				case 1:
					return ((RectTransform)(rectTransform)).sizeDelta.y;
				}
				rectTransform = ((UnityEngine.Component)(_scrollerView.cells[dataIndex])).GetComponent<RectTransform>();
				num = ((scroller.scrollDirection == (EnhancedScroller.ScrollDirectionEnum)(1)) ? 2 : 1);
			}
		}

		public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
		{
			return ((EnhancedScroller)(scroller)).GetCellView((EnhancedScrollerCellView)(_scrollerView.cells[dataIndex]));
		}
	}
}
