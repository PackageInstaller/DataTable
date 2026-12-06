using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Radial Blur")]
public sealed class RadialBlur : VolumeComponent, IPostProcessComponent
{
	[Tooltip("The strength of the motion blur filter. Acts as a multiplier for velocities.")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter blurStep = new ClampedFloatParameter(0.006f, 0f, 0.1f);

	public ClampedIntParameter downScale = new ClampedIntParameter(2, 2, 16);

	public Vector2Parameter center = new Vector2Parameter(new Vector2(0.5f, 0.5f));

	public ClampedFloatParameter centerRadius = new ClampedFloatParameter(0.25f, 0f, 0.5f);

	public ClampedIntParameter gaussianStep = new ClampedIntParameter(1, 0, 10);

	public bool IsActive()
	{
		if (active && intensity.value > 0f)
		{
			return blurStep.value > 0f;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
