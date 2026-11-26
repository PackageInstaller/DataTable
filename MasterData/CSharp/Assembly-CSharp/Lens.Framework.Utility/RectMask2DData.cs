using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class RectMask2DData : CaptureData<RectMask2D>, IEquatable<RectMask2DData>
{
	public Vector4 padding;

	public Vector2Int softness;

	public override void Capture(RectMask2D c)
	{
		padding = c.padding;
		softness = c.softness;
	}

	public override void ApplyTo(RectMask2D c)
	{
		c.padding = padding;
		c.softness = softness;
	}

	public bool Equals(RectMask2DData o)
	{
		if (o == null)
		{
			return false;
		}
		if (padding == o.padding)
		{
			return softness == o.softness;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as RectMask2DData);
	}
}
