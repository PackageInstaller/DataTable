using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class HorizontalOrVerticalLayoutGroupData : CaptureData<HorizontalOrVerticalLayoutGroup>, IEquatable<HorizontalOrVerticalLayoutGroupData>
{
	public float spacing;

	public RectOffsetWrap padding;

	public override void Capture(HorizontalOrVerticalLayoutGroup c)
	{
		spacing = c.spacing;
		padding = c.padding;
	}

	public override void ApplyTo(HorizontalOrVerticalLayoutGroup c)
	{
		c.spacing = spacing;
		if (padding.isValid)
		{
			c.padding = padding;
		}
	}

	public bool Equals(HorizontalOrVerticalLayoutGroupData o)
	{
		if (o == null)
		{
			return false;
		}
		if (spacing == o.spacing)
		{
			return padding == o.padding;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as HorizontalOrVerticalLayoutGroupData);
	}
}
