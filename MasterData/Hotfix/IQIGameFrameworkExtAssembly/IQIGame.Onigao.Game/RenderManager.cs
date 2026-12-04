using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Onigao.Game;

public class RenderManager : FrameMonoModule
{
	[Serializable]
	public struct LODPrefs
	{
		public GameRender.LODLevel level;

		public LODSetting setting;
	}

	private const float DynamicFrameRateUpdateInterval = 120f;

	private const int DynamicFrameRateMax = 60;

	private const int DynamicFrameRateStutterSampleCount = 4;

	private const float DynamicFrameRateStutterDropRatio = 0.6f;

	private const float DynamicFrameRateDebugReachableRatio = 0.9f;

	private readonly Dictionary<string, Shader> _shaderDic = new Dictionary<string, Shader>();

	private readonly float[] recentDynamicFrameRates = new float[4];

	private ResLoader _resloader;

	private float dynamicFrameRateUpdateTime;

	private float dynamicFrameRateSampleTotal;

	private float lastValidDynamicFrameRate;

	private int dynamicFrameRateSampleCount;

	private int recentDynamicFrameRateCount;

	private int recentDynamicFrameRateIndex;

	[SerializeField]
	private List<LODPrefs> LODSettings = new List<LODPrefs>();

	[SerializeField]
	private List<LODPrefs> BattleLODSettings = new List<LODPrefs>();

	[SerializeField]
	private GameRender.LODLevel usingLODLevel = GameRender.LODLevel.High;

	[SerializeField]
	private bool highestInEditor = true;

	private bool isInBattle;

	private bool dynamicFrameRateEnabled;

	private bool isFirstLaunch;

	private GameRender.LODLevel defaultLODLevel;

	private static readonly Dictionary<GameRender.LODLevel, string> PipelineAssetPaths = new Dictionary<GameRender.LODLevel, string>
	{
		{
			GameRender.LODLevel.Low,
			"Res/22_Render/URP/0URP-Pipeline-Low.asset"
		},
		{
			GameRender.LODLevel.Medium,
			"Res/22_Render/URP/1URP-Pipeline-Medium.asset"
		},
		{
			GameRender.LODLevel.High,
			"Res/22_Render/URP/2URP-Pipeline-High.asset"
		},
		{
			GameRender.LODLevel.PC,
			"Res/22_Render/URP/3URP-Pipeline-PC.asset"
		}
	};

	private const string DeviceModelOverridesPath = "Res/22_Render/URP/DeviceModelOverrides.asset";

	private const string PreLoadShaderVariantsPath = "Res/15_Shader/PreLoadShaderVariants-{0}.shadervariants";

	private const string SmartThermalPreferenceKey = "Game_SmartThermalEnabled";

	private bool _thermalWasEnabled;

	public float AverageFrameRate { get; private set; }

	public bool SmartThermalPreferred => PlayerPrefs.GetInt("Game_SmartThermalEnabled", 0) == 1;

	public bool SmartThermalEnabled => GameRenderThermal.Instance.Enabled;

	public string SmartThermalStatus => GameRenderThermal.Instance.Status;

	private RenderManager()
	{
	}

	public async UniTask InitRenderManager()
	{
		if (_resloader == null)
		{
			_resloader = ResLoader.Create();
		}
		await ApplyDeviceModelOverrides();
		await LoadShaderBundle("thirdparty/iqirender/shader.ab");
		await LoadShaderBundle("Res/15_Shader.ab");
		await PresetHotUpdatePipelines();
		if (!Application.isEditor)
		{
			ShaderWarmUp();
		}
		RestoreSmartThermalPreference();
	}

	private async UniTask ApplyDeviceModelOverrides()
	{
		DeviceModelOverrideConfig deviceModelOverrideConfig = await _resloader.LoadABAssetAwait<DeviceModelOverrideConfig>("Res/22_Render/URP/DeviceModelOverrides.asset");
		if (deviceModelOverrideConfig == null)
		{
			LogGame.LogError("[RenderManager]ApplyDeviceModelOverrides failed, asset is null: Res/22_Render/URP/DeviceModelOverrides.asset");
			return;
		}
		DeviceQualityGrader.SetModelOverrides(deviceModelOverrideConfig.ToDictionary());
		if (isFirstLaunch)
		{
			GameRender.LODLevel lODLevel = DeviceQualityGrader.Evaluate(defaultLODLevel);
			if (lODLevel != usingLODLevel)
			{
				SetLODLevel(lODLevel);
			}
		}
	}

