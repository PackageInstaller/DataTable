using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/CRT Scanline")]
public sealed class CRTScanline : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Amount of scanline effect on screen.")]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("Smoothness of the scanline effect.")]
	public ClampedIntParameter lineWidth = new ClampedIntParameter(3, 1, 16);

	[Tooltip("Smoothness of the scanline effect.")]
	public ClampedIntParameter aberration = new ClampedIntParameter(3, 1, 16);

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
		/*Error: Unknown opcode: 0x24*/;
	}
}
