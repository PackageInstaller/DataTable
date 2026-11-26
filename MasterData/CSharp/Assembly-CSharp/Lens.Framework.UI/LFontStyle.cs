using System;
using TMPro;
using UnityEngine;

namespace Lens.Framework.UI;

[CreateAssetMenu(fileName = "LFontStyle", menuName = "CreateCustomAsset/LFontStyle", order = 1)]
public class LFontStyle
{
	public static Action<string, Action<Font>> localizationProvider;

	public FontStyles fontStyle;

	public float fontSize;

	public TMP_FontAsset font;

	public Material fontSharedMaterial;

	public void Apply(TextMeshProUGUI text)
	{
		if (!(text == null))
		{
			Set(text);
		}
	}

	private void Set(TMP_Text text)
	{
		if (!(text == null))
		{
			text.font = font;
			text.fontSharedMaterial = fontSharedMaterial;
			text.fontStyle = fontStyle;
			text.fontSize = fontSize;
		}
	}

	public void UpdateLocalizationFont()
	{
		_ = localizationProvider;
	}
}
