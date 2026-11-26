using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class SliderData : CaptureData<Slider>, IEquatable<SliderData>
{
	public float minValue;

	public float maxValue;

	public float value;

	public bool wholeNumbers;

	public Slider.Direction direction;

	public override void Capture(Slider c)
	{
		minValue = c.minValue;
		maxValue = c.maxValue;
		value = c.value;
		wholeNumbers = c.wholeNumbers;
		direction = c.direction;
	}

	public override void ApplyTo(Slider c)
	{
		c.minValue = minValue;
		c.maxValue = maxValue;
		c.value = value;
		c.wholeNumbers = wholeNumbers;
		c.direction = direction;
	}

	public bool Equals(SliderData o)
	{
		if (o == null)
		{
			return false;
		}
		if (minValue == o.minValue && maxValue == o.maxValue && value == o.value && wholeNumbers == o.wholeNumbers)
		{
			return direction == o.direction;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as SliderData);
	}
}
