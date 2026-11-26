using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LayoutElementData : CaptureData<LayoutElement>, IEquatable<LayoutElementData>
{
	public bool ignoreLayout;

	public float minWidth;

	public float minHeight;

	public float preferredWidth;

	public float preferredHeight;

	public float flexibleWidth;

	public float flexibleHeight;

	public override void Capture(LayoutElement c)
	{
		ignoreLayout = c.ignoreLayout;
		minWidth = c.minWidth;
		minHeight = c.minHeight;
		preferredWidth = c.preferredWidth;
		preferredHeight = c.preferredHeight;
		flexibleWidth = c.flexibleWidth;
		flexibleHeight = c.flexibleHeight;
	}

	public override void ApplyTo(LayoutElement c)
	{
		c.ignoreLayout = ignoreLayout;
		c.minWidth = minWidth;
		c.minHeight = minHeight;
		c.preferredWidth = preferredWidth;
		c.preferredHeight = preferredHeight;
		c.flexibleWidth = flexibleWidth;
		c.flexibleHeight = flexibleHeight;
	}

	public bool Equals(LayoutElementData o)
	{
		if (o == null)
		{
			return false;
		}
		if (ignoreLayout == o.ignoreLayout && minWidth == o.minWidth && minHeight == o.minHeight && preferredWidth == o.preferredWidth && preferredHeight == o.preferredHeight && flexibleWidth == o.flexibleWidth)
		{
			return flexibleHeight == o.flexibleHeight;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LayoutElementData);
	}
}
