using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class WeatherMgr : MonoBehaviour
{
	public enum WeatherSubSystemType
	{
		MainLight,
		GI,
		SunMoon,
		Star,
		Noise,
		Horizon,
		Cloud,
		SkyColor,
		Fog,
		BoxRain,
		ScreenRain,
		WaterObject,
		Lightning,
		SunShaft,
		MAX
	}

	[Serializable]
	public class WeatherConfig
	{
		public WeatherAsset weatherAsset;

		public bool interpolate = true;

		public float interpolateTime = 1f;
	}

	[Header("实时天气")]
	public bool realTimeWeather;

	[Header("skybox材质")]
	public Material environmentMaterial;

	private Material m_RuntimeEnvironmentMaterial;

	private Material m_RuntimeRainMaterial;

	private Material m_RuntimeVolumetricCloudMaterial;

	private Material m_RuntimeCloudComputeMaterial;

	private Material m_RuntimeCloudShadowMaterial;

	private Material m_RuntimeMoonMaterial;

	[Header("一天的秒数(单位：秒)")]
	public float oneDaySeconds = 360f;

	private static float CustomOneDaySeconds = 360f;

	[Header("天气更新间隔(单位：秒)")]
	public float weatherUpdateInterval = 1f;

	private float m_CountDownTimer = 1f;

	private static bool CustomTimeDebug = false;

	private static bool CustomTimeOpen = false;

	private static float CustomTimeInDay;

	private float m_CustomDayThreshold = 0.333f;

	private float m_CustomNightThreshold = 0.833f;

	[Header("开启实时天气调试")]
	public bool openRealTimeDebug;

	[Header("调试目标秒数")]
	public float targetSecond;

	private int m_ActiveRealtimeWeatherIndex;

	[Header("动态天气配置列表")]
	public List<WeatherConfig> weatherAssetList = new List<WeatherConfig>();

	private WeatherAsset m_ActiveWeatherAsset;

	private WeatherAsset m_NextWeatherAsset;

	private WeatherConfig m_ActiveWeatherConfig;

	[Header("静态天气节点列表")]
	public List<WeatherNode> weatherNodeList = new List<WeatherNode>();

	public float nodeChangeInterval = 3f;

	private bool m_NodeChanging;

	private float m_NodeChangeTimer;

	private WeatherNode m_PreviousWeatherNode;

	private WeatherNode m_CurrentWeatherNode;

	[Header("天气最小最大值限制配置")]
	public WeatherMinMaxParam clampConfig;

	private Light m_SunLight;

	private Light m_MoonLight;

	private Vector3 m_PreLightAngle;

	private List<Vector3> m_LightAngleList = new List<Vector3>();

	private bool m_DayPhase;

	private float m_DayPercent;

	private float m_PhaseSecond;

	private int m_PreWeahterPhase = -1;

	private int m_CurrentWeatherPhase;

	private float m_InterpolatePhase;

	private float m_InterpolateStartPoint;

	private float m_TimeScaleFactor = 1f;

	private float m_TimePercentInOneDay;

	private WeatherComponent_BoxRain m_BoxRainComponent;

	private WeatherComponent_Cloud m_CloudComponent;

	private WeatherComponent_Lightning m_LightningComponent;

	private WeatherComponent_Moon m_MoonComponent;

	private List<WeatherSubSystemBase> m_WeatherSubSystemList = new List<WeatherSubSystemBase>();

	private WeatherSubSystem_GI m_CacheGISystem;

	private WeatherSubSystem_Cloud m_CacheCloudSystem;

	public AnimationCurve transitionCurve;

	[Header("调试静态天气节点")]
	public bool debugWeatherNode;

	private Dictionary<string, WeatherNode> m_CacheWeatherNode = new Dictionary<string, WeatherNode>();

	private WeatherLightingType m_CurrentLightingType;

	private Camera m_CacheMainCamera;

	private bool m_WeatherInited;

	private static bool m_ElapseStatus = false;

	private float m_ElapseTimer;

	private float m_ElapseInterval = 1f;

	private float m_ElapseStartPercent;

	private float m_ElapseEndPercent;

	public bool MWeatherInited => m_WeatherInited;

	private void Start()
	{
		initWeather();
	}

	private void OnValid()
	{
		initWeather();
	}

	private void updateSkyboxMaterial()
	{
		if (m_RuntimeEnvironmentMaterial != null && RenderSettings.skybox != m_RuntimeEnvironmentMaterial)
		{
			RenderSettings.skybox = m_RuntimeEnvironmentMaterial;
		}
	}

	private void initWeather()
	{
		initMaterial();
		initComponents();
		initAllSubSystems();
		ResetWeather();
		updateSkyboxMaterial();
		if (realTimeWeather)
		{
			initRealTimeData();
		}
		else
		{
			initWeatherNode();
		}
		m_WeatherInited = true;
	}

	private void initAllSubSystems()
	{
		for (int i = 0; i < 14; i++)
		{
			m_WeatherSubSystemList.Add(getSubSystem((WeatherSubSystemType)i));
		}
	}

	private WeatherSubSystemBase getSubSystem(WeatherSubSystemType subSystemType)
	{
		WeatherSubSystemBase weatherSubSystemBase = null;
		switch (subSystemType)
		{
		case WeatherSubSystemType.MainLight:
			weatherSubSystemBase = new WeatherSubSystem_MainLight();
			weatherSubSystemBase.Init(this, m_RuntimeEnvironmentMaterial);
			break;
		case WeatherSubSystemType.GI:
			m_CacheGISystem = new WeatherSubSystem_GI();
			m_CacheGISystem.Init(this, null);
			weatherSubSystemBase = m_CacheGISystem;
			break;
		case WeatherSubSystemType.SunMoon:
		{
			WeatherSubSystem_SunMoon weatherSubSystem_SunMoon = new WeatherSubSystem_SunMoon();
			weatherSubSystem_SunMoon.Init(this, m_RuntimeEnvironmentMaterial);
			weatherSubSystem_SunMoon.AttachComponent(m_MoonComponent);
			weatherSubSystemBase = weatherSubSystem_SunMoon;
			break;
		}
		case WeatherSubSystemType.Star:
			weatherSubSystemBase = new WeatherSubSystem_Star();
			weatherSubSystemBase.Init(this, m_RuntimeEnvironmentMaterial);
			break;
		case WeatherSubSystemType.Noise:
			weatherSubSystemBase = new WeatherSubSystem_Noise();
			weatherSubSystemBase.Init(this, m_RuntimeEnvironmentMaterial);
			break;
		case WeatherSubSystemType.Horizon:
			weatherSubSystemBase = new WeatherSubSystem_Horizon();
			weatherSubSystemBase.Init(this, m_RuntimeEnvironmentMaterial);
			break;
		case WeatherSubSystemType.Cloud:
			m_CacheCloudSystem = new WeatherSubSystem_Cloud();
			m_CacheCloudSystem.Init(this, GetWeatherMaterial(WeatherMaterialType.VolumetricCloud));
			m_CacheCloudSystem.AttachComponent(m_CloudComponent);
			weatherSubSystemBase = m_CacheCloudSystem;
			break;
		case WeatherSubSystemType.SkyColor:
			weatherSubSystemBase = new WeatherSubSystem_SkyColor();
			weatherSubSystemBase.Init(this, m_RuntimeEnvironmentMaterial);
			break;
		case WeatherSubSystemType.Fog:
			weatherSubSystemBase = new WeatherSubSystem_Fog();
			weatherSubSystemBase.Init(this, null);
			break;
		case WeatherSubSystemType.BoxRain:
		{
			WeatherSubSystem_BoxRain weatherSubSystem_BoxRain = new WeatherSubSystem_BoxRain();
			weatherSubSystem_BoxRain.Init(this, null);
			weatherSubSystem_BoxRain.AttachComponent(m_BoxRainComponent);
			weatherSubSystemBase = weatherSubSystem_BoxRain;
			break;
		}
		case WeatherSubSystemType.ScreenRain:
			weatherSubSystemBase = new WeatherSubSystem_ScreenRain();
			weatherSubSystemBase.Init(this, m_RuntimeRainMaterial);
			break;
		case WeatherSubSystemType.WaterObject:
			weatherSubSystemBase = new WeatherSubSystem_WaterObject();
			weatherSubSystemBase.Init(this, null);
			break;
		case WeatherSubSystemType.Lightning:
		{
			WeatherSubSystem_Lightning weatherSubSystem_Lightning = new WeatherSubSystem_Lightning();
			weatherSubSystem_Lightning.Init(this, null);
			weatherSubSystem_Lightning.AttachComponent(m_LightningComponent);
			weatherSubSystemBase = weatherSubSystem_Lightning;
			break;
		}
		case WeatherSubSystemType.SunShaft:
			weatherSubSystemBase = new WeatherSubSystem_SunShaft();
			weatherSubSystemBase.Init(this, null);
			break;
		}
		return weatherSubSystemBase;
	}

	private void initComponents()
	{
		m_BoxRainComponent = GetComponentInChildren<WeatherComponent_BoxRain>();
		m_LightningComponent = GetComponentInChildren<WeatherComponent_Lightning>();
		if (m_LightningComponent != null)
		{
			m_LightningComponent.Init(this);
		}
		m_CloudComponent = GetComponentInChildren<WeatherComponent_Cloud>();
		if (m_CloudComponent != null)
		{
			m_CloudComponent.Init(this);
		}
		if (Application.isPlaying)
		{
			m_MoonComponent = GetComponentInChildren<WeatherComponent_Moon>();
			if (m_MoonComponent != null)
			{
				m_MoonComponent.Init(this);
			}
		}
	}

	private void initMaterial()
	{
		if (environmentMaterial != null)
		{
			UnityEngine.Debug.LogWarning("init mat 1");
			m_RuntimeEnvironmentMaterial = UnityEngine.Object.Instantiate(environmentMaterial);
		}
		if (m_RuntimeRainMaterial == null)
		{
			UnityEngine.Debug.LogWarning("init mat 2");
			Shader shader = Shader.Find("VN/WS/RainWindow");
			if (shader != null)
			{
				m_RuntimeRainMaterial = new Material(shader);
				RendererFeature_Rain.SetRainMaterial(m_RuntimeRainMaterial);
			}
		}
	}

	public Material GetWeatherMaterial(WeatherMaterialType materialType)
	{
		switch (materialType)
		{
		case WeatherMaterialType.Skybox:
			return m_RuntimeEnvironmentMaterial;
		case WeatherMaterialType.ScreenRain:
			return m_RuntimeRainMaterial;
		case WeatherMaterialType.CloudCompute:
			if (m_RuntimeCloudComputeMaterial == null && m_CloudComponent != null)
			{
				m_RuntimeCloudComputeMaterial = m_CloudComponent.GetCloudMaterial(materialType);
			}
			return m_RuntimeCloudComputeMaterial;
		case WeatherMaterialType.VolumetricCloud:
			if (m_RuntimeVolumetricCloudMaterial == null && m_CloudComponent != null)
			{
				m_RuntimeVolumetricCloudMaterial = m_CloudComponent.GetCloudMaterial(materialType);
			}
			return m_RuntimeVolumetricCloudMaterial;
		case WeatherMaterialType.CloudShadow:
			if (m_RuntimeCloudShadowMaterial == null && m_CloudComponent != null)
			{
				m_RuntimeCloudShadowMaterial = m_CloudComponent.GetCloudMaterial(materialType);
			}
			return m_RuntimeCloudShadowMaterial;
		case WeatherMaterialType.Moon:
			if (m_RuntimeMoonMaterial == null && m_MoonComponent != null)
			{
				m_RuntimeMoonMaterial = m_MoonComponent.GetMoonMaterial();
			}
			return m_RuntimeMoonMaterial;
		default:
			return null;
		}
	}

	private void initRealTimeData()
	{
		m_CountDownTimer = weatherUpdateInterval;
		m_ActiveRealtimeWeatherIndex = 0;
		initSunLightParam();
		updateWeather();
	}

	private void initWeatherNode()
	{
		initSunLightParam();
		if (weatherNodeList.Count > 0)
		{
			m_CurrentWeatherNode = weatherNodeList.get_Item(0);
			setWeatherNodeToComponentList();
			WeatherHelper.DirectChangeWeatherLightingType(m_CurrentWeatherNode.giConfigName);
			updateWeatherNode(0f);
		}
	}

	private void setRealtimeWeatherToComponentList()
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.ChangeWeatherAsset(m_ActiveWeatherAsset, m_NextWeatherAsset);
		}
	}

	private void setWeatherNodeToComponentList()
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.ChangeWeatherNode(m_CurrentWeatherNode, m_PreviousWeatherNode);
		}
	}

	private void initSunLightParam()
	{
		if (realTimeWeather)
		{
			if (weatherAssetList.Count > 0)
			{
				m_LightAngleList.Clear();
				for (int i = 0; i < weatherAssetList.Count; i++)
				{
					m_LightAngleList.Add(weatherAssetList.get_Item(i).weatherAsset.directionalLightAngle);
				}
			}
		}
		else if (weatherNodeList.Count > 0)
		{
			m_LightAngleList.Clear();
			for (int j = 0; j < weatherNodeList.Count; j++)
			{
				m_LightAngleList.Add(weatherNodeList.get_Item(j).directionalLightAngle);
			}
		}
	}

	public Light GetActiveLight()
	{
		if (m_SunLight != null && m_SunLight.enabled)
		{
			return m_SunLight;
		}
		if (m_MoonLight != null && m_MoonLight.enabled)
		{
			return m_MoonLight;
		}
		return m_SunLight;
	}

	public void SetDayPhase(bool dayPhase)
	{
		m_DayPhase = dayPhase;
	}

	public bool InDayPhase()
	{
		return m_DayPhase;
	}

	public Light GetSunLight()
	{
		findMainLight();
		return m_SunLight;
	}

	public Light GetMoonLight()
	{
		findMainLight();
		return m_MoonLight;
	}

	private void findMainLight()
	{
		if (!(m_SunLight == null))
		{
			return;
		}
		GameObject gameObject = GameObject.FindGameObjectWithTag("SunLight");
		if (!(gameObject != null))
		{
			return;
		}
		m_SunLight = gameObject.GetComponent<Light>();
		if (gameObject.transform.childCount > 0)
		{
			Transform child = gameObject.transform.GetChild(0);
			if (child != null)
			{
				m_MoonLight = child.GetComponent<Light>();
			}
		}
	}

	private void setWeatherAsset(int weatherPhase)
	{
		if (weatherPhase != m_PreWeahterPhase && weatherPhase >= 0 && weatherPhase < weatherAssetList.Count)
		{
			if (m_ActiveWeatherAsset != null)
			{
				Shader.SetGlobalColor("_MinTransitionColor", m_ActiveWeatherAsset.minGITransitionColor);
			}
			m_PreWeahterPhase = weatherPhase;
			m_ActiveWeatherConfig = weatherAssetList.get_Item(weatherPhase);
			m_ActiveWeatherAsset = m_ActiveWeatherConfig.weatherAsset;
			m_ActiveRealtimeWeatherIndex = weatherPhase;
			int num = weatherPhase + 1;
			if (num >= weatherAssetList.Count)
			{
				num = 0;
			}
			m_NextWeatherAsset = weatherAssetList.get_Item(num).weatherAsset;
			m_InterpolatePhase = 0f;
			if (m_ActiveWeatherConfig.interpolate)
			{
				m_InterpolateStartPoint = 1f - m_ActiveWeatherConfig.interpolateTime / m_PhaseSecond;
			}
			setRealtimeWeatherToComponentList();
		}
	}

	private float getInterpolatePercent()
	{
		float num = m_ActiveWeatherConfig.interpolateTime / m_PhaseSecond;
		float num2 = m_DayPercent - (1f - num);
		if (num2 > 0f)
		{
			return num2 * m_PhaseSecond / m_ActiveWeatherConfig.interpolateTime;
		}
		return 0f;
	}

	public void ChangeWeather(int weatherIndex)
	{
		setWeatherAsset(weatherIndex);
	}

	public bool CheckCacheWeatherNode(string weatherName, float changeInterval)
	{
		if (m_CacheWeatherNode.TryGetValue(weatherName, out var value) && value != null)
		{
			ChangeWeatherNode(value, changeInterval);
			return true;
		}
		return false;
	}

	public void AddCacheWeatherNode(string weatherName, WeatherNode weatherNode)
	{
		m_CacheWeatherNode.set_Item(weatherName, weatherNode);
	}

	public int GetNowWeatherNodeIndex()
	{
		if (m_CurrentWeatherNode != null && weatherNodeList != null)
		{
			return weatherNodeList.IndexOf(m_CurrentWeatherNode);
		}
		return -1;
	}

	public void ChangeWeatherNode(WeatherNode weatherNode, float changeInterval)
	{
		m_NodeChanging = true;
		m_NodeChangeTimer = 0f;
		nodeChangeInterval = changeInterval;
		m_PreviousWeatherNode = m_CurrentWeatherNode;
		m_CurrentWeatherNode = weatherNode;
		setWeatherNodeToComponentList();
		ChangeWeatherNodeGI(WeatherLightingType.None);
	}

	public void ChangeWeatherNode(int nodeIndex, float changeInterval)
	{
		if (nodeIndex >= 0 && nodeIndex < weatherNodeList.Count)
		{
			WeatherNode currentWeatherNode = weatherNodeList.get_Item(nodeIndex);
			m_NodeChanging = true;
			m_NodeChangeTimer = 0f;
			nodeChangeInterval = changeInterval;
			m_PreviousWeatherNode = m_CurrentWeatherNode;
			m_CurrentWeatherNode = currentWeatherNode;
			setWeatherNodeToComponentList();
			ChangeWeatherNodeGI(WeatherLightingType.None);
		}
	}

	public WeatherMinMaxParam GetWeatherClampConfig()
	{
		return clampConfig;
	}

	private void updateWeatherNode(float percent)
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.UpdateWeatherNodeData(percent);
		}
	}

	public void StartRunWeather(int weatherIndex)
	{
		setWeatherAsset(weatherIndex);
	}

	public void SetDayPercent(float percent)
	{
		openRealTimeDebug = true;
		targetSecond = percent * getOneDaySeconds();
		updateWeather();
	}

	public void SetCustomTimePercent(float percent)
	{
		percent = ((percent > 1f) ? (percent - 1f) : percent);
		CustomTimeDebug = true;
		CustomTimeOpen = false;
		targetSecond = percent * CustomOneDaySeconds;
		updateWeather();
	}

	public void SetCustomTime(float targetTime)
	{
		CustomTimeDebug = true;
		CustomTimeOpen = false;
		targetSecond = targetTime;
		updateWeather();
	}

	public static void ConfirmCustomTimePercent(float percent)
	{
		if (!m_ElapseStatus)
		{
			percent = ((percent > 1f) ? (percent - 1f) : percent);
			CustomTimeDebug = false;
			CustomTimeOpen = true;
			CustomTimeInDay = percent * CustomOneDaySeconds;
		}
	}

	public void FastElapseWeather(float startPercent, float endPercent, float transitionTime)
	{
		m_ElapseStartPercent = startPercent;
		m_ElapseEndPercent = ((endPercent < startPercent) ? (endPercent + 1f) : endPercent);
		m_ElapseInterval = transitionTime;
		m_TimeScaleFactor = (m_ElapseEndPercent - m_ElapseStartPercent) * getOneDaySeconds() / m_ElapseInterval;
		m_ElapseTimer = 0f;
		m_ElapseStatus = true;
	}

	private void transitionWeatherTime(float dTime)
	{
		if (m_ElapseStatus)
		{
			m_ElapseTimer += dTime;
			if (m_ElapseTimer >= m_ElapseInterval)
			{
				m_ElapseStatus = false;
				m_ElapseTimer = 0f;
				m_TimeScaleFactor = 1f;
				ConfirmCustomTimePercent(m_ElapseEndPercent);
			}
			else
			{
				float num = m_ElapseTimer / m_ElapseInterval;
				float customTimePercent = (m_ElapseEndPercent - m_ElapseStartPercent) * num + m_ElapseStartPercent;
				SetCustomTimePercent(customTimePercent);
			}
		}
	}

	public void ExternalUpdate()
	{
		updateWeather();
	}

	public void ConfirmCustomTime(float targetTime)
	{
		CustomTimeDebug = false;
		CustomTimeOpen = true;
		CustomTimeInDay = targetTime;
		updateWeather();
	}

	public bool IsRealTimeWeather()
	{
		return realTimeWeather;
	}

	public float GetDebugTargetTimer()
	{
		return targetSecond;
	}

	public bool IsDebugWeatherMode()
	{
		return openRealTimeDebug;
	}

	private float getOneDaySeconds()
	{
		if (openRealTimeDebug)
		{
			return oneDaySeconds;
		}
		if (CustomTimeOpen || CustomTimeDebug)
		{
			return CustomOneDaySeconds;
		}
		return oneDaySeconds;
	}

	public void ChangeWeatherMode(bool realTime)
	{
		realTimeWeather = realTime;
		initWeather();
	}

	public void EnableWeatherDebug(bool enableDebug)
	{
		openRealTimeDebug = enableDebug;
	}

	public void EnableRealWeather(bool realWeather)
	{
		realTimeWeather = realWeather;
	}

	public void EnableNodeDebug(bool enableDebug)
	{
		debugWeatherNode = enableDebug;
	}

	public static void SetCustomOneDaySeconds(float daySeconds)
	{
		CustomOneDaySeconds = daySeconds;
	}

	public void SetOneDaySeconds(float daySeconds)
	{
		oneDaySeconds = daySeconds;
		m_CountDownTimer = 0f;
	}

	public void SetRefreshInterval(float interval)
	{
		weatherUpdateInterval = interval;
		m_CountDownTimer = 0f;
	}

	public void ResetWeather()
	{
		m_ActiveRealtimeWeatherIndex = -1;
		m_ActiveWeatherAsset = null;
		resetAllSubSystem();
	}

	private void updateWeather()
	{
		if (realTimeWeather && (Application.isPlaying || openRealTimeDebug))
		{
			if (openRealTimeDebug)
			{
				cancelAllSystemTransition();
			}
			updateDayPercent();
			setWeatherAsset(m_CurrentWeatherPhase);
			autoChangeLighting(m_TimePercentInOneDay);
			if (!(m_ActiveWeatherAsset == null))
			{
				updateInterpolatePhase();
				updateAllRealtimeSubSystem();
			}
		}
	}

	private void updateAllRealtimeSubSystem()
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.UpdateRealtimeWeather(m_DayPercent, m_InterpolateStartPoint, m_InterpolatePhase);
		}
	}

	private void updateDayPercent()
	{
		float num = getOneDaySeconds();
		m_PhaseSecond = num / (float)weatherAssetList.Count;
		int num2 = 0 | (CustomTimeDebug ? 1 : 0);
		TimeSpan timeOfDay = DateTime.Now.TimeOfDay;
		float num3 = ((num2 != 0) ? targetSecond : (CustomTimeOpen ? CustomTimeInDay : ((float)timeOfDay.TotalSeconds))) % num;
		num3 -= 0.25f * num;
		num3 = ((num3 < 0f) ? (num3 + num) : num3);
		int num4 = Mathf.FloorToInt(num3 / m_PhaseSecond);
		if (num4 >= weatherAssetList.Count)
		{
			num4 = 0;
		}
		if (num4 == 0)
		{
			_ = m_CurrentWeatherPhase;
		}
		m_CurrentWeatherPhase = num4;
		m_DayPercent = (num3 - (float)m_CurrentWeatherPhase * m_PhaseSecond) / m_PhaseSecond;
		m_DayPercent = m_DayPercent * 100f % 100f / 100f;
		m_TimePercentInOneDay = num3 / num;
	}

	private void autoChangeLighting(float dayPercent)
	{
		if (m_CacheGISystem == null || m_CacheGISystem.GetGITransitionStatus())
		{
			return;
		}
		calculateGIPhase();
		WeatherLightingType nextGIType = getNextGIType(dayPercent);
		if (nextGIType == WeatherLightingType.None)
		{
			return;
		}
		float num = getOneDaySeconds();
		if (m_CurrentLightingType == WeatherLightingType.None)
		{
			if (dayPercent <= 0.5f)
			{
				float startTimer = dayPercent * num;
				m_CacheGISystem.SetGIParam(startTimer, nextGIType);
			}
			else
			{
				changeWeatherLightingType(nextGIType);
			}
		}
		else if (m_CurrentLightingType != nextGIType)
		{
			float startTimer2 = dayPercent * num;
			m_CacheGISystem.SetGIParam(startTimer2, nextGIType);
		}
	}

	private WeatherLightingType getNextGIType(float dayPercent)
	{
		WeatherLightingType weatherLightingType = WeatherLightingType.None;
		if ((m_CustomDayThreshold < m_CustomNightThreshold && dayPercent >= m_CustomDayThreshold && dayPercent < m_CustomNightThreshold) || (m_CustomDayThreshold > m_CustomNightThreshold && dayPercent >= m_CustomDayThreshold))
		{
			return WeatherLightingType.Day;
		}
		if ((m_CustomDayThreshold < m_CustomNightThreshold && dayPercent >= m_CustomDayThreshold) || (m_CustomDayThreshold > m_CustomNightThreshold && dayPercent >= m_CustomNightThreshold && dayPercent < m_CustomDayThreshold))
		{
			return WeatherLightingType.Night;
		}
		if (dayPercent <= 0.5f)
		{
			return WeatherLightingType.Day;
		}
		return WeatherLightingType.Night;
	}

	private void calculateGIPhase()
	{
		float num = 5f;
		if (realTimeWeather)
		{
			if (m_ActiveWeatherAsset != null)
			{
				num = m_ActiveWeatherAsset.giFadeTime / getOneDaySeconds();
			}
		}
		else if (m_CurrentWeatherNode != null)
		{
			num = m_CurrentWeatherNode.giFadeTime / getOneDaySeconds();
		}
		m_CustomDayThreshold = 0f - num + 1f;
		m_CustomNightThreshold = 0.5f - num;
	}

	private void updateInterpolatePhase()
	{
		if (m_ActiveWeatherConfig.interpolate)
		{
			m_InterpolatePhase = getInterpolatePercent();
		}
	}

	public void ControlSingleWeatherEffect(WeatherSubSystemType systemType, float controlFactor, float interval)
	{
		if (systemType >= WeatherSubSystemType.MainLight && (int)systemType < m_WeatherSubSystemList.Count)
		{
			m_WeatherSubSystemList.get_Item((int)systemType)?.SetTotalTransitionFactor(controlFactor, interval);
		}
	}

	public void RevertSingleWeatherEffect(WeatherSubSystemType systemType, float interval)
	{
		if (systemType >= WeatherSubSystemType.MainLight && (int)systemType < m_WeatherSubSystemList.Count)
		{
			m_WeatherSubSystemList.get_Item((int)systemType)?.RevertWeather(interval);
		}
	}

	public void SetRainTotalControl(float controlFactor, float interval)
	{
		controlFactor = Mathf.Clamp01(controlFactor);
		ControlSingleWeatherEffect(WeatherSubSystemType.BoxRain, controlFactor, interval);
		ControlSingleWeatherEffect(WeatherSubSystemType.ScreenRain, controlFactor, interval);
		ControlSingleWeatherEffect(WeatherSubSystemType.WaterObject, controlFactor, interval);
		ControlSingleWeatherEffect(WeatherSubSystemType.Cloud, controlFactor, interval);
		ControlSingleWeatherEffect(WeatherSubSystemType.MainLight, controlFactor, interval);
	}

	public void RevertRainControl(float interval)
	{
		RevertSingleWeatherEffect(WeatherSubSystemType.BoxRain, interval);
		RevertSingleWeatherEffect(WeatherSubSystemType.ScreenRain, interval);
		float interval2 = ((clampConfig != null) ? clampConfig.waterFadeInterval : interval);
		RevertSingleWeatherEffect(WeatherSubSystemType.WaterObject, interval2);
		RevertSingleWeatherEffect(WeatherSubSystemType.Cloud, interval);
		RevertSingleWeatherEffect(WeatherSubSystemType.MainLight, interval);
	}

	public void SetFogTotalControl(float controlFactor, float interval)
	{
		controlFactor = Mathf.Clamp01(controlFactor);
		ControlSingleWeatherEffect(WeatherSubSystemType.Fog, controlFactor, interval);
	}

	public void RevertFogTotalControl(float interval)
	{
		RevertSingleWeatherEffect(WeatherSubSystemType.Fog, interval);
	}

	public void SetLightningCloud(float intensity, Color targetColor)
	{
		if (m_CacheCloudSystem != null)
		{
			m_CacheCloudSystem.SetLightningCloud(intensity, targetColor);
		}
	}

	public void ResetLightningCloud()
	{
		if (m_CacheCloudSystem != null)
		{
			m_CacheCloudSystem.ResetLock();
		}
	}

	public void TransitionWeather(WeatherType targetType)
	{
		_ = 1;
	}

	public void StopWeatherEffect()
	{
		resetAllSubSystem();
	}

	private void resetAllSubSystem()
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.Reset();
		}
	}

	private void cancelAllSystemTransition()
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.CancelTransition();
		}
	}

	public Camera GetMainCamera()
	{
		if (m_CacheMainCamera == null)
		{
			m_CacheMainCamera = Camera.main;
		}
		return m_CacheMainCamera;
	}

	public void ResetWeatherEffect()
	{
		updateWeatherNode(1f);
	}

	public void DirectChangeGI(GILightingConfig giConfig)
	{
		m_CacheGISystem.ChangeLightingType(WeatherLightingType.None, giConfig.lightColorMap, giConfig.lightDirectionMap, giConfig.probeSH);
	}

	public void ChangeLightingType(WeatherLightingType lightingType, Texture2D[] lightColorMaps, Texture2D[] lightDirMaps, GIBakeProbeSH probeSH)
	{
		if (lightingType != m_CurrentLightingType)
		{
			m_CurrentLightingType = lightingType;
			m_CacheGISystem.ChangeLightingType(lightingType, lightColorMaps, lightDirMaps, probeSH);
		}
	}

	private void OnApplicationQuit()
	{
		if (Application.isEditor)
		{
			Shader.SetGlobalFloat(WeatherShaderConfig.Rain_WaterHeightPropertyId, 0f);
		}
	}

	public void ChangeGILighting(WeatherLightingType wlt, GILightingConfig giConfig)
	{
		if (giConfig != null)
		{
			ChangeLightingType(wlt, giConfig.lightColorMap, giConfig.lightDirectionMap, giConfig.probeSH);
		}
	}

	private void changeWeatherLightingType(WeatherLightingType wlt)
	{
		WeatherHelper.ChangeWeatherLightingType(wlt);
	}

	public void ChangeWeatherNodeGI(WeatherLightingType wlt)
	{
		if (m_CacheGISystem != null)
		{
			m_CacheGISystem.SetGIParam(0f, wlt);
		}
	}

	private void transitionWeatherNode(float dt)
	{
		if (m_NodeChanging)
		{
			m_NodeChangeTimer += dt;
			if (m_NodeChangeTimer < nodeChangeInterval)
			{
				updateWeatherNode(m_NodeChangeTimer / nodeChangeInterval);
				return;
			}
			m_NodeChangeTimer = 0f;
			m_NodeChanging = false;
			updateWeatherNode(1f);
		}
		else if (debugWeatherNode)
		{
			initWeatherNode();
			updateWeatherNode(1f);
		}
	}

	private void updateWeatherTransform()
	{
		Camera mainCamera = GetMainCamera();
		if (mainCamera != null)
		{
			Transform transform = mainCamera.transform;
			base.transform.position = transform.position;
			base.transform.eulerAngles = transform.eulerAngles.y * Vector3.up;
		}
	}

	private void tickAllSubSystem(float dTime)
	{
		for (int i = 0; i < m_WeatherSubSystemList.Count; i++)
		{
			m_WeatherSubSystemList.get_Item(i)?.TickSubSystem(dTime);
		}
	}

	public float GetTimeScaleFactor()
	{
		return m_TimeScaleFactor;
	}

	private void Update()
	{
		updateSkyboxMaterial();
		updateWeatherTransform();
		float deltaTime = Time.deltaTime;
		float num = deltaTime * m_TimeScaleFactor;
		if (!CustomTimeOpen && !CustomTimeDebug && m_ActiveRealtimeWeatherIndex != -1)
		{
			m_CountDownTimer -= deltaTime;
			if (m_CountDownTimer <= 0f)
			{
				m_CountDownTimer = weatherUpdateInterval;
				updateWeather();
			}
		}
		transitionWeatherNode(num);
		tickAllSubSystem(num);
		transitionWeatherTime(deltaTime);
	}

	private void OnDisable()
	{
		StopWeatherEffect();
	}
}
