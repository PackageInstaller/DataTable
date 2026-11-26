using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class VolumetricCloudSetting : FunctionSetting
{
	public bool useVolumetricCloud = true;

	[Range(1f, 3f)]
	public int downSampleLevel = 2;

	[Range(1f, 4f)]
	public int reprojectTileSize = 3;

	public Texture3D cloud;

	public Texture3D detail;

	public Texture2D noise;

	public Texture2D weather;

	[Space(4f)]
	[Header("BaseNoise")]
	public Vector4 baseNoiseScale = new Vector4(0.4f, 0.4f, 0.4f, 1f);

	[Range(0f, 3f)]
	public float baseNoiseDensityMultiplier = 1.2f;

	public Vector4 baseNoiseSpeed = new Vector4(5f, 2f, 0f, 0f);

	[Space(4f)]
	[Header("DetailNoise")]
	public Vector4 detailNoiseScale = new Vector4(0.2f, 0.2f, 0.2f, 1f);

	[Range(0f, 0.3f)]
	public float detailNoiseDensityMultiplier = 0.3f;

	public Vector4 detailNoiseSpeed = new Vector4(2f, 5f, 0f, 0f);

	[Space(4f)]
	[Header("Weather")]
	public Vector4 weatherScale = new Vector4(1f, 1f, 0f, 0f);

	public Vector4 weatherOffset = new Vector4(2f, 0f, 0f, 0f);

	[Header("Marching")]
	[Range(4f, 20f)]
	public float stepSize = 20f;

	[Range(0f, 40f)]
	public float rayRandomOffsetStrength = 40f;

	[Header("Light")]
	[Range(0.001f, 1f)]
	public float absorptionViewDir = 0.3f;

	[Range(0.0011f, 1f)]
	public float absorptionSunDir = 0.2f;

	[Range(0.1f, 2f)]
	public float absorptionPowder = 2f;

	[Range(-1f, 1f)]
	public float phaseAnisotropyFactor1 = 0.4f;

	[Range(-1f, 1f)]
	public float phaseAnisotropyFactor2 = 0.3f;

	[Range(1000f, 6000f)]
	public float fogDistance = 6000f;

	[Header("Size")]
	public float cloudLength = 30000f;

	public float cloudWidth = 30000f;

	public float topFadeStart;

	public float topFadeEnd;

	[Tooltip("Volumetric Mat")]
	[DefaultReference("Packages/com.unity.render-pipelines.lens/Shaders/PostProcess/Cloud.shader", typeof(Shader))]
	public Shader cloudRenderShader;

	[DefaultReference("Packages/com.unity.render-pipelines.lens/Shaders/PostProcess/CloudBlending.shader", typeof(Shader))]
	public Shader cloudBlendingShader;

	[DefaultReference("Packages/com.unity.render-pipelines.lens/Shaders/PostProcess/CloudCombination.shader", typeof(Shader))]
	public Shader cloudCombinationShader;

	public override void Update(GameObject obj, WeatherTimes times)
	{
	}
}
