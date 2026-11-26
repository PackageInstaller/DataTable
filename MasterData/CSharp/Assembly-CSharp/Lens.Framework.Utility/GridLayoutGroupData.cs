using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class GridLayoutGroupData : CaptureData<GridLayoutGroup>, IEquatable<GridLayoutGroupData>
{
	public Vector2 spacing;

	public RectOffsetWrap padding;

	public bool paddingIsValid;

	public int constraintCount;

	public bool constraintCountIsValid;

	public override void Capture(GridLayoutGroup c)
	{
		spacing = c.spacing;
		padding = c.padding;
		paddingIsValid = true;
		constraintCount = c.constraintCount;
		constraintCountIsValid = true;
	}

	public override void ApplyTo(GridLayoutGroup c)
	{
		c.spacing = spacing;
		if (paddingIsValid)
		{
			c.padding = padding;
		}
		if (constraintCountIsValid)
		{
			c.constraintCount = constraintCount;
		}
	}

	public bool Equals(GridLayoutGroupData o)
	{
		if (o == null)
		{
			return false;
		}
		if (spacing == o.spacing && padding == o.padding)
		{
			return constraintCount == o.constraintCount;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as GridLayoutGroupData);
	}
}
