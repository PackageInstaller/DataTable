using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class ScrollbarData : CaptureData<Scrollbar>, IEquatable<ScrollbarData>
{
	public float size;

	public float value;

	public int numberOfSteps;

	public Scrollbar.Direction direction;

	public override void Capture(Scrollbar c)
	{
		size = c.size;
		value = c.value;
		numberOfSteps = c.numberOfSteps;
		direction = c.direction;
	}

	public override void ApplyTo(Scrollbar c)
	{
		c.size = size;
		c.value = value;
		c.numberOfSteps = numberOfSteps;
		c.direction = direction;
	}

	public bool Equals(ScrollbarData o)
	{
		if (o == null)
		{
			return false;
		}
		if (size == o.size && value == o.value && numberOfSteps == o.numberOfSteps)
		{
			return direction == o.direction;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as ScrollbarData);
	}
}
