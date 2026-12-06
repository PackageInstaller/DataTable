using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/FullScreenBG")]
public sealed class FullScreenBG : VolumeComponent, IPostProcessComponent
{
	[Tooltip("full screen background texture")]
	public TextureParameter maintexture = new TextureParameter(null);

	[Tooltip("background compare depth")]
	public ClampedFloatParameter depth = new ClampedFloatParameter(0f, 0f, 1f);

	public bool IsActive()
	{
		if (maintexture.value != null)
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
