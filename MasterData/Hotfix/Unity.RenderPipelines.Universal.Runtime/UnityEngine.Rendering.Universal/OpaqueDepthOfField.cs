using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Opaque Depth Of Field")]
public sealed class OpaqueDepthOfField : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Use \"Gaussian\" for a faster but non physical depth of field; \"Bokeh\" for a more realistic but slower depth of field.")]
	public OpaqueDepthOfFieldModeParameter mode = new OpaqueDepthOfFieldModeParameter(OpaqueDepthOfFieldMode.Off);

	[Tooltip("The distance at which the blurring will start.")]
	public MinFloatParameter gaussianStart = new MinFloatParameter(10f, 0f);

	[Tooltip("The distance at which the blurring will reach its maximum radius.")]
	public MinFloatParameter gaussianEnd = new MinFloatParameter(30f, 0f);

	[Tooltip("The maximum radius of the gaussian blur. Values above 1 may show under-sampling artifacts.")]
	public ClampedFloatParameter gaussianMaxRadius = new ClampedFloatParameter(1f, 0.5f, 5f);

	[Tooltip("Use higher quality sampling to reduce flickering and improve the overall blur smoothness.")]
	public BoolParameter highQualitySampling = new BoolParameter(value: false);

	public bool IsActive()
	{
		if (!active)
		{
			return false;
		}
		if (mode.value == OpaqueDepthOfFieldMode.Off || SystemInfo.graphicsShaderLevel < 35)
		{
			return false;
		}
		if (mode.value == OpaqueDepthOfFieldMode.Gaussian)
		{
			return SystemInfo.supportedRenderTargetCount > 1;
		}
		return true;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
