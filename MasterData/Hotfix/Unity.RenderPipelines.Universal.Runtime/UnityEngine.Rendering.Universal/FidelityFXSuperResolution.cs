using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/AMD FSR")]
public sealed class FidelityFXSuperResolution : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Select a FSR quality mode.")]
	public FSRQualityModeParameter mode = new FSRQualityModeParameter(FSRQualityMode.None);

	public bool IsActive()
	{
		if (active)
		{
			return mode.value != FSRQualityMode.None;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public FidelityFXSuperResolution()
	{
		displayName = "AMD FSR";
	}
}
