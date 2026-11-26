using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class WindSetting : FunctionSetting
{
	[Tooltip("Sets the texture used for wind gust and motion highlight.")]
	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_Wind_Noise2__y0w0.tga", typeof(Texture2D))]
	public Texture2D noiseTexture;

	public WindZone windZone;

	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_Wind_Flutter__y0w0.tga", typeof(Texture2D))]
	public Texture2D flutterTexture;

	[Range(0f, 2f)]
	public float noiseScaleMul = 1f;

	[Range(0f, 2f)]
	public float noiseSpeedMul = 1f;

	[Range(0f, 2f)]
	public float windStrengthMul = 1f;

	public bool constantWindPower;

	[Range(0f, 1f)]
	public float bendStrength;
}
