using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Utilities/Planar Reflection")]
public class PlanarReflectionVolume : VolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter blurRadius = new ClampedFloatParameter(1f, 0f, 3f);

	public ColorParameter reflectionColor = new ColorParameter(new Color(1f, 1f, 1f, 0.5f));

	public ClampedFloatParameter nearFarLerp = new ClampedFloatParameter(0f, -100f, 5f);

	public bool IsActive()
	{
		return blurRadius.value > 0f;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
