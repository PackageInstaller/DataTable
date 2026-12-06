using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("SSAO/GTAO")]
public class GroundTruthAmbientOcclusion : VolumeComponent, IPostProcessComponent
{
	public static int k_DownsamplingFactor = 2;

	public static bool s_GlobalEnable = true;

	public ClampedIntParameter downSamplingFactor = new ClampedIntParameter(2, 1, 4);

	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter radius = new ClampedFloatParameter(1f, 0.01f, 5f);

	public ClampedFloatParameter distributionPower = new ClampedFloatParameter(2f, 1f, 5f);

	public ClampedFloatParameter falloffRange = new ClampedFloatParameter(0.1f, 0.01f, 1f);

	public Vector2Parameter hightFogFalloff = new Vector2Parameter(new Vector2(30f, 60f));

	public ClampedIntParameter debug = new ClampedIntParameter(0, -10, 10);

	public bool IsActive()
	{
		if (active && intensity.value > 0f)
		{
			return s_GlobalEnable;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
