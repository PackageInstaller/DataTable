using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/CloudShadow")]
public sealed class CloudShadow : VolumeComponent, IPostProcessComponent
{
	[DisplayName("Cloud Texture")]
	public TextureParameter cloudTexture = new TextureParameter(null);

	[DisplayName("Tint Color")]
	public ColorParameter cloudColor = new ColorParameter(new Color(0f, 0f, 0f, 0.1f));

	[DisplayName("Cloud Speed")]
	public Vector2Parameter cloudSpeed = new Vector2Parameter(new Vector2(1f, 0f));

	[DisplayName("Cloud Tilling")]
	public Vector2Parameter cloudTiling = new Vector2Parameter(new Vector2(0.02f, 0.02f));

	[DisplayName("Cloud Contrast")]
	public FloatParameter cloudContrast = new ClampedFloatParameter(1f, 0f, 2f);

	[DisplayName("Cloud Power")]
	public FloatParameter cloudPower = new ClampedFloatParameter(1f, 0.01f, 6f);

	[DisplayName("UV Effect")]
	public ClampedFloatParameter uvEffect = new ClampedFloatParameter(0.02f, -0.1f, 0.1f);

	[DisplayName("Noise Dis")]
	public ClampedFloatParameter noiseDis = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Noise Scale")]
	public FloatParameter noiseScale = new ClampedFloatParameter(1f, 0.01f, 5f);

	[DisplayName("Enable Cloud Texture Mask")]
	public BoolParameter enableCloudMask = new BoolParameter(value: false);

	[DisplayName("Cloud Mask Texture")]
	public TextureParameter cloudMaskTex = new TextureParameter(null);

	[DisplayName("Cloud Mask Tilling")]
	public Vector2Parameter cloudMaskTiling = new Vector2Parameter(new Vector2(0.02f, 0.02f));

	[DisplayName("Cloud Mask Offset")]
	public Vector2Parameter cloudMaskOffset = new Vector2Parameter(Vector2.zero);

	public bool IsActive()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ != checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
