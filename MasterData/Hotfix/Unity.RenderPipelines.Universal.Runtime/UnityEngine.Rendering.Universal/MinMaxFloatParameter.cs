using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
public sealed class MinMaxFloatParameter : VolumeParameter<Vector2>
{
	public float min;

	public float max;

	public MinMaxFloatParameter(Vector2 value, float min, float max, bool overrideState = false)
		: base(value, overrideState)
	{
		this.min = min;
		this.max = max;
	}
}
