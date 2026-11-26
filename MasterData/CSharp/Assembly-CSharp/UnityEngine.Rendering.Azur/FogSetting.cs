using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FogSetting : FunctionSetting
{
	public bool useFog = true;

	[Tooltip("是否在天空球的绘制Pass内绘制雾效")]
	public bool drawInSkyboxPass;

	public bool multiScattering;

	[Tooltip("在后处理雾效中使用单独的Skybox部分的参数设置")]
	public bool useSkyboxSetting;

	public bool separateSunCover;

	[Space(4f)]
	public float fogStrength = 1f;

	public float anisoForward = 0.77f;

	public float anisoBackward = 0.64f;

	public float forwardIntensity = 0.97f;

	public float backwardIntensity = 0.51f;

	public float aniso2 = 0.5f;

	public float intensity2;

	[Space(8f)]
	public bool useSimpleFog;

	public float simpleFogThreshold = 0.8f;

	public float simpleFogWidth = 0.2f;

	public float simpleFogIntensity = 1f;

	[Space(4f)]
	public Vector2 colorBlendParams = new Vector2(0f, 1f);

	public bool enableHeightColorBlend;

	public bool useDistance2;

	public float fogDensityBlendDistance = 10f;

	[Space(4f)]
	public bool useDither = true;

	public float blurSigma1 = 1f;

	public float blurSigma2 = 1f;

	[Space(4f)]
	public bool useNoiseTex;

	public float noiseScale = 0.001f;

	public Vector2 noiseVelocity = Vector2.zero;

	[DefaultReference("Assets/Arts/Scene/Common/PWeather/Fog/tex_noise_010.png", typeof(Texture2D))]
	public Texture2D texNoise;

	[DefaultReference("Assets/Arts/Scene/Common/PWeather/Fog/ast_blueNoiseArray.asset", typeof(Texture2DArray))]
	public Texture2DArray texDither;
}
