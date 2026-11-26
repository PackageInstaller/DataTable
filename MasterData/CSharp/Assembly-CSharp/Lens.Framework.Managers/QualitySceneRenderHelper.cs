using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.FillAll;
using AzurEngine.Streaming.Utils;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Framework.Managers;

public class QualitySceneRenderHelper
{
	public static bool IsQualityRenderEnabled = true;

	public static RetileRuntimeConfig qualityPrefabRetileConfig;

	private DeviceGradingManager.EDeviceGrade m_QualityRenderLevel;

	private DeviceGradingManager.EDeviceGrade m_DstQualityRenderLevel;

	private SceneRenderRuntimeParams m_GlobalParams;

	private Dictionary<string, SceneRenderRuntimeParams> m_SceneOverridesParams;

	public DeviceGradingManager.EDeviceGrade DstQualityRenderLevel => m_DstQualityRenderLevel;

	public DeviceGradingManager.EDeviceGrade ActiveQualityRenderLevel => m_QualityRenderLevel;

	public void Init(string configPath, DeviceGradingManager.EDeviceGrade defaultGrade)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<QSceneRenderConfigTable>(configPath, EAssetOperationModule.None);
		QSceneRenderConfigTable asset = assetOperation.GetAsset<QSceneRenderConfigTable>();
		if (asset == null)
		{
			MJLog.LogError("DeviceGrading: Can not find SceneRenderConfigTable!", ELogModule.GameSetting);
			return;
		}
		QPlatformSceneRenderConfig platformConfig;
		if (RuntimeConfigurationManager.IsCloudGame)
		{
			platformConfig = asset.CloudConfig;
		}
		else
		{
			platformConfig = (AppConfigManager.IsMobilePlatform ? asset.MobileConfig : asset.StandardConfig);
		}
		UpdateConfig(platformConfig);
		assetOperation.Dispose();
		m_QualityRenderLevel = defaultGrade;
		m_DstQualityRenderLevel = defaultGrade;
	}

	private void UpdateConfig(QPlatformSceneRenderConfig platformConfig)
	{
		m_GlobalParams = new SceneRenderRuntimeParams(platformConfig.GlobalConfig);
		m_SceneOverridesParams = new Dictionary<string, SceneRenderRuntimeParams>();
		foreach (QSceneRenderConfig sceneOverride in platformConfig.SceneOverrides)
		{
			m_SceneOverridesParams.set_Item(sceneOverride.SceneName.ToLower(), new SceneRenderRuntimeParams(sceneOverride));
		}
	}

	public void SetQualityLevel(string value)
	{
		int result;
		if (string.IsNullOrEmpty(value))
		{
			MJLog.LogError("[QualitySceneRenderHelper]SetQualityLevel Error: value is null.", ELogModule.GameSetting);
		}
		else if (!int.TryParse(value, out result))
		{
			MJLog.LogError("[QualitySceneRenderHelper]SetQualityLevel Error: {0} is not a number.", value, ELogModule.GameSetting);
		}
		else
		{
			SetQualityLevel(result);
		}
	}

	public void SetQualityLevel(int grade)
	{
		if (grade < 1 || grade > 4)
		{
			MJLog.LogError("[QualitySceneRenderHelper]SetQualityLevel Error: Invalid image quality: {0}", grade, ELogModule.GameSetting);
		}
		else
		{
			m_DstQualityRenderLevel = (DeviceGradingManager.EDeviceGrade)grade;
		}
	}

	public void ApplyQualityRenderParams(string sceneName)
	{
		if (IsQualityRenderEnabled)
		{
			m_QualityRenderLevel = m_DstQualityRenderLevel;
			ApplyHLodParams(sceneName);
			ApplyPrefabRetileParams(sceneName);
		}
	}

	public bool RefreshQualityRender(string sceneName)
	{
		if (!IsQualityRenderEnabled)
		{
			return false;
		}
		if (m_QualityRenderLevel == m_DstQualityRenderLevel)
		{
			return false;
		}
		m_QualityRenderLevel = m_DstQualityRenderLevel;
		ApplyQualityRenderParams(sceneName);
		AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().ForceRefreshStreamingState();
		if (IsRetileParamsAvailable(sceneName))
		{
			BrgDataMgr.Get().RetileType = RetileType.Setting;
			AzurEngine.Streaming.BRG.Singleton<BrgManager>.Get().ReloadData();
		}
		ApplyPrefabRetileParams(sceneName);
		Lens.Framework.Core.Singleton<WorldSceneManager>.Instance.RefreshPrefabRetile();
		return true;
	}

	public bool IsRetileParamsAvailable(string sceneName)
	{
		if (!IsQualityRenderEnabled)
		{
			return false;
		}
		if (m_SceneOverridesParams.TryGetValue(sceneName.ToLower(), out var value) && value.EnableRetileParams)
		{
			return true;
		}
		return m_GlobalParams.EnableRetileParams;
	}

	public bool ApplyQualityRetileParams(string sceneName)
	{
		if (!IsQualityRenderEnabled)
		{
			return false;
		}
		DeviceGradingManager.EDeviceGrade qualityRenderLevel = m_QualityRenderLevel;
		List<QRetileRuntimeParam> retileRenderParams = GetRetileRenderParams(qualityRenderLevel, sceneName);
		if (retileRenderParams == null)
		{
			MJLog.LogError("RetileParam not found, scene: {0}, quality: {1}", sceneName, qualityRenderLevel, ELogModule.GameSetting);
			return false;
		}
		RetileRuntimeConfig retileRuntimeConfig = new RetileRuntimeConfig("Retile");
		retileRuntimeConfig.UpdateData(retileRenderParams);
		retileRuntimeConfig.RestRecord();
		List<SceneLevels.LevelBaseInfo> levelBaseInfos = BrgDataMgr.Get().sceneLevels.levelBaseInfos;
		for (int i = 0; i < levelBaseInfos.Count; i++)
		{
			string levelName = levelBaseInfos.get_Item(i).levelName;
			if (retileRuntimeConfig.TryGetValue(levelName, out var retileRange))
			{
				BrgDataMgr.Get().SetLevelCombineCount(i, retileRange);
			}
		}
		retileRuntimeConfig.StopRecord();
		return true;
	}

	private List<QRetileRuntimeParam> GetRetileRenderParams(DeviceGradingManager.EDeviceGrade level, string sceneName)
	{
		if (!m_SceneOverridesParams.TryGetValue(sceneName.ToLower(), out var value) || !value.EnableRetileParams)
		{
			value = m_GlobalParams;
		}
		if (!value.EnableRetileParams)
		{
			return null;
		}
		if (!value.RetileParamMaps.TryGetValue((int)level, out var value2))
		{
			return null;
		}
		return value2;
	}

	private void ApplyPrefabRetileParams(string sceneName)
	{
		if (!IsQualityRenderEnabled)
		{
			qualityPrefabRetileConfig?.Dispose();
			qualityPrefabRetileConfig = null;
			return;
		}
		DeviceGradingManager.EDeviceGrade qualityRenderLevel = m_QualityRenderLevel;
		List<QRetileRuntimeParam> prefabRetileRenderParams = GetPrefabRetileRenderParams(qualityRenderLevel, sceneName);
		if (prefabRetileRenderParams == null)
		{
			qualityPrefabRetileConfig?.Dispose();
			qualityPrefabRetileConfig = null;
			return;
		}
		if (qualityPrefabRetileConfig == null)
		{
			qualityPrefabRetileConfig = new RetileRuntimeConfig("Prefab Retile");
		}
		qualityPrefabRetileConfig.UpdateData(prefabRetileRenderParams);
	}

	private List<QRetileRuntimeParam> GetPrefabRetileRenderParams(DeviceGradingManager.EDeviceGrade level, string sceneName)
	{
		if (!m_SceneOverridesParams.TryGetValue(sceneName.ToLower(), out var value) || !value.EnablePrefabRetileParams)
		{
			value = m_GlobalParams;
		}
		if (!value.EnablePrefabRetileParams)
		{
			return null;
		}
		if (!value.PrefabRetileParamMaps.TryGetValue((int)level, out var value2))
		{
			return null;
		}
		return value2;
	}

	private bool ApplyHLodParams(string sceneName)
	{
		DeviceGradingManager.EDeviceGrade qualityRenderLevel = m_QualityRenderLevel;
		QHLODRuntimeParam hLodRenderParams = GetHLodRenderParams(qualityRenderLevel, sceneName);
		if (hLodRenderParams == null)
		{
			MJLog.LogError("HLodParam not found, scene: {0}, quality: {1}", sceneName, qualityRenderLevel, ELogModule.GameSetting);
			return false;
		}
		LoaderConfigs.BrgHlod1Range = new Vector2(hLodRenderParams.HLod1_X, hLodRenderParams.HLod1_Y);
		LoaderConfigs.BrgHlod0Dist = hLodRenderParams.HLod0_X;
		return true;
	}

	private QHLODRuntimeParam GetHLodRenderParams(DeviceGradingManager.EDeviceGrade level, string sceneName)
	{
		bool flag = false;
		QHLODRuntimeParam result = null;
		if (m_SceneOverridesParams.TryGetValue(sceneName.ToLower(), out var value) && value.EnableHLodParams)
		{
			flag = true;
		}
		if (!flag)
		{
			value = m_GlobalParams;
		}
		if (value.HLodParamMaps.TryGetValue((int)level, out var value2))
		{
			result = value2;
		}
		return result;
	}
}