	public async UniTask PresetHotUpdatePipelines()
	{
		int originalLevel = QualitySettings.GetQualityLevel();
		RenderPipelineAsset currentLevelPipeline = null;
		foreach (KeyValuePair<GameRender.LODLevel, string> kv in PipelineAssetPaths)
		{
			int qualityIndex = (int)kv.Key;
			RenderPipelineAsset renderPipelineAsset = await _resloader.LoadABAssetAwait<RenderPipelineAsset>(kv.Value);
			if (renderPipelineAsset == null)
			{
				LogGame.LogError("[RenderManager]PresetHotUpdatePipelines failed, asset is null: " + kv.Value);
				continue;
			}
			QualitySettings.SetQualityLevel(qualityIndex, applyExpensiveChanges: false);
			QualitySettings.renderPipeline = renderPipelineAsset;
			if (qualityIndex == originalLevel)
			{
				currentLevelPipeline = renderPipelineAsset;
			}
		}
		QualitySettings.SetQualityLevel(originalLevel, applyExpensiveChanges: false);
		if (currentLevelPipeline != null)
		{
			GraphicsSettings.renderPipelineAsset = currentLevelPipeline;
		}
	}

	public GameRender.LODLevel GetCurrentLODLevel()
	{
		return GameRenderLOD.Instance.Quality;
	}

	public bool SetSmartThermalPreference(bool enabled)
	{
		if (!SetSmartThermalEnabled(enabled))
		{
			return false;
		}
		PlayerPrefs.SetInt("Game_SmartThermalEnabled", enabled ? 1 : 0);
		PlayerPrefs.Save();
		return true;
	}

	private void RestoreSmartThermalPreference()
	{
		if (SmartThermalPreferred)
		{
			SetSmartThermalEnabled(enabled: true);
		}
	}

	public bool SetSmartThermalEnabled(bool enabled)
	{
		return GameRenderThermal.Instance.SetEnabled(enabled);
	}

	public void SetLODLevel(int level)
	{
		SetLODLevel((GameRender.LODLevel)level);
	}

	public void SetLODLevel(GameRender.LODLevel level)
	{
		bool flag = GameRenderThermal.Instance.Enabled;
		GameRenderThermal.Instance.SetEnabled(value: false);
		usingLODLevel = level;
		SetUsingLODSetting();
		if (flag && GameRenderThermal.Instance.SetEnabled(value: true))
		{
			GameRenderThermal.Instance.ProtectPlayerQuality();
		}
	}

