using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Anamorphic Flares")]
public sealed class AnamorphicFlares : VolumeComponent, IPostProcessComponent
{
	[DisplayName("Intensity")]
	[DisplayConditionBool("stripBeautifyBloom", false)]
	public ClampedFloatParameter anamorphicFlaresIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Threshold")]
	public ClampedFloatParameter anamorphicFlaresThreshold = new ClampedFloatParameter(0.75f, 0f, 5f);

	[DisplayName("Tint Color")]
	[Tooltip("Ignore all Beautify effects. This option overrides any existing profile.")]
	public ColorParameter anamorphicFlaresTint = new ColorParameter(new Color(0.5f, 0.5f, 1f, 0f));

	[DisplayName("Vertical")]
	public BoolParameter anamorphicFlaresVertical = new BoolParameter(value: false);

	[DisplayName("Spread")]
	public ClampedFloatParameter anamorphicFlaresSpread = new ClampedFloatParameter(1f, 0.1f, 2f);

	[DisplayName("Depth Attenuation")]
	public ClampedFloatParameter anamorphicFlaresDepthAtten = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Near Attenuation")]
	[Min(0f)]
	public FloatParameter anamorphicFlaresNearAtten = new FloatParameter(0f);

	[DisplayName("Antiflicker")]
	public BoolParameter anamorphicFlaresAntiflicker = new BoolParameter(value: false);

	[DisplayName("Resolution")]
	public ClampedIntParameter anamorphicFlaresResolution = new ClampedIntParameter(1, 1, 10);

	public bool IsActive()
	{
		if (anamorphicFlaresIntensity.value > 0f)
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
