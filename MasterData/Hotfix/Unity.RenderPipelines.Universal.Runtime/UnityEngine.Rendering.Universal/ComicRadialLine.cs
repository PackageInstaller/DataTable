using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/ComicRadialLine")]
public class ComicRadialLine : VolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter LineIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter centerU = new ClampedFloatParameter(0.5f, 0f, 1f);

	public ClampedFloatParameter centerV = new ClampedFloatParameter(0.5f, 0f, 1f);

	public ClampedFloatParameter lineTilingU = new ClampedFloatParameter(5f, 0f, 5f);

	public ClampedFloatParameter lineTilingV = new ClampedFloatParameter(20f, 0f, 20f);

	public ClampedFloatParameter lineUVScale = new ClampedFloatParameter(5f, 0f, 10f);

	public ClampedFloatParameter lineColorScale = new ClampedFloatParameter(0f, -4f, 4f);

	public ClampedFloatParameter lineFalloff = new ClampedFloatParameter(0f, 0f, 1f);

	[Space(20f)]
	public ClampedFloatParameter DesaturateIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter DesaturateMin = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter DesaturateMax = new ClampedFloatParameter(1f, 0f, 1f);

	public ColorParameter color1 = new ColorParameter(Color.black);

	public ColorParameter color2 = new ColorParameter(Color.white);

	public bool IsActive()
	{
		if (!(LineIntensity.value > 0f))
		{
			return DesaturateIntensity.value > 0f;
		}
		return true;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