	private void SetUsingLODSetting()
	{
		GameRenderThermal.Instance.PrepareForRenderSettingsChange();
		List<LODPrefs> list = (isInBattle ? BattleLODSettings : LODSettings);
		LODSetting lODSetting = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).level == usingLODLevel)
			{
				lODSetting = list.get_Item(i).setting;
				break;
			}
		}
		if (lODSetting != null)
		{
			GameRenderLOD.Instance.SetLODSetting(usingLODLevel, lODSetting);
		}
	}

	public async UniTask LoadShaderBundle(string abName)
	{
		AssetBundle assetBundle = _resloader.LoadAssetBundle(abName);
		if (assetBundle == null)
		{
			if (true)
			{
				LogGame.LogError("[RenderManager]LoadShaderBundle failed!");
			}
			return;
		}
		AssetBundleRequest loadRequest = assetBundle.LoadAllAssetsAsync<Shader>();
		await loadRequest;
		UnityEngine.Object[] allAssets = loadRequest.allAssets;
		if (allAssets == null)
		{
			return;
		}
		UnityEngine.Object[] array = allAssets;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] is Shader shader)
			{
				_shaderDic.Add(shader.name, shader);
			}
		}
	}

	public void ShaderWarmUp()
	{
		LogGame.LogWarning("Start ShaderVariantCollection WarmUp");
		string text = $"Res/15_Shader/PreLoadShaderVariants-{FilePathHelper.GetResPlatformName()}.shadervariants";
		ShaderVariantCollection shaderVariantCollection = _resloader.LoadABAsset<ShaderVariantCollection>(text);
		if (shaderVariantCollection == null)
		{
			LogGame.LogError("ShaderWarmUp LoadAsset " + text + " error");
			return;
		}
		shaderVariantCollection.WarmUp();
		LogGame.LogWarning("End ShaderVariantCollection WarmUp");
	}

	public Shader GetShader(string name)
	{
		if (_shaderDic.TryGetValue(name, out var value))
		{
			return value;
		}
		LogGame.LogWarning("[RenderManager]GetShader failed! shader name:" + name);
		return null;
	}

	protected override void OnInit()
	{
		int? savedLODLevel = GameRenderLOD.Instance.GetSavedLODLevel();
		defaultLODLevel = usingLODLevel;
		isFirstLaunch = !savedLODLevel.HasValue;
		usingLODLevel = (savedLODLevel.HasValue ? ((GameRender.LODLevel)savedLODLevel.Value) : DeviceQualityGrader.Evaluate(usingLODLevel));
		SetUsingLODSetting();
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
		FrameworkEntry.MonoDriver.lateUpdateEvent -= OnLateUpdate;
		FrameworkEntry.MonoDriver.lateUpdateEvent += OnLateUpdate;
		CharacterToneManager.Instance.SetRuntimeDriven(runtimeDriven: true);
		FrameworkEntry.MonoDriver.onApplicationPauseEvent -= GameRenderThermal.Instance.SetPaused;
		FrameworkEntry.MonoDriver.onApplicationPauseEvent += GameRenderThermal.Instance.SetPaused;
		SetDynamicFrameRateEnabled(enabled: true);
	}

	protected override void OnEnterGame()
	{
	}

	protected override void OnShutdown()
	{
		CharacterToneManager.Instance.SetRuntimeDriven(runtimeDriven: false);
		FrameworkEntry.MonoDriver.lateUpdateEvent -= OnLateUpdate;
		GameRenderThermal.Instance.SetEnabled(value: false);
		GameRenderThermal.Instance.EndIndependentContext();
		GameRenderThermal.Instance.SetPaused(paused: false);
		isInBattle = false;
		FrameworkEntry.MonoDriver.onApplicationPauseEvent -= GameRenderThermal.Instance.SetPaused;
		SetDynamicFrameRateEnabled(enabled: false);
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
	}

	public void OnEnterBattle()
	{
		if (!isInBattle)
		{
			GameRenderThermal.Instance.BeginIndependentContext();
			isInBattle = true;
			SetUsingLODSetting();
		}
	}

	public void OnExitBattle()
	{
		if (isInBattle)
		{
			isInBattle = false;
			SetUsingLODSetting();
			GameRenderThermal.Instance.EndIndependentContext();
		}
	}

	private void OnLateUpdate()
	{
		CharacterToneManager.Instance.Update();
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		GameRender.Instance.Update(deltaTime, unscaledDeltaTime);
		bool isControlling = GameRenderThermal.Instance.IsControlling;
		if (_thermalWasEnabled != isControlling)
		{
			_thermalWasEnabled = isControlling;
			ResetDynamicFrameRate();
		}
		if (dynamicFrameRateEnabled && !isControlling)
		{
			UpdateDynamicFrameRate(unscaledDeltaTime);
		}
	}

	public void SetDynamicFrameRateEnabled(bool enabled)
	{
		if (usingLODLevel != GameRender.LODLevel.PC)
		{
			if (dynamicFrameRateEnabled == enabled)
			{
				ResetDynamicFrameRate();
				return;
			}
			dynamicFrameRateEnabled = enabled;
			ResetDynamicFrameRate();
		}
	}

	private void UpdateDynamicFrameRate(float unscaledDeltaTime)
	{
		if (unscaledDeltaTime <= 0f)
		{
			return;
		}
		float currentFrameRate = 1f / unscaledDeltaTime;
		float validDynamicFrameRate = GetValidDynamicFrameRate(currentFrameRate);
		RecordRecentDynamicFrameRate(validDynamicFrameRate);
		dynamicFrameRateUpdateTime += unscaledDeltaTime;
		dynamicFrameRateSampleTotal += validDynamicFrameRate;
		dynamicFrameRateSampleCount++;
		if (!(dynamicFrameRateUpdateTime < 120f))
		{
			AverageFrameRate = dynamicFrameRateSampleTotal / (float)dynamicFrameRateSampleCount;
			int num = Application.targetFrameRate;
			if (num <= 0)
			{
				num = 60;
			}
			GameRenderLOD.LockFrame(GameRenderLOD.Instance.CalculateDynamicFrameRate(num, AverageFrameRate));
			ResetDynamicFrameRateSample();
			ResetRecentDynamicFrameRate();
		}
	}

	public void ResetDynamicFrameRate()
	{
		AverageFrameRate = 0f;
		ResetDynamicFrameRateSample();
		ResetRecentDynamicFrameRate();
	}

	private void ResetDynamicFrameRateSample()
	{
		dynamicFrameRateUpdateTime = 0f;
		dynamicFrameRateSampleTotal = 0f;
		dynamicFrameRateSampleCount = 0;
	}

	private float GetValidDynamicFrameRate(float currentFrameRate)
	{
		if (recentDynamicFrameRateCount <= 0)
		{
			lastValidDynamicFrameRate = currentFrameRate;
			return currentFrameRate;
		}
		float recentAverageDynamicFrameRate = GetRecentAverageDynamicFrameRate();
		if (currentFrameRate < recentAverageDynamicFrameRate * 0.6f)
		{
			return lastValidDynamicFrameRate;
		}
		lastValidDynamicFrameRate = currentFrameRate;
		return currentFrameRate;
	}

	private float GetRecentAverageDynamicFrameRate()
	{
		float num = 0f;
		for (int i = 0; i < recentDynamicFrameRateCount; i++)
		{
			num += recentDynamicFrameRates[i];
		}
		return num / (float)recentDynamicFrameRateCount;
	}

	private void RecordRecentDynamicFrameRate(float frameRate)
	{
		recentDynamicFrameRates[recentDynamicFrameRateIndex] = frameRate;
		recentDynamicFrameRateIndex = (recentDynamicFrameRateIndex + 1) % 4;
		if (recentDynamicFrameRateCount < 4)
		{
			recentDynamicFrameRateCount++;
		}
	}

	private void ResetRecentDynamicFrameRate()
	{
		lastValidDynamicFrameRate = 0f;
		recentDynamicFrameRateCount = 0;
		recentDynamicFrameRateIndex = 0;
	}
}
