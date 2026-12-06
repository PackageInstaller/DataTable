using System;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

[Serializable]
public class AVG3DMainLightBehaviour : PlayableBehaviour
{
	public Vector3 Position;

	public Vector3 Rotation;

	public Vector3 Scale = Vector3.one;

	public Color Color = Color.white;

	public float Intensity;

	public float IndirectMultiplier = 1f;
}
