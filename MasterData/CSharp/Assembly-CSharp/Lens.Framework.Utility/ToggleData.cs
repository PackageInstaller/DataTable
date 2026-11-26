using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class ToggleData : CaptureData<Toggle>, IEquatable<ToggleData>
{
	public bool isOn;

	public bool interactable;

	public override void Capture(Toggle c)
	{
		isOn = c.isOn;
		interactable = c.interactable;
	}

	public override void ApplyTo(Toggle c)
	{
		c.isOn = isOn;
		c.interactable = interactable;
	}

	public bool Equals(ToggleData o)
	{
		if (o == null)
		{
			return false;
		}
		if (isOn == o.isOn)
		{
			return interactable == o.interactable;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as ToggleData);
	}
}
