using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Barrel Distortion")]
public class BarrelDistortion : VolumeComponent, IPostProcessComponent
{
	public BoolParameter enabled = new BoolParameter(value: false);

	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter keepWidth = new ClampedFloatParameter(1f, 0f, 2f);

	public ClampedFloatParameter k1 = new ClampedFloatParameter(0.1f, -1f, 1f);

	public ClampedFloatParameter k2 = new ClampedFloatParameter(0.2f, -1f, 1f);

	public ClampedFloatParameter k3 = new ClampedFloatParameter(0.3f, -1f, 1f);

	public bool IsActive()
	{
		if (enabled.value)
		{
			return intensity.value > 0f;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}

	public Vector2 Distort(Vector2 uv)
	{
		Vector2 vector = uv - new Vector2(0.5f, 0.5f);
		float magnitude = vector.magnitude;
		float num = 0.5f;
		float num2 = k1.value * 0.1f;
		float num3 = k2.value * 0.1f;
		float num4 = k3.value * 0.1f;
		float num5 = Mathf.Pow(1f + num2 * magnitude + num3 * magnitude * magnitude + num4 * magnitude * magnitude * magnitude, intensity.value * 10f);
		float num6 = Mathf.Lerp(1f, Mathf.Pow(1f + num2 * num + num3 * num * num + num4 * num * num * num, intensity.value * 10f), keepWidth.value);
		return vector * num5 / num6 + new Vector2(0.5f, 0.5f);
	}
}
