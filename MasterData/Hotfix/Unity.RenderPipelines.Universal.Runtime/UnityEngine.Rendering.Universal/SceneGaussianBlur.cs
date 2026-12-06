using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Scene Gaussian Blur")]
public sealed class SceneGaussianBlur : VolumeComponent, IPostProcessComponent
{
	public BoolParameter isEnabled = new BoolParameter(value: false);

	public ClampedFloatParameter maxRadius = new ClampedFloatParameter(62f, 1f, 126f);

	public ClampedFloatParameter strength = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter colorThreshold = new ClampedFloatParameter(2f, 0f, 10f);

	public bool IsActive()
	{
		if (isEnabled.value)
		{
			return strength.value > 0f;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}

	public float GetRadius()
	{
		return maxRadius.value * strength.value;
	}
}
