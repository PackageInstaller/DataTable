using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Crack")]
public sealed class Crack : VolumeComponent, IPostProcessComponent
{
	[Tooltip("crack's normalmap: (RG)Normal, (B)mask, (A)Dirt image")]
	public TextureParameter normal = new TextureParameter(null);

	[Tooltip("crack's strength")]
	public FloatParameter strength = new FloatParameter(0f);

	[Tooltip("This param is used to compare with the blue channel of normalTex. Pixels whose value are bigger than this param will be renderer. ONE means all pixels will be rendered")]
	public ClampedFloatParameter threshold = new ClampedFloatParameter(1f, 0f, 1f);

	[Tooltip("This param is used to remove some noise of the normal created from the red and green channel. The noise is created because of compression of texture")]
	public ClampedFloatParameter cutoff = new ClampedFloatParameter(0.05f, 0f, 0.1f);

	public bool IsActive()
	{
		if (normal.value != null)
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
