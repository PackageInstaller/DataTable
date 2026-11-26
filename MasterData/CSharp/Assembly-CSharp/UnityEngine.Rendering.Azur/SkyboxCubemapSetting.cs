using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxCubemapSetting : FunctionSetting
{
	private const string LegacyMaterialPath = "Assets/Arts/Scene/Common/PWeather/Skybox/mat_skybox_cubemap.mat";

	[Tooltip("天空盒Mesh")]
	[DefaultReference("Assets/Arts/Scene/Generic/Skybox/fbx_skybox_01.fbx", typeof(Mesh))]
	public Mesh skyBoxMesh;

	[Tooltip("是否开启太阳显示")]
	public bool showSunDisk;

	[Tooltip("是否开启天空雾效")]
	public bool enableFog = true;

	[Tooltip("是否计算 LuminanceInverse")]
	public bool enableLuminanceInverse = true;

	[Tooltip("整体颜色调整")]
	public Color tintColor = Color.white;

	[Tooltip("整体曝光度")]
	[Range(0f, 8f)]
	public float exposure = 1f;

	[Tooltip("水平旋转角度")]
	[Range(0f, 360f)]
	public float rotation;

	[Header("环境光参数")]
	[Tooltip("是否启用天空盒环境光")]
	public bool useSkyboxGI = true;

	[Tooltip("环境光模式")]
	public AmbientMode evLightingMode = AmbientMode.Trilight;

	[Tooltip("天空颜色")]
	public Color skyColor = new Color32(54, 58, 66, byte.MaxValue);

	[Tooltip("赤道颜色")]
	public Color equatorColor = new Color32(29, 32, 34, byte.MaxValue);

	[Tooltip("地面颜色")]
	public Color groundColor = new Color32(12, 11, 9, byte.MaxValue);

	[Tooltip("Mobile天空颜色")]
	public Color mobileSkyColor = new Color32(54, 58, 66, byte.MaxValue);

	[Tooltip("Mobile赤道颜色")]
	public Color mobileEquatorColor = new Color32(29, 32, 34, byte.MaxValue);

	[Tooltip("Mobile地面颜色")]
	public Color mobileGroundColor = new Color32(12, 11, 9, byte.MaxValue);

	[Tooltip("环境光强度（Skybox模式下有效）")]
	[Range(0f, 8f)]
	public float evLighting = 1f;

	[Tooltip("Cubemap")]
	public Cubemap texture;

	[Tooltip("开启后使用白天/夜晚双贴图混合。")]
	public bool useDayNightBlend;

	[Tooltip("白天Cubemap")]
	public Cubemap dayTexture;

	[Tooltip("晚上Cubemap")]
	public Cubemap nightTexture;

	[Tooltip("0 = 夜晚, 1 = 白天。")]
	public AnimationCurve dayNightBlend = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 0.5f), new Keyframe(1f, 1f));

	[DefaultReference("Assets/Arts/Scene/Common/PWeather/Skybox/mat_skybox_cubemap.mat", typeof(Material))]
	public Material skyboxMaterial;

	private Material m_materialSource;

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
		Material sourceMaterial = GetSourceMaterial();
		if (!(sourceMaterial == null))
		{
			if (skyboxMaterialInstance == null || m_materialSource != sourceMaterial)
			{
				CreateMaterialInstance(sourceMaterial);
			}
			if (RenderSettings.skybox != skyboxMaterialInstance)
			{
				RenderSettings.skybox = skyboxMaterialInstance;
			}
		}
	}

	public float EvaluateDayNightBlend(WeatherTimes times)
	{
		float num = 0f;
		if (times != null)
		{
			num = 1f - Mathf.Abs(times.internalTimeOfDay - 1200f) / 1200f;
			num = Mathf.Clamp01(num);
		}
		if (dayNightBlend == null)
		{
			return num;
		}
		return Mathf.Clamp01(dayNightBlend.Evaluate(num));
	}

	public void DestroyRuntimeMaterial()
	{
		if (skyboxMaterialInstance != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(skyboxMaterialInstance);
			}
			else
			{
				Object.DestroyImmediate(skyboxMaterialInstance);
			}
			skyboxMaterialInstance = null;
		}
		m_materialSource = null;
	}

	private Material GetSourceMaterial()
	{
		if (skyboxMaterial != null)
		{
			return skyboxMaterial;
		}
		return null;
	}

	private void CreateMaterialInstance(Material source)
	{
		if (skyboxMaterialInstance != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(skyboxMaterialInstance);
			}
			else
			{
				Object.DestroyImmediate(skyboxMaterialInstance);
			}
		}
		skyboxMaterialInstance = new Material(source)
		{
			name = source.name + "_Instance"
		};
		m_materialSource = source;
	}
}
