using System;
using Lens.Framework.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LButtonData : CaptureData<LButton>, IEquatable<LButtonData>
{
	public bool interactable;

	public override void Capture(LButton c)
	{
		interactable = c.interactable;
	}

	public override void ApplyTo(LButton c)
	{
		c.interactable = interactable;
	}

	public bool Equals(LButtonData o)
	{
		if (o == null)
		{
			return false;
		}
		return interactable == o.interactable;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LButtonData);
	}
}
