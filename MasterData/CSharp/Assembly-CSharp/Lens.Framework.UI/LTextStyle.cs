using UnityEngine;

namespace Lens.Framework.UI;

[CreateAssetMenu(fileName = "YTextStyle", menuName = "CreateCustomAsset/YTextStyle", order = 1)]
public class LTextStyle : ScriptableObject
{
	[SerializeField]
	private Font m_Font;

	[SerializeField]
	private string m_FontName;

	[SerializeField]
	private FontStyle m_FontStyle;

	[Range(0f, 300f)]
	[SerializeField]
	private int m_FontSize;

	[SerializeField]
	private bool m_FontOutLine;

	[SerializeField]
	private Color m_FontOutLineColor = Color.white;

	[SerializeField]
	private float m_FontOutLineWidth;

	[SerializeField]
	private Material m_FontOutlineMaterial;

	public Font font
	{
		get
		{
			if (m_Font == null)
			{
				m_Font = LTextAssetManager.Instance.GetLTextFont(fontName, null);
			}
			return m_Font;
		}
		set
		{
			m_Font = value;
		}
	}

	public FontStyle fontStyle => m_FontStyle;

	public int fontSize => m_FontSize;

	public bool fontOutLine => m_FontOutLine;

	public Material outlineMaterial => m_FontOutlineMaterial;

	public Color fontOutLineColor => m_FontOutLineColor;

	public float fontOutLineWidth => m_FontOutLineWidth;

	public string fontName
	{
		get
		{
			return m_FontName;
		}
		set
		{
			m_FontName = value;
			m_Font = null;
		}
	}

	public void Apply(LText text)
	{
		if (!(text == null))
		{
			text.fontSize = fontSize;
			text.fontStyle = fontStyle;
			if (m_Font != null)
			{
				text.font = m_Font;
			}
			else
			{
				text.font = LTextAssetManager.Instance.GetLTextFont(fontName, text);
			}
			if (text.font == null)
			{
				text.font = LTextAssetManager.Instance.GetLTextFont("a00.otf", text);
			}
			text.fontOutline = fontOutLine;
			text.fontOutlineColor = fontOutLineColor;
			text.fontOutlineWidth = fontOutLineWidth;
		}
	}
}
