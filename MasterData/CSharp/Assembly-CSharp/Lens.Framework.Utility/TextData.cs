using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class TextData : CaptureData<Text>, IEquatable<TextData>
{
	public string text;

	public Font font;

	public int fontSize;

	public FontStyle fontStyle;

	public float lineSpacing;

	public bool supportRichText;

	public TextAnchor alignment;

	public bool alignByGeometry;

	public HorizontalWrapMode horizontalOverflow;

	public VerticalWrapMode verticalOverflow;

	public Color color;

	public bool raycastTarget;

	public override void Capture(Text c)
	{
		text = c.text;
		font = c.font;
		fontSize = c.fontSize;
		fontStyle = c.fontStyle;
		lineSpacing = c.lineSpacing;
		supportRichText = c.supportRichText;
		alignment = c.alignment;
		alignByGeometry = c.alignByGeometry;
		horizontalOverflow = c.horizontalOverflow;
		verticalOverflow = c.verticalOverflow;
		color = c.color;
		raycastTarget = c.raycastTarget;
	}

	public override void ApplyTo(Text c)
	{
		c.text = text;
		c.font = font;
		c.fontSize = fontSize;
		c.fontStyle = fontStyle;
		c.lineSpacing = lineSpacing;
		c.supportRichText = supportRichText;
		c.alignment = alignment;
		c.alignByGeometry = alignByGeometry;
		c.horizontalOverflow = horizontalOverflow;
		c.verticalOverflow = verticalOverflow;
		c.color = color;
		c.raycastTarget = raycastTarget;
	}

	public bool Equals(TextData o)
	{
		if (o == null)
		{
			return false;
		}
		if (text == o.text && font == o.font && fontSize == o.fontSize && fontStyle == o.fontStyle && lineSpacing == o.lineSpacing && supportRichText == o.supportRichText && alignment == o.alignment && alignByGeometry == o.alignByGeometry && horizontalOverflow == o.horizontalOverflow && verticalOverflow == o.verticalOverflow && color == o.color)
		{
			return raycastTarget == o.raycastTarget;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as TextData);
	}
}
