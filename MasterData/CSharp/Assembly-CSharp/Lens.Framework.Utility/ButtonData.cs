using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class ButtonData : CaptureData<Button>, IEquatable<ButtonData>
{
	public bool interactable;

	public override void Capture(Button c)
	{
		interactable = c.interactable;
	}

	public override void ApplyTo(Button c)
	{
		c.interactable = interactable;
	}

	public bool Equals(ButtonData o)
	{
		if (o == null)
		{
			return false;
		}
		return interactable == o.interactable;
	}

	public override bool Equals(object o)
	{
		return Equals(o as ButtonData);
	}
}
