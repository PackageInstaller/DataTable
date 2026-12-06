using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GreyComponent : MonoBehaviour
{
	private Image[] KHNKGDLNGGN;

	private Text[] KIGMLGAKPJP;

	public Color m_Color = Color.black;

	public List<Color> m_oldImageColors;

	public List<Color> m_oldTextColors;

	public bool m_IsGrey;

	private void ACCJPAIOENB()
	{
		KHNKGDLNGGN = gameObject.GetComponentsInChildren<Image>();
		KIGMLGAKPJP = gameObject.GetComponentsInChildren<Text>();
		m_oldImageColors = new List<Color>();
		m_oldTextColors = new List<Color>();
		Image[] kHNKGDLNGGN = KHNKGDLNGGN;
		foreach (Image image in kHNKGDLNGGN)
		{
			m_oldImageColors.Add(image.color);
			image.color = m_Color;
		}
		Text[] kIGMLGAKPJP = KIGMLGAKPJP;
		foreach (Text text in kIGMLGAKPJP)
		{
			m_oldTextColors.Add(text.color);
			text.color = m_Color;
		}
	}

	private void OnValidate()
	{
		if (m_IsGrey)
		{
			ACCJPAIOENB();
		}
		else
		{
			CMHPDPOPLNE();
		}
	}

	private void CMHPDPOPLNE()
	{
		if (m_oldImageColors != null && m_oldTextColors != null)
		{
			int num = 0;
			Image[] kHNKGDLNGGN = KHNKGDLNGGN;
			for (int i = 0; i < kHNKGDLNGGN.Length; i++)
			{
				kHNKGDLNGGN[i].color = m_oldImageColors.get_Item(num);
				num++;
			}
			num = 0;
			Text[] kIGMLGAKPJP = KIGMLGAKPJP;
			for (int i = 0; i < kIGMLGAKPJP.Length; i++)
			{
				kIGMLGAKPJP[i].color = m_oldTextColors.get_Item(num);
				num++;
			}
		}
	}
}
