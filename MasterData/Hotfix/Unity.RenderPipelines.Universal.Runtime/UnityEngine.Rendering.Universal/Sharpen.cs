using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Sharpen")]
public sealed class Sharpen : VolumeComponent, IPostProcessComponent
{
	[DisplayName("Intensity")]
	[DisplayConditionBool("stripBeautifySharpen", false)]
	public FloatParameter sharpenIntensity = new ClampedFloatParameter(4f, 0f, 25f);

	[DisplayName("Depth Threshold")]
	[DisplayConditionBool("turboMode", false)]
	[Tooltip("By default, sharpen ignores edges to avoid aliasing. Increase this property to also include edges. Edge detection is based on scene depth.")]
	public FloatParameter sharpenDepthThreshold = new ClampedFloatParameter(0.035f, 0f, 0.05f);

	[DisplayName("Depth Range")]
	[DisplayConditionBool("turboMode", false)]
	[Tooltip("Restricts sharpen to a scene depth range.")]
	public MinMaxFloatParameter sharpenMinMaxDepth = new MinMaxFloatParameter(new Vector2(0f, 0.999f), 0f, 1.1f);

	[DisplayName("Depth Range FallOff")]
	[DisplayConditionBool("turboMode", false)]
	public FloatParameter sharpenMinMaxDepthFallOff = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Relaxation")]
	[Tooltip("Reduces sharpen intensity on bright areas.")]
	public FloatParameter sharpenRelaxation = new ClampedFloatParameter(0.08f, 0f, 0.2f);

	[DisplayName("Clamp")]
	[Tooltip("Reduces final sharpen modifier.")]
	public FloatParameter sharpenClamp = new ClampedFloatParameter(0.45f, 0f, 1f);

	[DisplayName("Motion Sensibility")]
	[Tooltip("Reduces sharpen gracefully when camera moves or rotates. This setting reduces flickering while contributes to a motion blur sense.")]
	public FloatParameter sharpenMotionSensibility = new ClampedFloatParameter(0.5f, 0f, 1f);

	public bool IsActive()
	{
		if (sharpenIntensity.value > 0f)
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
