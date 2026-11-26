using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Events;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene.Retile;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class TileGridVisibilityProvider : IPrefabVisibilityProvider, IDisposable
{
	private PrefabTileGridContainer m_container;

	private AssetHandle m_configHandle;

	private List<PrefabInfo> m_prefabInfoList;

	private List<string> m_prefabNames;

	private string m_settingsPrefabPath;

	private int m_configVersion;

	private Dictionary<string, int> m_levelNameToIndex;

	public PrefabTileGridContainer Container => m_container;

	public List<PrefabInfo> PrefabInfoList => m_prefabInfoList;

	public List<string> PrefabNames => m_prefabNames;

	public string SettingsPrefabPath => m_settingsPrefabPath;

	public int ConfigVersion => m_configVersion;

	public bool IsDirty => m_container.dynamicVisibleDirty;

	public TileGridVisibilityProvider(PrefabTileGridContainer container)
	{
		m_container = container;
	}

	public void LoadConfig(string sceneName, string platform)
	{
		m_levelNameToIndex = null;
		string streamingConfigDir = PrefabStreaming.GetStreamingConfigDir(sceneName, platform);
		string location = streamingConfigDir + "/PrefabStreamingConfig.asset";
		if (!AzurAssets.CheckLocationValid(location))
		{
			return;
		}
		m_configHandle = AzurAssets.LoadAssetSync<PrefabStreamingConfig>(location);
		if (m_configHandle.Status == EOperationStatus.Succeed)
		{
			PrefabStreamingConfig assetObject = m_configHandle.GetAssetObject<PrefabStreamingConfig>();
			m_configVersion = assetObject.version;
			m_prefabInfoList = assetObject.prefabInfos;
			m_prefabNames = assetObject.prefabNames;
			m_settingsPrefabPath = assetObject.settingsPrefab;
			m_container.RegisterPrefabInfos(m_prefabInfoList);
			string text = streamingConfigDir + "/PrefabStreamingData.bytes";
			AssetOperation assetOperation = (AzurAssets.CheckLocationValid(text) ? AssetManager.Instance.LoadAssetSync<TextAsset>(text, EAssetOperationModule.Scene) : default(AssetOperation));
			if (assetOperation.IsValid)
			{
				m_container.Deserialize(assetOperation.GetAsset<TextAsset>().bytes);
			}
			assetOperation.Dispose();
			RetileByGlobalConfig();
			EngineEventManager.AddListener<EngineEvents.EnableHomeLevel>(OnEnableHomeLevel);
		}
	}

	public void Update(Vector3 cameraPos)
	{
		if (m_container != null && m_container.prefabLevelInfos != null)
		{
			m_container.UpdateDynamicVisibleDirty(cameraPos);
		}
	}

	public HashSet<int> GetDynamicVisiblePrefabs()
	{
		return m_container.GetDynamicVisiblePrefabs();
	}

	public List<int> GetStablePrefabIndices()
	{
		return m_container.GetStablePrefabIndices();
	}

	public void Clear()
	{
		m_configHandle?.Release();
		m_configHandle = null;
		m_container?.Clear();
		m_prefabInfoList = null;
		m_prefabNames = null;
		m_settingsPrefabPath = null;
		m_configVersion = 0;
		m_levelNameToIndex = null;
		EngineEventManager.RemoveListener<EngineEvents.EnableHomeLevel>(OnEnableHomeLevel);
	}

	public void Dispose()
	{
		Clear();
	}

	public void ScheduleLevelRetile(int levelIndex, int tileSize, int loadRange)
	{
		m_container.ScheduleLevelRetile(levelIndex, tileSize, loadRange);
	}

	public void ExecutePendingRetiles()
	{
		m_container.ExecutePendingRetiles(m_prefabInfoList);
	}

	public void RetileAllLevel(float tileSizeRatio, int loadRangeBias)
	{
		List<PrefabTileGridContainer.PrefabLevelInfo> prefabLevelInfos = m_container.prefabLevelInfos;
		for (int i = 0; i < prefabLevelInfos.Count; i++)
		{
			PrefabTileGridContainer.PrefabLevelInfo prefabLevelInfo = prefabLevelInfos.get_Item(i);
			int tileSize = (int)Math.Max((float)prefabLevelInfo.levelTileSize * tileSizeRatio, 0f);
			int loadRange = Math.Max(prefabLevelInfo.loadingRange + loadRangeBias, 0);
			ScheduleLevelRetile(i, tileSize, loadRange);
		}
		ExecutePendingRetiles();
	}

	public void FillEmptyConfig(RetileConfigs config)
	{
		if (config.Prefab == null)
		{
			config.Prefab = new MultiRetileConfig
			{
				Name = "Prefab"
			};
		}
		List<PrefabTileGridContainer.PrefabLevelInfo> prefabLevelInfos = m_container.prefabLevelInfos;
		if (prefabLevelInfos != null && prefabLevelInfos.Count > 0)
		{
			int count = prefabLevelInfos.Count;
			config.Prefab.Layers = new List<uint>(count);
			config.Prefab.Overrides = new List<CommonRetileConfig>(count);
			for (int i = 0; i < count; i++)
			{
				config.Prefab.Layers.Add((uint)i);
				CommonRetileConfig commonRetileConfig = new CommonRetileConfig
				{
					Name = prefabLevelInfos.get_Item(i).levelName
				};
				commonRetileConfig.TileSize = prefabLevelInfos.get_Item(i).levelTileSize;
				commonRetileConfig.LoadRange = prefabLevelInfos.get_Item(i).loadingRange;
				config.Prefab.Overrides.Add(commonRetileConfig);
			}
		}
	}

	public void SetLevelVisible(int levelIndex, bool visible)
	{
		m_container.SetLevelVisible(levelIndex, visible);
	}

	public bool SetLevelVisible(string levelName, bool visible)
	{
		if (string.IsNullOrEmpty(levelName))
		{
			return false;
		}
		if (m_levelNameToIndex == null)
		{
			m_levelNameToIndex = new Dictionary<string, int>(StringComparer.Ordinal);
			List<PrefabTileGridContainer.PrefabLevelInfo> prefabLevelInfos = m_container.prefabLevelInfos;
			for (int i = 0; i < prefabLevelInfos.Count; i++)
			{
				string levelName2 = prefabLevelInfos.get_Item(i).levelName;
				if (!string.IsNullOrEmpty(levelName2))
				{
					m_levelNameToIndex.TryAdd(levelName2, i);
				}
			}
		}
		if (!m_levelNameToIndex.TryGetValue(levelName, out var value))
		{
			return false;
		}
		SetLevelVisible(value, visible);
		return true;
	}

	public void RetileByGlobalConfig()
	{
		List<PrefabTileGridContainer.PrefabLevelInfo> prefabLevelInfos = m_container.prefabLevelInfos;
		if (prefabLevelInfos != null && prefabLevelInfos.Count > 0 && !TryApplyGlobalConfig(prefabLevelInfos))
		{
			ApplyQualityPrefabRetileParams(prefabLevelInfos);
		}
	}

	private void OnEnableHomeLevel(EngineEvents.EnableHomeLevel obj)
	{
		if (obj.landscape)
		{
			m_container.ShowHomeTreeLevel(obj.lv, obj.enable);
		}
		else
		{
			m_container.ShowHomeLevel(obj.lv, obj.enable);
		}
	}

	private bool TryApplyGlobalConfig(IReadOnlyList<PrefabTileGridContainer.PrefabLevelInfo> levelInfos)
	{
		RetileConfigs config = RetileGlobalConfig.Config;
		if (config == null || config.Prefab == null || !config.Prefab.IsValid)
		{
			return false;
		}
		for (int i = 0; i < levelInfos.Count; i++)
		{
			CommonRetileConfig config2 = config.Prefab.GetConfig((uint)i);
			if (config2.IsValid)
			{
				ScheduleLevelRetile(i, config2.TileSize, config2.LoadRange);
			}
		}
		ExecutePendingRetiles();
		return true;
	}

	private bool ApplyQualityPrefabRetileParams(IReadOnlyList<PrefabTileGridContainer.PrefabLevelInfo> levelInfos)
	{
		RetileRuntimeConfig qualityPrefabRetileConfig = QualitySceneRenderHelper.qualityPrefabRetileConfig;
		if (qualityPrefabRetileConfig == null)
		{
			return false;
		}
		qualityPrefabRetileConfig.RestRecord();
		for (int i = 0; i < levelInfos.Count; i++)
		{
			PrefabTileGridContainer.PrefabLevelInfo prefabLevelInfo = levelInfos.get_Item(i);
			if (qualityPrefabRetileConfig.TryGetValue(levelInfos.get_Item(i).levelName, out var retileRange))
			{
				ScheduleLevelRetile(i, prefabLevelInfo.levelTileSize, retileRange);
			}
		}
		qualityPrefabRetileConfig.StopRecord();
		ExecutePendingRetiles();
		return true;
	}
}
