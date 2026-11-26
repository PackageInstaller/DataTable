using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class CanvasScalerData : CaptureData<CanvasScaler>, IEquatable<CanvasScalerData>
{
	public Vector2 referenceResolution;

	public override void Capture(CanvasScaler c)
	{
		referenceResolution = c.referenceResolution;
	}

	public override void ApplyTo(CanvasScaler c)
	{
		c.referenceResolution = referenceResolution;
	}

	public bool Equals(CanvasScalerData o)
	{
		if (o == null)
		{
			return false;
		}
		return referenceResolution == o.referenceResolution;
	}

	public override bool Equals(object o)
	{
		return Equals(o as CanvasScalerData);
	}
}
