using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class DropdownData : CaptureData<Dropdown>, IEquatable<DropdownData>
{
	public int value;

	public override void Capture(Dropdown c)
	{
		value = c.value;
	}

	public override void ApplyTo(Dropdown c)
	{
		c.value = value;
	}

	public bool Equals(DropdownData o)
	{
		if (o == null)
		{
			return false;
		}
		return value == o.value;
	}

	public override bool Equals(object o)
	{
		return Equals(o as DropdownData);
	}
}
