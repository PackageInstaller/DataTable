using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Generate Mask")]
public sealed class GenerateMask : VolumeComponent, IPostProcessComponent
{
	[Tooltip("MaskMode")]
	public MaskModeParameter maskMode = new MaskModeParameter(MaskMode.Off);

	[Tooltip("LayerMask")]
	public LayerMaskParameter layerMask = new LayerMaskParameter(-1);

	[Tooltip("Shader Pass Names")]
	public StringListParameter passNames = new StringListParameter(null);

	public bool IsActive()
	{
		if (maskMode.value > MaskMode.Off)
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
