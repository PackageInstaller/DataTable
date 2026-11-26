using System;
using System.Collections.Generic;
using AzurEngine.Events;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Internal;
using UnityEngine.Rendering.Azur.Quality;
using UnityEngine.Rendering.Azur.Weather;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
public class RealWeatherController : MonoBehaviour
{
	public static bool DisableWeatherMotion;

	public static bool DisableRenderElements;

	public const float k_MaxTimeOfDay = 2400f;

	public const float k_MaxSeasonTime = 4f;

	public const float k_TODCoeff = 36f;

	public const string k_GlobalTheme = "Global";

	public EWeatherGroup groupType;

	public PipelineAssetConstant.SceneType sceneType;

	private AzurPlanarReflection _azurPlanarReflection;

	[NonSerialized]
	public AzurWeatherSettings WeatherSettings;

	[NonSerialized]
	public int ModuleUpdateBatchIndex;

	[NonSerialized]
	private Dictionary<string, int> _themeIdMap = new Dictionary<string, int>();

	[NonSerialized]
	private int _curWeatherId = -1;

	[NonSerialized]
	private int _lastWeatherId = -1;

	[NonSerialized]
	private int _batchOverride = -1;

	[Space(8f)]
	[SerializeField]
	[Range(0f, 2400f)]
	[Tooltip("0.0 = 正子时\n0.5 = 正午时\n1.0 = 正子时")]
	public float timeOfDay = 960f;

	[Tooltip("0 = Winter\n1 = Sprint\n2 = Sunmmer\n3=Autumn\n4=Winter")]
	public float seasonOfYear = 2f;

	public bool canUpdate = true;

	[Tooltip("时间更新的速度")]
	[SerializeField]
	[Range(0f, 1200f)]
	public float timeTick;

	public float todUpdateInterval = 0.01f;

	public float timeOfDaySec = 34560f;

	public float timeTickCoeff = 12f;

	[Tooltip("季节更新的速度")]
	[SerializeField]
	[Range(0f, 2f)]
	public float seasonTick;

	[SerializeField]
	[Min(0f)]
	[FormerlySerializedAs("curWeatherName")]
	private string m_curWeatherName;

	[SerializeField]
	public WeatherTimes time = new WeatherTimes();

	[SerializeField]
	public WeatherSeason season = new WeatherSeason();

	[NonSerialized]
	public int isReverseTime = 1;

	[NonSerialized]
	public int isReverseSeason = 1;

	public bool animTimeNormalized;

	[SerializeField]
	[Range(0.01f, 1f)]
	public float cameraTriggerFadeSpd = 0.2f;

	public WeatherTrigger weatherTrigger;

	private bool _stackTop;

	private int _fullUpdateCountOnStart = 30;

	private bool _isMobile;

	private readonly HashSet<string> _allThemeNamesSet = new HashSet<string>();

	private readonly Dictionary<Type, WeatherBaseModule> _moduleTypeDict = new Dictionary<Type, WeatherBaseModule>();

	private string _triggerTheme = "";

	[NonSerialized]
	private bool _explicitThemeSet;

	[NonSerialized]
	private string _lastBlendMode = "—";

	[NonSerialized]
	private float _fadeSpd = 0.05f;

	private Volume _weatherVolume;

	public Flare flareVolume;

	public bool HasPendingUpdates
	{
		get
		{
			if (!(lerpPercent < 1f) && _fullUpdateCountOnStart <= 0)
			{
				return ModuleUpdateBatchIndex != 0;
			}
			return true;
		}
	}

	public bool HasTriggerChange
	{
		get
		{
			WeatherTrigger component = VolumeManager.instance.stack.GetComponent<WeatherTrigger>();
			if (component == null)
			{
				return false;
			}
			if (component.lastTheme != _triggerTheme && !string.IsNullOrEmpty(component.lastTheme))
			{
				return true;
			}
			if (component.weatherTheme.overrideState && component.lastThemeWeight > 0f)
			{
				return component.lastThemeWeight < 1f;
			}
			return false;
		}
	}

	public int ActiveBatchSize
	{
		get
		{
			if (_batchOverride <= 0)
			{
				return WeatherSettings.moduleUpdateBatch;
			}
			return _batchOverride;
		}
	}

