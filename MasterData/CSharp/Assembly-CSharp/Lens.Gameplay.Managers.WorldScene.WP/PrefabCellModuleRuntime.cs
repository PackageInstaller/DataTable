using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine;
using WorldPartition;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.WP;

public class PrefabCellModuleRuntime : ICellModuleRuntime, IPrefabVisibilityProvider, IDisposable
{
	private PrefabStreamingConfig m_config;

	private AssetHandle m_configHandle;

	private PrefabCellData m_prefabCellData = new PrefabCellData();

	private bool m_hasValidConfig;

	private HashSet<int> m_activatedCells = new HashSet<int>();

	private Dictionary<int, int> m_prefabRefCounts = new Dictionary<int, int>();

	private HashSet<int> m_visiblePrefabs = new HashSet<int>();

	private List<int> m_stablePrefabIndices = new List<int>();

	private bool m_dirty = true;

	public List<PrefabInfo> PrefabInfoList => m_config?.prefabInfos;

	public List<string> PrefabNames => m_config?.prefabNames;

	public string SettingsPrefabPath => null;

	public int ConfigVersion => m_config?.version ?? 0;

	public bool IsDirty => m_dirty;

	public bool HasValidConfig => m_hasValidConfig;

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		if (m_activatedCells.Contains(cellIndex))
		{
			return CellStatus.Activated;
		}
		if (m_prefabCellData.CellPrefabIndexList == null || !m_prefabCellData.CellPrefabIndexList.ContainsKey(cellIndex))
		{
			return CellStatus.NoData;
		}
		return CellStatus.Unloaded;
	}

	public void SetCellState(int cellIndex, CellStatus targetState)
	{
		if (targetState == CellStatus.Activated || targetState == CellStatus.Loaded)
		{
			if (m_activatedCells.Add(cellIndex))
			{
				AddCellPrefabs(cellIndex);
				m_dirty = true;
			}
		}
		else if (m_activatedCells.Remove(cellIndex))
		{
			RemoveCellPrefabs(cellIndex);
			m_dirty = true;
		}
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		return default;
	}

	public void LoadConfig(string sceneName, string platform)
	{
		string streamingConfigDir = GetStreamingConfigDir(sceneName, platform);
		string location = streamingConfigDir + "/PrefabWPConfig.asset";
		if (!AzurAssets.CheckLocationValid(location))
		{
			return;
		}
		m_configHandle = AzurAssets.LoadAssetSync<PrefabStreamingConfig>(location);
		if (m_configHandle.Status == EOperationStatus.Succeed)
		{
			m_config = m_configHandle.GetAssetObject<PrefabStreamingConfig>();
			m_hasValidConfig = true;
			string text = streamingConfigDir + "/PrefabWPCells.bytes";
			AssetOperation assetOperation = (AzurAssets.CheckLocationValid(text) ? AssetManager.Instance.LoadAssetSync<TextAsset>(text, EAssetOperationModule.Scene) : default(AssetOperation));
			if (assetOperation.IsValid)
			{
				m_prefabCellData.Deserialize(assetOperation.GetAsset<TextAsset>().bytes);
			}
			assetOperation.Dispose();
		}
	}

	public void Update(Vector3 cameraPos)
	{
	}

	public HashSet<int> GetDynamicVisiblePrefabs()
	{
		m_dirty = false;
		return m_visiblePrefabs;
	}

	public List<int> GetStablePrefabIndices()
	{
		return m_stablePrefabIndices;
	}

	public void Clear()
	{
		m_configHandle?.Release();
		m_configHandle = null;
		m_hasValidConfig = false;
		m_activatedCells.Clear();
		m_prefabRefCounts.Clear();
		m_visiblePrefabs.Clear();
		m_stablePrefabIndices.Clear();
		m_dirty = true;
	}

	public void Dispose()
	{
		Clear();
	}

	public static string GetStreamingConfigDir(string _sceneName, string platformName)
	{
		return WorldPartitionConstants.GetSceneFolder(_sceneName, platformName) + "Prefab";
	}

	private void AddCellPrefabs(int cellIndex)
	{
		if (!m_prefabCellData.CellPrefabIndexList.TryGetValue(cellIndex, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			m_prefabRefCounts.TryGetValue(item, out var value2);
			m_prefabRefCounts.set_Item(item, value2 + 1);
			if (value2 == 0)
			{
				m_visiblePrefabs.Add(item);
			}
		}
	}

	private void RemoveCellPrefabs(int cellIndex)
	{
		if (!m_prefabCellData.CellPrefabIndexList.TryGetValue(cellIndex, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			int num = m_prefabRefCounts.get_Item(item) - 1;
			if (num <= 0)
			{
				m_prefabRefCounts.Remove(item);
				m_visiblePrefabs.Remove(item);
			}
			else
			{
				m_prefabRefCounts.set_Item(item, num);
			}
		}
	}
}
