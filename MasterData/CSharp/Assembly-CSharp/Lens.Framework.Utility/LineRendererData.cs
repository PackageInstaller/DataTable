using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class LineRendererData : CaptureData<LineRenderer>, IEquatable<LineRendererData>
{
	public Material[] materials;

	public bool materialsIsValid;

	public override void Capture(LineRenderer c)
	{
		materials = c.sharedMaterials;
		materialsIsValid = true;
	}

	public override void ApplyTo(LineRenderer c)
	{
		if (materialsIsValid)
		{
			c.sharedMaterials = materials;
		}
	}

	public bool Equals(LineRendererData o)
	{
		if (o == null)
		{
			return false;
		}
		return CaptureDataArrayEquals.EqualsArrays(materials, o.materials);
	}

	public override bool Equals(object o)
	{
		return Equals(o as LineRendererData);
	}
}
