using System;
using UnityEngine;

namespace FloatingTextSystem;

[Serializable]
public struct FloatingTextEmitterSample
{
	public Vector2 startOffset;

	public Vector2 initialVelocity;

	public Vector2 acceleration;

	public float lifeTime;

	public float scaleRandom;
}
