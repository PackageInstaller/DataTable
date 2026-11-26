using System;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class MaskData : CaptureData<Mask>, IEquatable<MaskData>
{
	public bool showMaskGraphic;

	public override void Capture(Mask c)
	{
		showMaskGraphic = c.showMaskGraphic;
	}

	public override void ApplyTo(Mask c)
	{
		c.showMaskGraphic = showMaskGraphic;
	}

	public bool Equals(MaskData o)
	{
		if (o == null)
		{
			return false;
		}
		return showMaskGraphic == o.showMaskGraphic;
	}

	public override bool Equals(object o)
	{
		return Equals(o as MaskData);
	}
}
