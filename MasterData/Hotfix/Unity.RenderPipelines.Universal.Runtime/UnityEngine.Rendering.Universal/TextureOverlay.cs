using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Texture Overlay")]
public sealed class TextureOverlay : VolumeComponent, IPostProcessComponent
{
	[Tooltip("overlay the screen")]
	public TextureParameter texture = new TextureParameter(null);

	public bool IsActive()
	{
		if (texture.value != null)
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
