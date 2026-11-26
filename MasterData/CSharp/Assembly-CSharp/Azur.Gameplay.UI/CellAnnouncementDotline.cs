using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellAnnouncementDotline : UIModule
{
	private const string DOT_LINE = "DotLine";

	private RectTransform m_dotLine;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dotLine = bind.GetComponent<RectTransform>("DotLine");
	}

	public override void Created()
	{
	}

	public void Refresh(float _height)
	{
		if (m_dotLine != null)
		{
			m_dotLine.anchoredPosition = new Vector2(0f, _height);
		}
	}
}
