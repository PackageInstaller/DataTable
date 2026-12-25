namespace BlackJack.ProjectU.UI;

public class HorizontalScrollRectPage : ScrollRectPageBase
{
	protected override float NormalizedPosition
	{
		get
		{
			return m_scrollRect.horizontalNormalizedPosition;
		}
		set
		{
			m_scrollRect.horizontalNormalizedPosition = value;
		}
	}
}
