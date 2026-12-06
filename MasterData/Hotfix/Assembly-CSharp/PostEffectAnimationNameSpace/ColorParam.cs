using System;
using UnityEngine;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct ColorParam
{
	public bool isEnabled;

	[ColorUsage(false, true)]
	public Color color;

	public Vector4 value => new Vector4(color.r, color.g, color.b, color.a);
}
