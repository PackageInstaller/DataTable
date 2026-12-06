using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/GF Motion Blur")]
public sealed class GFMotionBlur : VolumeComponent, IPostProcessComponent
{
	[Tooltip("The motion blur technique to use. If you don't need object motion blur, CameraOnly will result in better performance.")]
	public MotionBlurModeParameter mode = new MotionBlurModeParameter(MotionBlurMode.CameraOnly);

	[Tooltip("The quality of the effect. Lower presets will result in better performance at the expense of visual quality.")]
	public MotionBlurQualityParameter quality = new MotionBlurQualityParameter(MotionBlurQuality.Low);

	[Tooltip("The strength of the motion blur filter. Acts as a multiplier for velocities.")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("Sets the maximum length, as a fraction of the screen's full resolution, that the velocity resulting from Camera rotation can have. Lower values will improve performance.")]
	public ClampedFloatParameter clamp = new ClampedFloatParameter(0.05f, 0f, 0.2f);

	public TransformParameter focusTarget = new TransformParameter(null);

	public FloatParameter focusRadius = new FloatParameter(1f);

	public bool IsActive()
	{
		if (active && intensity.value > 0f && mode == MotionBlurMode.CameraOnly)
		{
			return focusTarget.value != null;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
