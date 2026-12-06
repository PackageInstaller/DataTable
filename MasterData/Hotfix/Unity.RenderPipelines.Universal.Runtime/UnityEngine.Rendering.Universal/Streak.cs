using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Streak")]
public sealed class Streak : VolumeComponent, IPostProcessComponent
{
	public static bool s_GlobalEnable = true;

	public ClampedFloatParameter threshold = new ClampedFloatParameter(1f, 0f, 20f);

	public ClampedFloatParameter stretch = new ClampedFloatParameter(0.75f, 0f, 1f);

	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ColorParameter tint = new ColorParameter(new Color(0.55f, 0.55f, 1f), hdr: false, showAlpha: false, showEyeDropper: true);

	public bool IsActive()
	{
		if (s_GlobalEnable && intensity.value > 0f)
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
