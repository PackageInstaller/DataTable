using System;
using Azur.Gameplay.Log;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxSetting : FunctionSetting
{
	public enum SkyboxCloudMode
	{
		None,
		Cloud0,
		Both
	}

	[Tooltip("天空盒Mesh")]
	[DefaultReference("Assets/Arts/Scene/Generic/Skybox/fbx_skybox_01.fbx", typeof(Mesh))]
	public Mesh skyBoxMesh;

	public bool twoColorMode;

	public bool useSkyboxGI = true;

	[Tooltip("是否开启太阳显示")]
	public bool showSunDisk = true;

	[Header("Scattering")]
	[Tooltip("光的波长 (540f, 496f, 437f) ")]
	public Vector3 waveLength = new Vector3(540f, 496f, 437f);

	[Tooltip("瑞利散射 (5.15)")]
	public float rayleigh = 5.15f;

	[Tooltip("大气浑浊度 (1)")]
	[Min(0.1f)]
	public float turbidity = 1f;

	[Tooltip("米氏散射 (8)")]
	[Min(0f)]
	public float mie = 8f;

	[Tooltip("靠近太阳位置的散射 (0.9)")]
	[Range(0f, 1f)]
	public float g = 0.9f;

	[Range(-1f, 1f)]
	public float horizonOffset;

	[Header("轨道电梯")]
	public bool showElevator;

	[SerializeField]
	[Range(0f, 360f)]
	public float m_elevatorAngle;

	[SerializeField]
	[Range(-90f, 90f)]
	[Tooltip("轨道倾斜")]
	public float m_elevatorInclination;

	[SerializeField]
	[Range(0f, 1f)]
	public float m_elevatorWidth = 1f;

	public Color m_elevatorColor = Color.gray;

	[Header("飞行器")]
	public bool showAircraft;

	[Tooltip("速度")]
	public int m_aircraftSpeed = 3;

	[SerializeField]
	[Range(0f, 360f)]
	[Tooltip("水平位置")]
	public float m_aircraftAngle;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("轨道偏移")]
	public float m_aircraftOrbitOffset;

	[SerializeField]
	[Range(-85f, 85f)]
	[Tooltip("轨道倾斜")]
	public float m_aircraftInclination = 35f;

	[Tooltip("旋转")]
	[SerializeField]
	[Range(-180f, 180f)]
	public float m_aircraftRotation;

	[SerializeField]
	[Range(0f, 0.5f)]
	public float m_aircraftSize = 0.1f;

	[Header("Cloud Mode")]
	[Tooltip("控制 Skybox 云层渲染模式：None=不渲染, Cloud1=仅渲染 Layer0, Both=渲染 Layer0+Layer1")]
	public SkyboxCloudMode cloudMode;

	[Header("Custom Layer 0 Cloud — 贴图")]
	[Tooltip("Layer0 主云层贴图")]
	public Texture2D _CloudLayer0_MainTex;

	[Tooltip("Layer0 Curl 扰动贴图")]
	public Texture2D _CloudLayer0_CurlTex;

	[Tooltip("Layer0 Fade 消散噪声贴图")]
	public Texture2D _CloudLayer0_FadeNoiseTex;

	[Header("Layer 0 — Tiling & Offset")]
	[Tooltip("Layer0 主贴图 Tiling(xy) & Offset(zw)")]
	public Vector4 _Cloud0MainTex_ST = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("Layer0 Fade 噪声 Tiling(xy) & Offset(zw)")]
	public Vector4 _Cloud0FadeNoiseTex_ST = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("Layer0 Curl 贴图 Tiling(xy) & Offset(zw)")]
	public Vector4 _Cloud0CurlTex_ST = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("Layer0旋转")]
	public float _Cloud0Rotation;

	public float _Cloud0RotateSpeed;

	[Header("Layer 0 — Curl 扰动")]
	[Tooltip("Curl 扰动强度")]
	public float _Cloud0CurlStrength;

	[Tooltip("Curl X 轴滚动速度")]
	public float _Cloud0CurlSpeedX = -0.08f;

	[Tooltip("Curl Y 轴滚动速度")]
	public float _Cloud0CurlSpeedY = -0.08f;

	[Tooltip("Curl 缩放大小")]
	public float _Cloud0CurlSize = 0.3f;

	[Header("Layer 0 — Fade 消散")]
	[Tooltip("Fade 消散强度")]
	public float _Cloud0FadeStrength;

	[Tooltip("Fade X 轴滚动速度")]
	public float _Cloud0FadeSpeedX = 0.005f;

	[Tooltip("Fade Y 轴滚动速度")]
	public float _Cloud0FadeSpeedY = 0.005f;

	[Tooltip("Fade 缩放大小")]
	public float _Cloud0FadeSize = 3f;

	[Header("Layer 0 — Alpha Remap")]
	[Tooltip("Alpha 重映射下限")]
	[Range(0f, 1f)]
	public float _Cloud0AlphaRemapLow;

	[Tooltip("Alpha 重映射上限")]
	[Range(0f, 1f)]
	public float _Cloud0AlphaRemapHigh = 1f;

	[Header("Layer 0 — 选项")]
	[Tooltip("是否启用局部太阳遮挡")]
	public bool _Cloud0LocalSunCover = true;

	[Tooltip("是否作为雾层参与计算")]
	public bool _Cloud0IsFog = true;

	[Tooltip("是否翻转UVX")]
	public bool _Cloud0IsFlipUVX;

	[Space(16f)]
	[Header("Custom Layer 1 Cloud — 贴图")]
	[Tooltip("Layer1 主云层贴图")]
	public Texture2D _CloudLayer1_MainTex;

	[Tooltip("Layer1 Curl 扰动贴图")]
	public Texture2D _CloudLayer1_CurlTex;

	[Tooltip("Layer1 Fade 消散噪声贴图")]
	public Texture2D _CloudLayer1_FadeNoiseTex;

	[Header("Layer 1 — Tiling & Offset")]
	[Tooltip("Layer1 主贴图 Tiling(xy) & Offset(zw)")]
	public Vector4 _Cloud1MainTex_ST = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("Layer1 Fade 噪声 Tiling(xy) & Offset(zw)")]
	public Vector4 _Cloud1FadeNoiseTex_ST = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("Layer1 Curl 贴图 Tiling(xy) & Offset(zw)")]
	public Vector4 _Cloud1CurlTex_ST = new Vector4(1f, 1f, 0f, 0f);

	[Tooltip("Layer1旋转")]
	public float _Cloud1Rotation;

	public float _Cloud1RotateSpeed;

	[Header("Layer 1 — Curl 扰动")]
	[Tooltip("Curl 扰动强度")]
	public float _Cloud1CurlStrength;

	[Tooltip("Curl X 轴滚动速度")]
	public float _Cloud1CurlSpeedX = -0.08f;

	[Tooltip("Curl Y 轴滚动速度")]
	public float _Cloud1CurlSpeedY = -0.08f;

	[Tooltip("Curl 缩放大小")]
	public float _Cloud1CurlSize;

	[Header("Layer 1 — Fade 消散")]
	[Tooltip("Fade 消散强度")]
	public float _Cloud1FadeStrength;

	[Tooltip("Fade X 轴滚动速度")]
	public float _Cloud1FadeSpeedX = -0.02f;

	[Tooltip("Fade Y 轴滚动速度")]
	public float _Cloud1FadeSpeedY = -0.02f;

	[Tooltip("Fade 缩放大小")]
	public float _Cloud1FadeSize;

	[Header("Layer 1 — Alpha Remap")]
	[Tooltip("Alpha 重映射下限")]
	[Range(0f, 1f)]
	public float _Cloud1AlphaRemapLow;

	[Tooltip("Alpha 重映射上限")]
	[Range(0f, 1f)]
	public float _Cloud1AlphaRemapHigh = 1f;

	[Header("Layer 1 — 选项")]
	[Tooltip("是否启用局部太阳遮挡")]
	public bool _Cloud1LocalSunCover = true;

	[Tooltip("是否作为雾层参与计算")]
	public bool _Cloud1IsFog = true;

	[Tooltip("是否翻转UVX")]
	public bool _Cloud1IsFlipUVX;

	[Header("Debug")]
	[Tooltip("SkyColor")]
	[Disable]
	public Color skyBaseColor;

	[Tooltip("SunFlare Color")]
	[Disable]
	public Color sunFlareColor;

	[Tooltip("Sun Scatter Color")]
	[Disable]
	public Color sunScatterColor;

	[Tooltip("Skybox Res Data")]
	[DefaultReference("Assets/Arts/Scene/Common/PWeather/Skybox/mat_skybox.mat", typeof(Material))]
	public Material skyboxMaterial;

	private readonly int _ShowAircraft = Shader.PropertyToID("_ShowAircraft");

	private readonly int _AircraftParam = Shader.PropertyToID("_AircraftParam");

	private readonly int _AircraftAngle = Shader.PropertyToID("_AircraftAngle");

	private readonly int _ElevatorParam = Shader.PropertyToID("_ElevatorParam");

	private readonly int _ElevatorColor = Shader.PropertyToID("_ElevatorColor");

	private static readonly string KW_ENABLE_CLOUD0 = "_ENABLE_CLOUD0";

	private static readonly string KW_BOTH_CLOUD = "_ENABLE_BOTH_CLOUD";

	private bool _dirty = true;

	private int cloudLayer0_MainTex { get; } = Shader.PropertyToID("_CloudLayer0_MainTex");

	private int cloudLayer0_CurlTex { get; } = Shader.PropertyToID("_CloudLayer0_CurlTex");

	private int cloudLayer0_FadeNoiseTex { get; } = Shader.PropertyToID("_CloudLayer0_FadeNoiseTex");

	private int cloudLayer0_Rotation { get; } = Shader.PropertyToID("_Cloud0Rotation");

	private int cloudLayer0_MainTex_ST { get; } = Shader.PropertyToID("_Cloud0MainTex_ST");

	private int cloudLayer0_CurlTex_ST { get; } = Shader.PropertyToID("_Cloud0CurlTex_ST");

	private int cloudLayer0_FadeNoiseTex_ST { get; } = Shader.PropertyToID("_Cloud0FadeNoiseTex_ST");

	private int cloudLayer0_CurlStrength { get; } = Shader.PropertyToID("_Cloud0CurlStrength");

	private int cloudLayer0_CurlSpeedX { get; } = Shader.PropertyToID("_Cloud0CurlSpeedX");

	private int cloudLayer0_CurlSpeedY { get; } = Shader.PropertyToID("_Cloud0CurlSpeedY");

	private int cloudLayer0_CurlSize { get; } = Shader.PropertyToID("_Cloud0CurlSize");

	private int cloudLayer0_FadeStrength { get; } = Shader.PropertyToID("_Cloud0FadeStrength");

	private int cloudLayer0_FadeSpeedX { get; } = Shader.PropertyToID("_Cloud0FadeSpeedX");

	private int cloudLayer0_FadeSpeedY { get; } = Shader.PropertyToID("_Cloud0FadeSpeedY");

	private int cloudLayer0_FadeSize { get; } = Shader.PropertyToID("_Cloud0FadeSize");

	private int cloudLayer0_AlphaRemapLow { get; } = Shader.PropertyToID("_Cloud0AlphaRemapLow");

	private int cloudLayer0_AlphaRemapHigh { get; } = Shader.PropertyToID("_Cloud0AlphaRemapHigh");

	private int cloudLayer0_LocalSunCover { get; } = Shader.PropertyToID("_Cloud0LocalSunCover");

	private int cloudLayer0_IsFog { get; } = Shader.PropertyToID("_Cloud0IsFog");

	private int cloudLayer0_IsFlipUVX { get; } = Shader.PropertyToID("_Cloud0IsFlipX");

	private int cloudLayer1_MainTex { get; } = Shader.PropertyToID("_CloudLayer1_MainTex");

	private int cloudLayer1_CurlTex { get; } = Shader.PropertyToID("_CloudLayer1_CurlTex");

	private int cloudLayer1_FadeNoiseTex { get; } = Shader.PropertyToID("_CloudLayer1_FadeNoiseTex");

	private int cloudLayer1_MainTex_ST { get; } = Shader.PropertyToID("_Cloud1MainTex_ST");

	private int cloudLayer1_CurlTex_ST { get; } = Shader.PropertyToID("_Cloud1CurlTex_ST");

	private int cloudLayer1_FadeNoiseTex_ST { get; } = Shader.PropertyToID("_Cloud1FadeNoiseTex_ST");

	private int cloudLayer1_Rotation { get; } = Shader.PropertyToID("_Cloud1Rotation");

	private int cloudLayer1_CurlStrength { get; } = Shader.PropertyToID("_Cloud1CurlStrength");

	private int cloudLayer1_CurlSpeedX { get; } = Shader.PropertyToID("_Cloud1CurlSpeedX");

	private int cloudLayer1_CurlSpeedY { get; } = Shader.PropertyToID("_Cloud1CurlSpeedY");

	private int cloudLayer1_CurlSize { get; } = Shader.PropertyToID("_Cloud1CurlSize");

	private int cloudLayer1_FadeStrength { get; } = Shader.PropertyToID("_Cloud1FadeStrength");

	private int cloudLayer1_FadeSpeedX { get; } = Shader.PropertyToID("_Cloud1FadeSpeedX");

	private int cloudLayer1_FadeSpeedY { get; } = Shader.PropertyToID("_Cloud1FadeSpeedY");

	private int cloudLayer1_FadeSize { get; } = Shader.PropertyToID("_Cloud1FadeSize");

	private int cloudLayer1_AlphaRemapLow { get; } = Shader.PropertyToID("_Cloud1AlphaRemapLow");

	private int cloudLayer1_AlphaRemapHigh { get; } = Shader.PropertyToID("_Cloud1AlphaRemapHigh");

	private int cloudLayer1_LocalSunCover { get; } = Shader.PropertyToID("_Cloud1LocalSunCover");

	private int cloudLayer1_IsFog { get; } = Shader.PropertyToID("_Cloud1IsFog");

	private int cloudLayer1_IsFlipUVX { get; } = Shader.PropertyToID("_Cloud1IsFlipX");

	public Material skyboxMaterialInstance { get; private set; }

	public override void Update(GameObject obj, WeatherTimes times)
	{
		if (skyBoxMesh != null)
		{
			RenderDataHub.Instance.skyBoxMesh = skyBoxMesh;
		}
		else
		{
			RenderDataHub.Instance.skyBoxMesh = AzurPipelineQualityIDs.CurrentRendererData?.skyboxMesh;
		}
		if (skyboxMaterial == null)
		{
			if (_dirty)
			{
				MJLog.LogError("Skybox Material is null. Please assign a material to the SkyboxSetting. GameObject: {0}", obj.name);
				_dirty = false;
			}
			return;
		}
		if (skyboxMaterialInstance == null)
		{
			skyboxMaterialInstance = new Material(skyboxMaterial);
		}
		switch (cloudMode)
		{
		case SkyboxCloudMode.None:
			skyboxMaterialInstance.DisableKeyword(KW_ENABLE_CLOUD0);
			skyboxMaterialInstance.DisableKeyword(KW_BOTH_CLOUD);
			break;
		case SkyboxCloudMode.Cloud0:
			skyboxMaterialInstance.EnableKeyword(KW_ENABLE_CLOUD0);
			skyboxMaterialInstance.DisableKeyword(KW_BOTH_CLOUD);
			break;
		case SkyboxCloudMode.Both:
			skyboxMaterialInstance.DisableKeyword(KW_ENABLE_CLOUD0);
			skyboxMaterialInstance.EnableKeyword(KW_BOTH_CLOUD);
			break;
		}
		if (!Application.isPlaying)
		{
			UpdateAircraft(times.internalTimeOfDay);
		}
		UpdateCloudRotation(TimeDefine.DeltaTime);
		skyboxMaterialInstance.SetVector(_ElevatorParam, new Vector4(m_elevatorInclination, m_elevatorAngle, m_elevatorWidth, showElevator ? 1 : 0));
		skyboxMaterialInstance.SetColor(_ElevatorColor, m_elevatorColor);
		skyboxMaterialInstance.SetTexture(cloudLayer0_MainTex, _CloudLayer0_MainTex);
		skyboxMaterialInstance.SetTexture(cloudLayer0_CurlTex, _CloudLayer0_CurlTex);
		skyboxMaterialInstance.SetTexture(cloudLayer0_FadeNoiseTex, _CloudLayer0_FadeNoiseTex);
		skyboxMaterialInstance.SetVector(cloudLayer0_MainTex_ST, _Cloud0MainTex_ST);
		skyboxMaterialInstance.SetVector(cloudLayer0_FadeNoiseTex_ST, _Cloud0FadeNoiseTex_ST);
		skyboxMaterialInstance.SetVector(cloudLayer0_CurlTex_ST, _Cloud0CurlTex_ST);
		skyboxMaterialInstance.SetFloat(cloudLayer0_Rotation, _Cloud0Rotation);
		skyboxMaterialInstance.SetFloat(cloudLayer0_CurlStrength, _Cloud0CurlStrength);
		skyboxMaterialInstance.SetFloat(cloudLayer0_CurlSpeedX, _Cloud0CurlSpeedX);
		skyboxMaterialInstance.SetFloat(cloudLayer0_CurlSpeedY, _Cloud0CurlSpeedY);
		skyboxMaterialInstance.SetFloat(cloudLayer0_CurlSize, _Cloud0CurlSize);
		skyboxMaterialInstance.SetFloat(cloudLayer0_FadeStrength, _Cloud0FadeStrength);
		skyboxMaterialInstance.SetFloat(cloudLayer0_FadeSpeedX, _Cloud0FadeSpeedX);
		skyboxMaterialInstance.SetFloat(cloudLayer0_FadeSpeedY, _Cloud0FadeSpeedY);
		skyboxMaterialInstance.SetFloat(cloudLayer0_FadeSize, _Cloud0FadeSize);
		skyboxMaterialInstance.SetFloat(cloudLayer0_AlphaRemapLow, _Cloud0AlphaRemapLow);
		skyboxMaterialInstance.SetFloat(cloudLayer0_AlphaRemapHigh, _Cloud0AlphaRemapHigh);
		skyboxMaterialInstance.SetFloat(cloudLayer0_LocalSunCover, _Cloud0LocalSunCover ? 1 : 0);
		skyboxMaterialInstance.SetFloat(cloudLayer0_IsFog, _Cloud0IsFog ? 1 : 0);
		skyboxMaterialInstance.SetInt(cloudLayer0_IsFlipUVX, _Cloud0IsFlipUVX ? 1 : 0);
		skyboxMaterialInstance.SetTexture(cloudLayer1_MainTex, _CloudLayer1_MainTex);
		skyboxMaterialInstance.SetTexture(cloudLayer1_CurlTex, _CloudLayer1_CurlTex);
		skyboxMaterialInstance.SetTexture(cloudLayer1_FadeNoiseTex, _CloudLayer1_FadeNoiseTex);
		skyboxMaterialInstance.SetVector(cloudLayer1_MainTex_ST, _Cloud1MainTex_ST);
		skyboxMaterialInstance.SetVector(cloudLayer1_FadeNoiseTex_ST, _Cloud1FadeNoiseTex_ST);
		skyboxMaterialInstance.SetVector(cloudLayer1_CurlTex_ST, _Cloud1CurlTex_ST);
		skyboxMaterialInstance.SetFloat(cloudLayer1_Rotation, _Cloud1Rotation);
		skyboxMaterialInstance.SetFloat(cloudLayer1_CurlStrength, _Cloud1CurlStrength);
		skyboxMaterialInstance.SetFloat(cloudLayer1_CurlSpeedX, _Cloud1CurlSpeedX);
		skyboxMaterialInstance.SetFloat(cloudLayer1_CurlSpeedY, _Cloud1CurlSpeedY);
		skyboxMaterialInstance.SetFloat(cloudLayer1_CurlSize, _Cloud1CurlSize);
		skyboxMaterialInstance.SetFloat(cloudLayer1_FadeStrength, _Cloud1FadeStrength);
		skyboxMaterialInstance.SetFloat(cloudLayer1_FadeSpeedX, _Cloud1FadeSpeedX);
		skyboxMaterialInstance.SetFloat(cloudLayer1_FadeSpeedY, _Cloud1FadeSpeedY);
		skyboxMaterialInstance.SetFloat(cloudLayer1_FadeSize, _Cloud1FadeSize);
		skyboxMaterialInstance.SetFloat(cloudLayer1_AlphaRemapLow, _Cloud1AlphaRemapLow);
		skyboxMaterialInstance.SetFloat(cloudLayer1_AlphaRemapHigh, _Cloud1AlphaRemapHigh);
		skyboxMaterialInstance.SetFloat(cloudLayer1_LocalSunCover, _Cloud1LocalSunCover ? 1 : 0);
		skyboxMaterialInstance.SetFloat(cloudLayer1_IsFog, _Cloud1IsFog ? 1 : 0);
		skyboxMaterialInstance.SetInt(cloudLayer1_IsFlipUVX, _Cloud1IsFlipUVX ? 1 : 0);
		if (RenderSettings.skybox != skyboxMaterialInstance)
		{
			RenderSettings.skybox = skyboxMaterialInstance;
		}
	}

	public void UpdateCloudRotation(float deltaTime)
	{
		_Cloud0Rotation += _Cloud0RotateSpeed * deltaTime * 0.1f;
		_Cloud1Rotation += _Cloud1RotateSpeed * deltaTime * 0.1f;
		if (!(skyboxMaterialInstance == null))
		{
			skyboxMaterialInstance.SetFloat(cloudLayer0_Rotation, _Cloud0Rotation);
			skyboxMaterialInstance.SetFloat(cloudLayer1_Rotation, _Cloud1Rotation);
		}
	}

	public void UpdateAircraft(float actualTimeOfDay)
	{
		if (!(skyboxMaterialInstance == null))
		{
			float z = MathUtils.Fraction((actualTimeOfDay * (float)m_aircraftSpeed + m_aircraftOrbitOffset * 2400f) / 2400f) * 360f + 180f;
			skyboxMaterialInstance.SetVector(_AircraftParam, new Vector4(m_aircraftInclination, m_aircraftAngle, z, m_aircraftSize));
			skyboxMaterialInstance.SetFloat(_AircraftAngle, m_aircraftRotation);
			skyboxMaterialInstance.SetFloat(_ShowAircraft, showAircraft ? 1 : 0);
		}
	}
}
