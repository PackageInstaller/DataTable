using System;
using Lens.Framework.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LArcLayoutGroupData : CaptureData<LArcLayoutGroup>, IEquatable<LArcLayoutGroupData>
{
	public float constraintHeight;

	public float constraintWidth;

	public override void Capture(LArcLayoutGroup c)
	{
		constraintHeight = c.constraintHeight;
		constraintWidth = c.constraintWidth;
	}

	public override void ApplyTo(LArcLayoutGroup c)
	{
		c.constraintHeight = constraintHeight;
		c.constraintWidth = constraintWidth;
	}

	public bool Equals(LArcLayoutGroupData o)
	{
		if (o == null)
		{
			return false;
		}
		if (constraintHeight == o.constraintHeight)
		{
			return constraintWidth == o.constraintWidth;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LArcLayoutGroupData);
	}
}
