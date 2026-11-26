using System;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TextInfo
{
	public bool enable;

	public string text;

	public string staticTextKey;

	public Color color;

	public bool isRich;

	public bool raycast;

	public TextAlignmentOptions alignment;

	public bool maskable;

	public float letterSpacing;

	public bool enableWordWrapping;

	public TextOverflowModes overflowMode;

	public void ReadLText(LText txt)
	{
		enable = txt.enabled;
		text = txt.text;
		staticTextKey = txt.staticTextKey;
		color = txt.color;
		isRich = txt.supportRichText;
		raycast = txt.raycastTarget;
		maskable = txt.maskable;
		letterSpacing = txt.letterSpacing;
		enableWordWrapping = txt.horizontalOverflow == HorizontalWrapMode.Wrap;
		overflowMode = ((txt.verticalOverflow != VerticalWrapMode.Overflow) ? TextOverflowModes.Truncate : TextOverflowModes.Overflow);
		switch (txt.alignment)
		{
		case TextAnchor.UpperLeft:
			alignment = TextAlignmentOptions.TopLeft;
			break;
		case TextAnchor.UpperCenter:
			alignment = TextAlignmentOptions.Top;
			break;
		case TextAnchor.UpperRight:
			alignment = TextAlignmentOptions.TopRight;
			break;
		case TextAnchor.MiddleLeft:
			alignment = TextAlignmentOptions.MidlineLeft;
			break;
		case TextAnchor.MiddleCenter:
			alignment = TextAlignmentOptions.Midline;
			break;
		case TextAnchor.MiddleRight:
			alignment = TextAlignmentOptions.MidlineRight;
			break;
		case TextAnchor.LowerLeft:
			alignment = TextAlignmentOptions.BottomLeft;
			break;
		case TextAnchor.LowerCenter:
			alignment = TextAlignmentOptions.Bottom;
			break;
		case TextAnchor.LowerRight:
			alignment = TextAlignmentOptions.BottomRight;
			break;
		}
	}

	public void ApplyLTextMeshPro(LTextMeshProUGUI tmp)
	{
		tmp.text = text;
		tmp.staticTextKey = staticTextKey;
		tmp.color = color;
		tmp.richText = isRich;
		tmp.maskable = maskable;
		tmp.raycastTarget = raycast;
		tmp.alignment = alignment;
		tmp.characterSpacing = letterSpacing / (tmp.fontSize * 0.01f);
		tmp.enableWordWrapping = enableWordWrapping;
		tmp.overflowMode = overflowMode;
		tmp.enabled = enable;
	}
}