	public string curWeatherName
	{
		get
		{
			return m_curWeatherName;
		}
		set
		{
			if (string.IsNullOrEmpty(m_curWeatherName))
			{
				lerpPercent = 1f;
			}
			else if (lastWeatherName == value)
			{
				lerpPercent = 1f - lerpPercent;
			}
			else
			{
				lerpPercent = 0f;
			}
			lastWeatherName = m_curWeatherName;
			m_curWeatherName = value;
			_lastWeatherId = GetThemeId(lastWeatherName);
			_curWeatherId = GetThemeId(m_curWeatherName);
		}
	}

	public string lastWeatherName { get; set; }

	public bool autoUpdate { get; set; } = true;

	public float lerpPercent { get; set; } = 1f;

	public bool StackTop
	{
		get
		{
			return _stackTop;
		}
		set
		{
			_stackTop = value;
		}
	}

	public float AnimTime => time.animTime;

	public bool Active
	{
		get
		{
			if (enabled && gameObject.activeInHierarchy)
			{
				return StackTop;
			}
			return false;
		}
	}

	public int ThemeCount => AllThemeNames.Count;

	public List<string> AllThemeNames { get; } = new List<string>();

	public List<WeatherBaseModule> AllWeatherModules { get; } = new List<WeatherBaseModule>();

	public void SetBatchOverride(int value)
	{
		_batchOverride = value;
		if (value <= 1)
		{
			ModuleUpdateBatchIndex = 0;
		}
	}

	public void ClearBatchOverride()
	{
		_batchOverride = -1;
	}

	public void ResetFullUpdateCount(int count = 30)
	{
		_fullUpdateCountOnStart = count;
	}

	private void OnEnable()
	{
		autoUpdate = true;
		QualityAgent<AzurWeatherSettings> qualityAgent = AzurQuality.RegisterAgent<AzurWeatherSettings>("Weather");
		WeatherSettings = qualityAgent.Data;
		if (!Singleton<RealWeather>.isInstanced)
		{
			Singleton<RealWeather>.GetInstance();
		}
		RealWeather.Register(this, groupType);
		UniversalRenderPipeline.SwitchUiSceneType(PipelineAssetManager.ConvertOldSceneType(sceneType));
		_fullUpdateCountOnStart = 30;
		WeatherBaseModule[] componentsInChildren = GetComponentsInChildren<WeatherBaseModule>(includeInactive: true);
		foreach (WeatherBaseModule weatherBaseModule in componentsInChildren)
		{
			if (weatherBaseModule.gameObject.activeSelf)
			{
				AddModule(weatherBaseModule);
				weatherBaseModule.ResetController(this);
			}
		}
		RegisterVolumeComponent<Flare>(out flareVolume);
		if (flareVolume != null)
		{
			flareVolume.active = true;
			flareVolume.isEnabled.value = true;
			flareVolume.isEnabled.overrideState = true;
		}
		bool isMobile = (_isMobile = Singleton<AppConfigManager>.isInstanced && AppConfigManager.Platform != EAppPlatform.Standalone && AppConfigManager.Platform != EAppPlatform.PS5);
		_azurPlanarReflection = new AzurPlanarReflection();
		if (sceneType == PipelineAssetConstant.SceneType.AmalaSea)
		{
			_azurPlanarReflection.OnEnable(transform, isMobile);
			EngineEventManager.Trigger<EngineEvents.UpdateCameraInfo>();
		}
		RebuildThemeIdMap();
		EnsureGlobalThemeName();
		WeatherTrigger component = VolumeManager.instance.stack.GetComponent<WeatherTrigger>();
		if ((bool)component)
		{
			component.weatherTheme.overrideState = false;
			component.weatherTheme.value = "";
			component.lastTheme = "";
			component.baseTheme = "";
			component.lastThemeWeight = 0f;
		}
		_triggerTheme = "";
		Tick(0f);
	}

	private void OnDisable()
	{
		if (!Singleton<RealWeather>.isInstanced)
		{
			Singleton<RealWeather>.GetInstance();
		}
		_azurPlanarReflection.OnDisable();
		StackTop = false;
		RealWeather.UnRegister(this, groupType);
		if (_weatherVolume != null)
		{
			_weatherVolume.Profile.components.Clear();
			_weatherVolume.Profile.Reset();
			flareVolume = null;
		}
	}

