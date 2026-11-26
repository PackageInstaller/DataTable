using System;
using Lens.Framework.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LTableViewData : CaptureData<LTableView>, IEquatable<LTableViewData>
{
	public float cellSpacing;

	public override void Capture(LTableView c)
	{
		cellSpacing = c.cellSpacing;
	}

	public override void ApplyTo(LTableView c)
	{
		c.cellSpacing = cellSpacing;
	}

	public bool Equals(LTableViewData o)
	{
		if (o == null)
		{
			return false;
		}
		return cellSpacing == o.cellSpacing;
	}

	public override bool Equals(object o)
	{
		return Equals(o as LTableViewData);
	}
}
