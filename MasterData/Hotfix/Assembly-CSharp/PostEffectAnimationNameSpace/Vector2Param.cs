using System;
using UnityEngine;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct Vector2Param
{
	public bool isEnabled;

	public float x;

	public float y;

	public Vector2 value => new Vector2(x, y);
}
