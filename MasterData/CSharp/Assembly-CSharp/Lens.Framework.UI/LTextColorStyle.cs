using Lens.Framework.UI.Effects;
using UnityEngine;

namespace Lens.Framework.UI;

[CreateAssetMenu(fileName = "YTextColorStyle", menuName = "CreateCustomAsset/YTextColorStyle")]
public class LTextColorStyle : ScriptableObject
{
	public enum ColorType
	{
		Solid,
		Gradient
	}

	[SerializeField]
	private ColorType m_ColorType;

	[SerializeField]
	private Color m_Color = Color.white;

	[SerializeField]
	private Color[] m_Gradients;

	public Color[] Gradients => m_Gradients;

	public Color Color => m_Color;

	public ColorType Type => m_ColorType;

	public void Apply(LText text)
	{
		if (!(text == null))
		{
			Set(text);
		}
	}

	public void Set(LText text)
	{
		if (!(text == null))
		{
			switch (m_ColorType)
			{
			case ColorType.Solid:
				SetSolidColor(text);
				break;
			case ColorType.Gradient:
				SetGradientColor(text);
				break;
			}
		}
	}

	private void SetSolidColor(LText text)
	{
		text.color = m_Color;
		if (m_Gradients != null && m_Gradients.Length != 0)
		{
			text.color = m_Gradients[0];
		}
		TextGradient component = text.GetComponent<TextGradient>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	private void SetGradientColor(LText text)
	{
		if (m_Gradients == null || m_Gradients.Length < 2)
		{
			SetSolidColor(text);
			return;
		}
		TextGradient textGradient = text.GetComponent<TextGradient>();
		if (textGradient != null)
		{
			textGradient.enabled = true;
		}
		else
		{
			textGradient = text.gameObject.AddComponent<TextGradient>();
		}
		if (m_Gradients != null)
		{
			textGradient.TopColor = m_Gradients[0];
			textGradient.BottomColor = m_Gradients[1];
		}
	}
}