	private void Update()
	{
		if (sceneType == PipelineAssetConstant.SceneType.AmalaSea)
		{
			_azurPlanarReflection.Update(_isMobile);
		}
		if (!canUpdate)
		{
			return;
		}
		using (new WeatherProfilerScope("Weather - Tick"))
		{
			Tick(TimeDefine.DeltaTime);
		}
	}

	public void SetWeather(string themeName, float fadeSpd = 0.05f)
	{
		if (!string.IsNullOrEmpty(themeName) && !(themeName == curWeatherName) && _allThemeNamesSet.Contains(themeName))
		{
			curWeatherName = themeName;
			_explicitThemeSet = true;
			_fadeSpd = Mathf.Clamp(fadeSpd, 0.01f, 1f);
		}
	}

	public void WeatherModuleResetTheme(float deltaTime = 0f)
	{
		if (!autoUpdate)
		{
			return;
		}
		float num = _fadeSpd * 10f * deltaTime;
		weatherTrigger = VolumeManager.instance.stack.GetComponent<WeatherTrigger>();
		if ((bool)weatherTrigger && weatherTrigger.weatherTheme.overrideState)
		{
			if (!string.IsNullOrEmpty(weatherTrigger.lastTheme) && (weatherTrigger.lastTheme != _triggerTheme || (_fullUpdateCountOnStart <= 0 && !_explicitThemeSet && curWeatherName != weatherTrigger.lastTheme)))
			{
				_triggerTheme = weatherTrigger.lastTheme;
				SetWeather(_triggerTheme, cameraTriggerFadeSpd);
			}
			if (!string.IsNullOrEmpty(weatherTrigger.baseTheme) && weatherTrigger.baseTheme != curWeatherName && weatherTrigger.baseTheme != lastWeatherName && _allThemeNamesSet.Contains(weatherTrigger.baseTheme))
			{
				lastWeatherName = weatherTrigger.baseTheme;
				_lastWeatherId = GetThemeId(lastWeatherName);
			}
			if (!string.IsNullOrEmpty(lastWeatherName) && curWeatherName == _triggerTheme)
			{
				float lastThemeWeight = weatherTrigger.lastThemeWeight;
				lerpPercent = ((lastThemeWeight < lerpPercent) ? Mathf.Max(lerpPercent - num, lastThemeWeight) : Mathf.Min(lerpPercent + num, lastThemeWeight));
				_lastBlendMode = "positional";
			}
			else
			{
				lerpPercent = Mathf.Clamp01(lerpPercent + num);
				_lastBlendMode = "timer";
			}
		}
		else
		{
			lerpPercent = Mathf.Clamp01(lerpPercent + num);
		}
	}

	public void ApplyVolumeWeatherImmediately()
	{
		WeatherModuleResetTheme();
		if ((bool)weatherTrigger && weatherTrigger.weatherTheme.overrideState && !string.IsNullOrEmpty(weatherTrigger.lastTheme) && curWeatherName != weatherTrigger.lastTheme)
		{
			_triggerTheme = weatherTrigger.lastTheme;
			SetWeather(_triggerTheme, cameraTriggerFadeSpd);
		}
		lerpPercent = (((bool)weatherTrigger && weatherTrigger.weatherTheme.overrideState && !string.IsNullOrEmpty(lastWeatherName) && curWeatherName == _triggerTheme) ? weatherTrigger.lastThemeWeight : 1f);
		ResetFullUpdateCount();
		Tick(0f);
	}

	public void Tick(float deltaTime, bool force = true)
	{
		if (Active)
		{
			WeatherModuleResetTheme(deltaTime);
			TickWeatherTime(deltaTime);
			TickWeatherModules(deltaTime);
		}
	}

	public void TickWeatherTime(float deltaTime)
	{
		if (timeTickCoeff > 0f)
		{
			timeOfDaySec += (float)isReverseTime * timeTickCoeff * deltaTime;
			timeOfDay = timeOfDaySec / 36f;
		}
		if (timeOfDay > TimeDefine.DAY_TIME_MAX)
		{
			timeOfDay %= TimeDefine.DAY_TIME_MAX;
			timeOfDaySec = timeOfDay * 36f;
		}
		using (new WeatherProfilerScope("Update Time"))
		{
			time.Update(timeOfDay, animTimeNormalized);
		}
	}

