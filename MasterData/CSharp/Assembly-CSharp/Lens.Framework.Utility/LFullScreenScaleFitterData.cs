using System;
using Lens.Framework.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LFullScreenScaleFitterData : CaptureData<LFullScreenScaleFitter>, IEquatable<LFullScreenScaleFitterData>
{
	public float hasLimitSize;

	public override void Capture(LFullScreenScaleFitter c)
	{
		hasLimitSize = c.hasLimitSize;
	}

	public override void ApplyTo(LFullScreenScaleFitter c)
	{
		c.hasLimitSize = hasLimitSize;
	}

	public bool Equals(LFullScreenScaleFitterData o)
	{
		if (o == null)
		{
			return false;
		}
		return hasLimitSize == o.hasLimitSize;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LFullScreenScaleFitterData);
	}
}
