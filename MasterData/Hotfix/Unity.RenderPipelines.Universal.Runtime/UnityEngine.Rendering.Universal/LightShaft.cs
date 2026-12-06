using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/LightShaft")]
public sealed class LightShaft : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Down sample scale for sub RenderTexure,low value gets better visual quality but high banderwith and vice visa.")]
	public ClampedIntParameter downscale = new ClampedIntParameter(2, 1, 3);

	[Tooltip("The intensity level of brightness. Value is in gamma-space.")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 6f);

	[Tooltip("The strength of the luminance filter.")]
	public ClampedFloatParameter threshold = new ClampedFloatParameter(0.6f, 0f, 10f);

	[Tooltip("The range of the maxbrightness.")]
	public ClampedFloatParameter maxbrightness = new ClampedFloatParameter(1f, 0f, 1f);

	[Tooltip("The filter of the depth of pixel in range.")]
	public ClampedFloatParameter depthrange = new ClampedFloatParameter(0.998f, 0.9f, 1f);

	[Tooltip("The sample count of the pixel shader execution,high value gets better visual quality and vice visa.")]
	public ClampedIntParameter sampleCount = new ClampedIntParameter(12, 8, 16);

	[Tooltip("The tint of the light shaft filter.")]
	public ColorParameter tint = new ColorParameter(new Color(1f, 1f, 1f, 1f), hdr: false, showAlpha: false, showEyeDropper: true);

	[Tooltip("The blur pass distance")]
	public ClampedFloatParameter PassDistance = new ClampedFloatParameter(1.2f, 1f, 3f);

	[Tooltip("The blur base coefficient.")]
	public ClampedFloatParameter PassBase = new ClampedFloatParameter(0.6f, 0.1f, 1f);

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
