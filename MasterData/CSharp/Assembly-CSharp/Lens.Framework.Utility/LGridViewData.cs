using System;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LGridViewData : CaptureData<LGridView>, IEquatable<LGridViewData>
{
	public int gridContentConstraint;

	public Vector2 gridGridSpacing;

	public RectOffsetWrap Padding;

	public override void Capture(LGridView c)
	{
		gridContentConstraint = c.gridContentConstraint;
		gridGridSpacing = c.gridGridSpacing;
		Padding = c.Padding;
	}

	public override void ApplyTo(LGridView c)
	{
		c.gridContentConstraint = gridContentConstraint;
		c.gridGridSpacing = gridGridSpacing;
		if (Padding.isValid)
		{
			c.Padding = Padding;
		}
	}

	public bool Equals(LGridViewData o)
	{
		if (o == null)
		{
			return false;
		}
		if (gridContentConstraint == o.gridContentConstraint && gridGridSpacing == o.gridGridSpacing)
		{
			return Padding == o.Padding;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LGridViewData);
	}
}