	private void UpdateBatchIndex(out int startIndex, out int endIndex)
	{
		startIndex = 0;
		endIndex = AllWeatherModules.Count;
		if (Application.isPlaying)
		{
			if (_fullUpdateCountOnStart > 0)
			{
				_fullUpdateCountOnStart--;
			}
			else if (lerpPercent >= 1f && ActiveBatchSize > 1)
			{
				int num = Mathf.CeilToInt((float)AllWeatherModules.Count / (float)ActiveBatchSize);
				startIndex = num * ModuleUpdateBatchIndex;
				endIndex = Mathf.Min(startIndex + num, AllWeatherModules.Count);
				ModuleUpdateBatchIndex = (ModuleUpdateBatchIndex + 1) % ActiveBatchSize;
			}
		}
	}

	public void TickWeatherModules(float deltaTime)
	{
		UpdateBatchIndex(out var startIndex, out var endIndex);
		using (new WeatherProfilerScope("Update Setting+Input+Output"))
		{
			for (int i = startIndex; i < endIndex; i++)
			{
				WeatherBaseModule weatherBaseModule = AllWeatherModules.get_Item(i);
				if (!(weatherBaseModule == null))
				{
					weatherBaseModule.UpdateSetting(time);
					weatherBaseModule.UpdateInput(_lastWeatherId, _curWeatherId, lerpPercent, time);
					weatherBaseModule.UpdateOutput(time);
				}
			}
		}
		using (new WeatherProfilerScope("Update Volume"))
		{
			for (int j = startIndex; j < endIndex; j++)
			{
				WeatherBaseModule weatherBaseModule2 = AllWeatherModules.get_Item(j);
				if (!(weatherBaseModule2 == null))
				{
					weatherBaseModule2.UpdateVolume();
				}
			}
		}
	}

	public bool TryGetModule<T>(out T module) where T : WeatherBaseModule
	{
		if (_moduleTypeDict.TryGetValue(typeof(T), out var value))
		{
			if (value == null)
			{
				_moduleTypeDict.Remove(typeof(T));
				module = null;
				return false;
			}
			module = value as T;
			return true;
		}
		module = null;
		return false;
	}

	public static bool TryGetModuleByType<T>(out T module) where T : WeatherBaseModule
	{
		RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
		if (currentWeatherController != null)
		{
			return currentWeatherController.TryGetModule<T>(out module);
		}
		module = null;
		return false;
	}

	private void EnsureGlobalThemeName()
	{
		int num = AllThemeNames.IndexOf("Global");
		if (num > 0)
		{
			List<string> allThemeNames = AllThemeNames;
			int index = num;
			List<string> allThemeNames2 = AllThemeNames;
			string text = AllThemeNames.get_Item(0);
			string text2 = AllThemeNames.get_Item(num);
			string text3;
			allThemeNames.set_Item(index, text3 = text);
			allThemeNames2.set_Item(0, text3 = text2);
		}
		if (string.IsNullOrEmpty(curWeatherName))
		{
			string text4 = ((AllThemeNames.Count > 0) ? AllThemeNames.get_Item(0) : "Global");
			curWeatherName = text4;
		}
		else if (AllThemeNames.Count > 0 && !_allThemeNamesSet.Contains(curWeatherName))
		{
			string text5 = AllThemeNames.get_Item(0);
			curWeatherName = text5;
		}
	}

	public void AddModule(WeatherBaseModule module)
	{
		if (module.groupType != groupType)
		{
			Debug.LogWarning($"[WeatherModule] {module.name} ({module.groupType}) 的 groupType 与控制器 {gameObject.name} ({groupType}) 不一致，可能导致颜色/运动元素过滤行为静默出错。", module);
		}
		Type type = module.GetType();
		if (!_moduleTypeDict.TryAdd(type, module))
		{
			return;
		}
		int num = module.TryGetTheme(0, out var _);
		for (int i = 0; i < num; i++)
		{
			module.TryGetTheme(i, out var theme2);
			string themeName = theme2.themeName;
			if (themeName != "" && !_allThemeNamesSet.Contains(themeName))
			{
				AllThemeNames.Add(themeName);
				_allThemeNamesSet.Add(themeName);
			}
		}
		module.ResetTheme(curWeatherName);
		int index = AllWeatherModules.Count;
		for (int j = 0; j < AllWeatherModules.Count; j++)
		{
			if (AllWeatherModules.get_Item(j).Priority > module.Priority)
			{
				index = j;
				break;
			}
		}
		AllWeatherModules.Insert(index, module);
		module.OnRegisterComponents(this);
		ModuleUpdateBatchIndex = 0;
		RebuildThemeIdMap();
	}

