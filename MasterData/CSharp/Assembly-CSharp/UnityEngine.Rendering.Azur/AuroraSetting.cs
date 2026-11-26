using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AuroraSetting : FunctionSetting
{
	[DefaultReference("Assets\\Arts\\Scene\\Common\\Others\\Weather\\Texture\\tex_aurora__s0.png", typeof(Texture))]
	public Texture aurora;

	[DefaultReference("Assets\\Arts\\Scene\\Common\\Others\\Weather\\Texture\\tex_auroraNoise__s0w0m0y0.exr", typeof(Texture))]
	public Texture noise;

	[DefaultReference("Assets\\Arts\\Scene\\Common\\Others\\Weather\\Texture\\tex_underwater_dither__w0s0.png", typeof(Texture))]
	public Texture dither;

	public bool isEnabled;

	[Range(1f, 2f)]
	public int downsample = 1;

	public int noiseTexResolution = 512;

	public float noiseScale = 8f;

	public Vector2 noiseRange = new Vector2(-0.5f, 2f);

	public Vector4 distortScaleSpeed = new Vector4(2f, 2f, 1f, 1f);

	public float distortStrength = 0.02f;

	public Vector4 auroraScaleOffset = new Vector4(0.2f, 0.2f, -0.5f, -0.5f);

	public Vector2 auroraRange = new Vector2(0f, 0.1f);

	[Range(0f, 1f)]
	public float ditherStrength = 0.01f;

	public float auroraStartHeight = 1.8f;

	[Range(0.002f, 0.015f)]
	public float auroraHeight = 0.005f;

	[ColorUsage(false, true)]
	public Color color = Color.cyan;

	[DefaultReference("Assets\\Scripts\\Render\\Shader\\PostProcess\\Aurora.shader", typeof(Shader))]
	public Shader shader;
}
