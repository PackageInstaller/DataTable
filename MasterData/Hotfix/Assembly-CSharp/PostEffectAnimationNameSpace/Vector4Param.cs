using System;
using UnityEngine;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct Vector4Param
{
	public bool isEnabled;

	public float x;

	public float y;

	public float z;

	public float w;

	public Vector4 value => new Vector4(x, y, z, w);
}
