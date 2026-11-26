using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceTreeLineStar : UIModule
{
	private const string TRANS = "trans";

	private const string IMAGE = "image";

	private RectTransform m_trans;

	private LImage m_image;

	public override void BindComponent()
	{
		base.BindComponent();
		m_trans = bind.GetComponent<RectTransform>("trans");
		m_image = bind.GetComponent<LImage>("image");
	}

	public override void Created()
	{
	}

	public void SetData(Vector2 anchoredPosition, Color color)
	{
		if (m_trans != null)
		{
			m_trans.anchoredPosition = anchoredPosition;
		}
		if (m_image != null)
		{
			m_image.color = color;
		}
	}

	public void SetColor(Color color)
	{
		if (m_image != null)
		{
			m_image.color = color;
		}
	}
}
