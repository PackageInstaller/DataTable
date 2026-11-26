using System;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LUIGradientData : CaptureData<LUIGradient>, IEquatable<LUIGradientData>
{
	public Color CornerColorUpperLeft;

	public Color CornerColorUpperRight;

	public Color CornerColorLowerRight;

	public Color CornerColorLowerLeft;

	public override void Capture(LUIGradient c)
	{
		CornerColorUpperLeft = c.CornerColorUpperLeft;
		CornerColorUpperRight = c.CornerColorUpperRight;
		CornerColorLowerRight = c.CornerColorLowerRight;
		CornerColorLowerLeft = c.CornerColorLowerLeft;
	}

	public override void ApplyTo(LUIGradient c)
	{
		c.CornerColorUpperLeft = CornerColorUpperLeft;
		c.CornerColorUpperRight = CornerColorUpperRight;
		c.CornerColorLowerRight = CornerColorLowerRight;
		c.CornerColorLowerLeft = CornerColorLowerLeft;
	}

	public bool Equals(LUIGradientData o)
	{
		if (o == null)
		{
			return false;
		}
		if (CornerColorUpperLeft == o.CornerColorUpperLeft && CornerColorUpperRight == o.CornerColorUpperRight && CornerColorLowerRight == o.CornerColorLowerRight)
		{
			return CornerColorLowerLeft == o.CornerColorLowerLeft;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LUIGradientData);
	}
}
