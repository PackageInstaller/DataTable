using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextImgColorList : MonoBehaviour
{
	[SerializeField]
	[Header("[字体颜色列表]")]
	public List<Color> TextColor = new List<Color>();

	[Header("[图片颜色列表]")]
	[SerializeField]
	public List<Color> ImageColor = new List<Color>();

	private Graphic AILDENKILCE;

	public void PNEEPLALPDA(int JFDBEBMJNEE)
	{
		if (AILDENKILCE == null)
		{
			AILDENKILCE = GetComponent<Graphic>();
			if (AILDENKILCE == null)
			{
				return;
			}
		}
		if (JFDBEBMJNEE < TextColor.Count)
		{
			Color color = TextColor.get_Item(JFDBEBMJNEE);
			AILDENKILCE.color = new Color(color.r, color.g, color.b, AILDENKILCE.color.a);
		}
	}

	public void JPMGGLICMPB(int JFDBEBMJNEE)
	{
		if (AILDENKILCE == null)
		{
			AILDENKILCE = GetComponent<Graphic>();
			if (AILDENKILCE == null)
			{
				return;
			}
		}
		if (JFDBEBMJNEE < ImageColor.Count)
		{
			Color color = ImageColor.get_Item(JFDBEBMJNEE);
			AILDENKILCE.color = new Color(color.r, color.g, color.b, AILDENKILCE.color.a);
		}
	}
}
