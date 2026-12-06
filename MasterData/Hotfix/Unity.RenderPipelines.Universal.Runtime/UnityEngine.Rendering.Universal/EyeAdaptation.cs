using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Eye Adaptation")]
public sealed class EyeAdaptation : VolumeComponent, IPostProcessComponent
{
	[DisplayName("Enable")]
	[DisplayConditionBool("stripBeautifyEyeAdaptation", false)]
	public BoolParameter eyeAdaptation = new BoolParameter(value: false);

	[DisplayName("Min Exposure")]
	public ClampedFloatParameter eyeAdaptationMinExposure = new ClampedFloatParameter(0.2f, 0f, 1f);

	[DisplayName("Max Exposure")]
	public ClampedFloatParameter eyeAdaptationMaxExposure = new ClampedFloatParameter(5f, 1f, 100f);

	[DisplayName("Light Adapt Speed")]
	public ClampedFloatParameter eyeAdaptationSpeedToLight = new ClampedFloatParameter(0.4f, 0f, 1f);

	[DisplayName("Dark Adapt Speed")]
	public ClampedFloatParameter eyeAdaptationSpeedToDark = new ClampedFloatParameter(0.2f, 0f, 1f);

	public bool IsActive()
	{
		if (eyeAdaptation.value)
		{
			return active;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
