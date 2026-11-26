using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class ScrollRectData : CaptureData<ScrollRect>, IEquatable<ScrollRectData>
{
	public bool horizontal;

	public bool vertical;

	public ScrollRect.MovementType movementType;

	public float elasticity;

	public bool inertia;

	public float decelerationRate;

	public float scrollSensitivity;

	public override void Capture(ScrollRect c)
	{
		horizontal = c.horizontal;
		vertical = c.vertical;
		movementType = c.movementType;
		elasticity = c.elasticity;
		inertia = c.inertia;
		decelerationRate = c.decelerationRate;
		scrollSensitivity = c.scrollSensitivity;
	}

	public override void ApplyTo(ScrollRect c)
	{
		c.horizontal = horizontal;
		c.vertical = vertical;
		c.movementType = movementType;
		c.elasticity = elasticity;
		c.inertia = inertia;
		c.decelerationRate = decelerationRate;
		c.scrollSensitivity = scrollSensitivity;
	}

	public bool Equals(ScrollRectData o)
	{
		if (o == null)
		{
			return false;
		}
		if (horizontal == o.horizontal && vertical == o.vertical && movementType == o.movementType && elasticity == o.elasticity && inertia == o.inertia && decelerationRate == o.decelerationRate)
		{
			return scrollSensitivity == o.scrollSensitivity;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as ScrollRectData);
	}
}
