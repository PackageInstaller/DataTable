using System;
using UnityEngine;

namespace Lens.Framework.Core;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field)]
public class ColorAttribute : PropertyAttribute
{
	public readonly Color Color;

	public ColorAttribute(float r, float g, float b)
	{
		Color = new Color(r, g, b, 255f) / 255f;
	}
}
