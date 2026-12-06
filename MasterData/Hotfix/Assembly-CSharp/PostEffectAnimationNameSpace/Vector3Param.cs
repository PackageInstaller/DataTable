using System;
using UnityEngine;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct Vector3Param
{
	public bool isEnabled;

	public float x;

	public float y;

	public float z;

	public Vector3 value => new Vector3(x, y, z);
}
