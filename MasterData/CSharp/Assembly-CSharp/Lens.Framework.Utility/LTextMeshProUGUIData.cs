using System;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LTextMeshProUGUIData : CaptureData<LTextMeshProUGUI>, IEquatable<LTextMeshProUGUIData>
{
	public TMP_FontAsset font;

	public float fontSize;

	public Color color;

	public bool colorIsValid;

	public string wordsKey;

	public bool wordsKeyIsValid;

	public Color outlineColor;

	public bool outlineColorIsValid;

	public ETMPFontType fontType;

	public override void Capture(LTextMeshProUGUI c)
	{
		font = null;
		fontSize = c.fontSize;
		color = c.color;
		colorIsValid = true;
		wordsKey = c.wordsKey;
		wordsKeyIsValid = true;
		outlineColor = ((c.style != null) ? c.style.outlineColor : default(Color));
		outlineColorIsValid = true;
		fontType = LTextAssetManager.GetFontTypeFromAsset(c.font);
	}

	public override void ApplyTo(LTextMeshProUGUI c)
	{
		c.fontSize = fontSize;
		if (colorIsValid)
		{
			c.color = color;
		}
		if (wordsKeyIsValid)
		{
			c.wordsKey = wordsKey;
		}
		if (outlineColorIsValid && c.style != null)
		{
			c.style.outlineColor = outlineColor;
		}
		if (!LTextAssetManager.UseCommonLanguage && fontType != ETMPFontType.Unknown && fontType != ETMPFontType.Default)
		{
			c.SetFontAsset(fontType);
		}
	}

	public bool Equals(LTextMeshProUGUIData o)
	{
		if (o == null)
		{
			return false;
		}
		if (fontSize == o.fontSize && color == o.color && wordsKey == o.wordsKey && outlineColor == o.outlineColor)
		{
			return fontType == o.fontType;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LTextMeshProUGUIData);
	}
}
