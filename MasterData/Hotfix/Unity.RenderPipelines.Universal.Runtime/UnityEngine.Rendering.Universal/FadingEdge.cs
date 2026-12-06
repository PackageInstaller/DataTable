using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Fading Edge")]
public sealed class FadingEdge : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Fading edge intensity at max.")]
	public ClampedFloatParameter maximumIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("Length of fading edge divided by screen height.")]
	public ClampedFloatParameter length = new ClampedFloatParameter(0.1f, 0f, 1f);

	[Tooltip("Curvation of fading effect. 0 for linear fade.")]
	public ClampedFloatParameter curvation = new ClampedFloatParameter(0f, -1f, 1f);

	[Tooltip("Fading edge color.")]
	public ColorParameter color = new ColorParameter(Color.white, hdr: false, showAlpha: false, showEyeDropper: true);

	public bool IsActive()
	{
		if (active && !Mathf.Approximately(maximumIntensity.value, 0f))
		{
			return length.value > 0f;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
