using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImageActor : FlatActor
{
	[SerializeField]
	private Image m_image;

	public override void SetColor(Color p1)
	{
		m_image.color = p1;
	}

	public override void SetRes(Object p1)
	{
		m_image.sprite = p1 as Sprite;
	}
}
