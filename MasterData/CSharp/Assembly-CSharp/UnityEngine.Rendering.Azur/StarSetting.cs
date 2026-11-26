using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class StarSetting : FunctionSetting
{
	[Header("天空球星星")]
	[Tooltip(" 程序化星星缩放")]
	[Range(0f, 1f)]
	public float starSize;

	[Range(0f, 1f)]
	public float starGrayScale;

	[Range(-180f, 180f)]
	public float starRotation;

	[Range(0f, 10f)]
	public float starRandom;

	[Header("天空球第二层星星")]
	[Tooltip("星星贴图")]
	public bool isEnableSecondStar;

	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_star_001__s0w0m0.tga", typeof(Texture))]
	public Texture starMap;

	[Tooltip("密度贴图Layer1")]
	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_star_noise1__w0m0.png", typeof(Texture))]
	public Texture noiseMapLayer1;

	public float noiseIntensityLayer1 = 0.5f;

	[Tooltip("密度贴图Layer2")]
	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_star_noise2__w0m0.png", typeof(Texture))]
	public Texture noiseMapLayer2;

	public float noiseIntensityLayer2 = 0.2f;

	public float starTilling = 0.3f;

	public float starNoiseLayer1 = 20f;

	public float starNoiseLayer2 = 1f;

	[Header("星云星星")]
	public Color galaxyStarColor = Color.white;

	[Range(0f, 1f)]
	public float galaxyStarGrayScale;

	[Range(0f, 1f)]
	public float galaxyStarSize;

	[Range(0f, 15f)]
	public float galaxyStarDensity;

	[Range(0f, 5f)]
	public float galaxyStarBrightness;

	[Range(0f, 1f)]
	public float galaxyStarBlinking;

	[Header("星云")]
	[Tooltip("出现时间")]
	public float showTime = 2000f;

	[Tooltip("出现角度")]
	public Vector3 showRotation = Vector3.zero;

	[Tooltip("消失时间")]
	public float unshowTime = 600f;

	[Tooltip("消失角度")]
	public Vector3 unshowRotation = Vector3.zero;

	public bool useFixRot;

	[Tooltip("高度偏移")]
	public float height;

	[Min(0f)]
	[Tooltip("缩放")]
	public float scale = 1f;

	[SerializeField]
	public GalaxyData galaxyData;

	[Tooltip("旋转随天气变化,固定旋转")]
	public bool useRotation = true;

	private int _StarSize { get; } = Shader.PropertyToID("_StarSize");

	private int _StarRotation { get; } = Shader.PropertyToID("_StarRotation");

	private int _StarRandom { get; } = Shader.PropertyToID("_StarRandom");

	private int _StarGrayScale { get; } = Shader.PropertyToID("_StarGrayScale");

	private int _SecondStarMap { get; } = Shader.PropertyToID("_SecondStarMap");

	private int _SecondStarNoiseMapLayer1 { get; } = Shader.PropertyToID("_SecondStarNoiseMapLayer1");

	private int _NoiseIntensityLayer1 { get; } = Shader.PropertyToID("_NoiseIntensityLayer1");

	private int _SecondStarNoiseMapLayer2 { get; } = Shader.PropertyToID("_SecondStarNoiseMapLayer2");

	private int _NoiseIntensityLayer2 { get; } = Shader.PropertyToID("_NoiseIntensityLayer2");

	private int _StarTilling { get; } = Shader.PropertyToID("_StarTilling");

	private int _StarNoiseLayer1 { get; } = Shader.PropertyToID("_StarNoiseLayer1");

	private int _StarNoiseLayer2 { get; } = Shader.PropertyToID("_StarNoiseLayer2");

	public override void Update(GameObject obj, WeatherTimes weatherTimes)
	{
		Material skybox = RenderSettings.skybox;
		if (!(skybox == null))
		{
			if (isEnableSecondStar)
			{
				skybox.EnableKeyword("_ENABLE_SECONDSTAR");
			}
			else
			{
				skybox.DisableKeyword("_ENABLE_SECONDSTAR");
			}
			skybox.SetFloat(_StarSize, starSize);
			skybox.SetFloat(_StarRotation, starRotation);
			skybox.SetFloat(_StarRandom, starRandom);
			skybox.SetFloat(_StarGrayScale, starGrayScale);
			skybox.SetFloat(_StarSize, starSize);
			skybox.SetTexture(_SecondStarMap, starMap);
			skybox.SetTexture(_SecondStarNoiseMapLayer1, noiseMapLayer1);
			skybox.SetTexture(_SecondStarNoiseMapLayer2, noiseMapLayer2);
			skybox.SetFloat(_StarTilling, starTilling);
			skybox.SetFloat(_StarNoiseLayer1, starNoiseLayer1);
			skybox.SetFloat(_StarNoiseLayer2, starNoiseLayer2);
			skybox.SetFloat(_NoiseIntensityLayer1, noiseIntensityLayer1);
			skybox.SetFloat(_NoiseIntensityLayer2, noiseIntensityLayer2);
		}
	}
}
