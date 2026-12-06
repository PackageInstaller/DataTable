using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Screen Space Ambient Occlusion")]
public sealed class ScreenSpaceAmbientOcclusion : VolumeComponent, IPostProcessComponent
{
	[Tooltip("The degree of darkness that Ambient Occlusion adds.")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 10f);

	[Tooltip("The radius around a given point, where Unity calculates and applies the effect.")]
	public ClampedFloatParameter radius = new ClampedFloatParameter(0.035f, 0f, 3f);

	[Tooltip("The number of samples that Unity takes when calculating the obscurance value. Higher values have high performance impact.")]
	public ClampedIntParameter sampleCount = new ClampedIntParameter(8, 4, 20);

	public bool IsActive()
	{
		if (active)
		{
			return intensity.value > 0f;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