	public void RemoveModule(WeatherBaseModule module)
	{
		if (!AllWeatherModules.Remove(module))
		{
			return;
		}
		_moduleTypeDict.Remove(module.GetType());
		AllThemeNames.Clear();
		_allThemeNamesSet.Clear();
		foreach (WeatherBaseModule allWeatherModule in AllWeatherModules)
		{
			int num = allWeatherModule.TryGetTheme(0, out var _);
			for (int i = 0; i < num; i++)
			{
				allWeatherModule.TryGetTheme(i, out var theme2);
				string themeName = theme2.themeName;
				if (themeName != "" && !_allThemeNamesSet.Contains(themeName))
				{
					AllThemeNames.Add(themeName);
					_allThemeNamesSet.Add(themeName);
				}
			}
		}
		EnsureGlobalThemeName();
		RebuildThemeIdMap();
	}

	public bool HasTheme(string themeName)
	{
		return _allThemeNamesSet.Contains(themeName);
	}

	public int GetThemeId(string themeName)
	{
		if (string.IsNullOrEmpty(themeName) || !_themeIdMap.TryGetValue(themeName, out var value))
		{
			return -1;
		}
		return value;
	}

	private void RebuildThemeIdMap()
	{
		_themeIdMap.Clear();
		for (int i = 0; i < AllThemeNames.Count; i++)
		{
			_themeIdMap.set_Item(AllThemeNames.get_Item(i), i + 1);
		}
		foreach (WeatherBaseModule allWeatherModule in AllWeatherModules)
		{
			allWeatherModule.CacheThemeIds(_themeIdMap);
		}
		_lastWeatherId = GetThemeId(lastWeatherName);
		_curWeatherId = GetThemeId(curWeatherName);
	}

	public static int GetCurrentThemeIndex(EWeatherGroup groupType, string themeName)
	{
		RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
		if (currentWeatherController != null)
		{
			return currentWeatherController.AllThemeNames.IndexOf(themeName);
		}
		return -1;
	}

	public void SetTime(float time, float timeTick = 1f)
	{
		timeOfDay = time;
		timeOfDaySec = time * 36f;
		timeTickCoeff = timeTick * 12f;
		Tick(Time.deltaTime);
		if (LightOutput._instance != null)
		{
			LightOutput._instance.OnEditorLightUpdate();
		}
	}

	public WeatherBaseModule GetWeatherModule<T>() where T : WeatherBaseModule
	{
		_moduleTypeDict.TryGetValue(typeof(T), out var value);
		return value;
	}

	public void RegisterVolumeComponent<T>(out T component) where T : VolumeComponent
	{
		if (_weatherVolume == null)
		{
			if (!gameObject.TryGetComponent<Volume>(out _weatherVolume))
			{
				_weatherVolume = gameObject.AddComponent<Volume>();
			}
			_weatherVolume.priority = 100f;
			_weatherVolume.enabled = StackTop;
		}
		if (!_weatherVolume.profile.TryGet<T>(out component))
		{
			component = _weatherVolume.profile.Add(typeof(T)) as T;
		}
	}

	public T AddModule<T>() where T : WeatherBaseModule
	{
		if (TryGetModule<T>(out var module))
		{
			int num = module.TryGetTheme(0, out var _);
			{
				foreach (string allThemeName in AllThemeNames)
				{
					bool flag = false;
					for (int i = 0; i < num; i++)
					{
						module.TryGetTheme(i, out var theme2);
						if (!(theme2.themeName != allThemeName))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						module.AddTheme(allThemeName);
					}
				}
				return module;
			}
		}
		GameObject gameObject = new GameObject(typeof(T).Name, typeof(T));
		gameObject.transform.parent = transform;
		module = gameObject.GetComponentAtIndex<T>(1);
		foreach (string allThemeName2 in AllThemeNames)
		{
			module.AddTheme(allThemeName2);
		}
		AddModule(module);
		return module;
	}

	public bool RemoveModule<T>() where T : WeatherBaseModule
	{
		if (!_moduleTypeDict.TryGetValue(typeof(T), out var value))
		{
			return false;
		}
		Object.DestroyImmediate(value.gameObject);
		return true;
	}
}
