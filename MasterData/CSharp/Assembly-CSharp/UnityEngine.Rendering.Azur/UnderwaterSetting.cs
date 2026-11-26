using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class UnderwaterSetting : FunctionSetting
{
	[DefaultReference("Packages/com.unity.render-pipelines.azur/Shaders/Compute/Compute_Underwater.compute", typeof(ComputeShader))]
	public ComputeShader compute;

	[DefaultReference("Packages/com.unity.render-pipelines.azur/Shaders/PostProcessing/Underwater.shader", typeof(Shader))]
	public Shader shader;

	[DefaultReference("Assets\\Arts\\Scene\\Common\\Others\\Weather\\Texture\\tex_underwater_dither__w0s0.png", typeof(Texture))]
	public Texture dither;

	[DefaultReference("Assets\\Arts\\Scene\\Common\\Others\\Weather\\Texture\\tex_underwater_caustics__w0.png", typeof(Texture))]
	public Texture caustics;

	[DefaultReference("Assets\\Arts\\Scene\\Common\\Others\\Weather\\Texture\\tex_underwater_noise__w0.png", typeof(Texture))]
	public Texture noise;

	public bool isEnabled;

	public float causticsStrength = 1f;

	public float causticsScale = 1f;

	public Vector2 causticsSpeed = Vector2.one;

	public float distortStrength = 1f;

	public float distortScale = 1f;

	public Vector2 distortSpeed = Vector2.one;

	public Vector2 distortFadeParam = new Vector2(-20f, 80f);
}
