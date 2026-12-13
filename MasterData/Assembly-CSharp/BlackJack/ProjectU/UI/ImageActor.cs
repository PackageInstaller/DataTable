using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImageActor : FlatActor
{
	[SerializeField]
	private Image m_image;

	public override void SetColor(Color _1)
	{
		m_image.color = _1;
	}

	public override void SetRes(Object _1)
	{
		m_image.sprite = _1 as Sprite;
	}
}
