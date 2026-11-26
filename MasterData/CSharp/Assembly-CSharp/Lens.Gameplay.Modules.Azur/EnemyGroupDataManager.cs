using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cysharp.Text;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupDataManager
{
	public List<EnemyDisplaySlot> m_DefaultList;

	private bool m_IsLaunchingLoading;

	private Dictionary<int, List<EnemyDisplaySlot>> m_EnemyGroupSlots;

	private Dictionary<int, List<int>> m_EnemyGroupRandomPropertySkills;

	private int m_CurrentMapId = -1;

	private int m_WorldLoadingCount;

	private Dictionary<string, List<EnemyDisplaySlot>> m_PlayableEnemyGroupSlots;

	private bool m_PlayableDataLoaded;

	private int m_PlayableLoadingCount;

	private Dictionary<int, List<EnemyDisplaySlot>> m_TaskEnemyGroupSlots;

	private bool m_TaskDataLoaded;

	private int m_TaskLoadingCount;

	private Action<AssetOperation> m_OnEnemyDisplaySlotsConfigLoaded;

	private Action<AssetOperation> m_OnPlayableEnemyDisplaySlotsConfigLoaded;

	private Action<AssetOperation> m_OnTaskEnemyDisplaySlotsConfigLoaded;

	private List<AssetOperation> m_AssetOps;

	private float m_LoadingOverTime = 30f;

	private float m_LoadingTimer;

	private int m_KeyStartIndex;

	public void Init()
	{
		m_DefaultList = new List<EnemyDisplaySlot>(1);
		m_DefaultList.Add(default);
		m_EnemyGroupSlots = new Dictionary<int, List<EnemyDisplaySlot>>();
		m_EnemyGroupRandomPropertySkills = new Dictionary<int, List<int>>();
		m_PlayableEnemyGroupSlots = new Dictionary<string, List<EnemyDisplaySlot>>();
		m_TaskEnemyGroupSlots = new Dictionary<int, List<EnemyDisplaySlot>>();
		m_AssetOps = new List<AssetOperation>();
		m_OnEnemyDisplaySlotsConfigLoaded = OnEnemyDisplaySlotsConfigLoaded;
		m_OnPlayableEnemyDisplaySlotsConfigLoaded = OnPlayableEnemyDisplaySlotsConfigLoaded;
		m_OnTaskEnemyDisplaySlotsConfigLoaded = OnTaskEnemyDisplaySlotsConfigLoaded;
		m_KeyStartIndex = "display_slots_{0}.asset".LastIndexOf("_", StringComparison.Ordinal) + 1;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, List<EnemyDisplaySlot>> enemyGroupSlot in m_EnemyGroupSlots)
		{
			AzurCollectionPool<List<EnemyDisplaySlot>, EnemyDisplaySlot>.Release(enemyGroupSlot.Value);
		}
		foreach (KeyValuePair<string, List<EnemyDisplaySlot>> playableEnemyGroupSlot in m_PlayableEnemyGroupSlots)
		{
			AzurCollectionPool<List<EnemyDisplaySlot>, EnemyDisplaySlot>.Release(playableEnemyGroupSlot.Value);
		}
		foreach (KeyValuePair<int, List<EnemyDisplaySlot>> taskEnemyGroupSlot in m_TaskEnemyGroupSlots)
		{
			AzurCollectionPool<List<EnemyDisplaySlot>, EnemyDisplaySlot>.Release(taskEnemyGroupSlot.Value);
		}
		m_DefaultList.Clear();
		m_DefaultList = null;
		m_EnemyGroupSlots.Clear();
		m_EnemyGroupSlots = null;
		m_EnemyGroupRandomPropertySkills.Clear();
		m_EnemyGroupRandomPropertySkills = null;
		m_PlayableEnemyGroupSlots.Clear();
		m_PlayableEnemyGroupSlots = null;
		m_TaskEnemyGroupSlots.Clear();
		m_TaskEnemyGroupSlots = null;
		m_CurrentMapId = -1;
		m_PlayableDataLoaded = false;
		m_TaskDataLoaded = false;
		DisposeOperations();
		m_AssetOps = null;
	}

	public void LoadData(int mapId)
	{
		m_IsLaunchingLoading = true;
		LoadWorldMapRelated(mapId);
		LoadPlayableEnemyGroupSlots();
		LoadTaskEnemyGroupSlots();
		m_IsLaunchingLoading = false;
	}

	public bool IsLoading()
	{
		if (m_WorldLoadingCount == 0 && m_PlayableLoadingCount == 0)
		{
			return m_TaskLoadingCount != 0;
		}
		return true;
	}

	private void LoadWorldMapRelated(int mapId)
	{
		if (m_CurrentMapId == mapId)
		{
			return;
		}
		m_WorldLoadingCount = 0;
		m_EnemyGroupSlots.Clear();
		m_CurrentMapId = mapId;
		string address = ZString.Format("Config/World/EnemiesConfig/DisplaySlots/{0}/{1}", mapId, "ast_display_slots_manifest.asset");
		if (!AssetManager.Instance.HasAsset(address))
		{
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<EnemyDisplaySlotManifest>(address, EAssetOperationModule.Enemy);
		EnemyDisplaySlotManifest asset = assetOperation.GetAsset<EnemyDisplaySlotManifest>();
		if (asset == null)
		{
			return;
		}
		for (int i = 0; i < asset.displaySlotNames.Count; i++)
		{
			string arg = ZString.Format("display_slots_{0}.asset", asset.displaySlotNames.get_Item(i));
			string address2 = ZString.Format("Config/World/EnemiesConfig/DisplaySlots/{0}/{1}", mapId, arg);
			if (AssetManager.Instance.HasAsset(address2))
			{
				AssetOperation item = AssetManager.Instance.LoadAssetAsync<EnemyDisplaySlotsConfig>(address2, EAssetOperationModule.Enemy, m_OnEnemyDisplaySlotsConfigLoaded);
				if (item.IsValid)
				{
					m_WorldLoadingCount++;
					m_AssetOps.Add(item);
				}
			}
		}
		assetOperation.Dispose();
	}

	private void LoadPlayableEnemyGroupSlots()
	{
		if (m_PlayableDataLoaded)
		{
			return;
		}
		m_PlayableLoadingCount = 0;
		m_PlayableEnemyGroupSlots.Clear();
		string text = ZString.Format("Config/World/EnemiesConfig/DisplaySlotsPlayable/{0}", "ast_display_slots_manifest.asset");
		if (!AssetManager.Instance.HasAsset(text))
		{
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<EnemyDisplaySlotManifest>(text, EAssetOperationModule.Enemy);
		EnemyDisplaySlotManifest asset = assetOperation.GetAsset<EnemyDisplaySlotManifest>();
		if (asset == null)
		{
			MJLog.LogError("加载{0}失败！", text, ELogModule.EnemyGroup);
			return;
		}
		for (int i = 0; i < asset.displaySlotNames.Count; i++)
		{
			string arg = ZString.Format("display_slots_{0}.asset", asset.displaySlotNames.get_Item(i));
			string address = ZString.Format("Config/World/EnemiesConfig/DisplaySlotsPlayable/{0}", arg);
			if (AssetManager.Instance.HasAsset(address))
			{
				AssetOperation item = AssetManager.Instance.LoadAssetAsync<EnemyDisplaySlotsConfig>(address, EAssetOperationModule.Enemy, m_OnPlayableEnemyDisplaySlotsConfigLoaded);
				if (item.IsValid)
				{
					m_PlayableLoadingCount++;
					m_AssetOps.Add(item);
				}
			}
		}
		assetOperation.Dispose();
		m_PlayableDataLoaded = true;
	}

	private void LoadTaskEnemyGroupSlots()
	{
		if (m_TaskDataLoaded)
		{
			return;
		}
		m_TaskEnemyGroupSlots.Clear();
		string text = ZString.Format("Config/World/EnemiesConfig/DisplaySlotsTask/{0}", "ast_display_slots_manifest.asset");
		if (!AssetManager.Instance.HasAsset(text))
		{
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<EnemyDisplaySlotManifest>(text, EAssetOperationModule.Enemy);
		EnemyDisplaySlotManifest asset = assetOperation.GetAsset<EnemyDisplaySlotManifest>();
		if (asset == null)
		{
			MJLog.LogError("加载{0}失败！", text, ELogModule.EnemyGroup);
			return;
		}
		for (int i = 0; i < asset.displaySlotNames.Count; i++)
		{
			string arg = ZString.Format("display_slots_{0}.asset", asset.displaySlotNames.get_Item(i));
			string address = ZString.Format("Config/World/EnemiesConfig/DisplaySlotsTask/{0}", arg);
			if (AssetManager.Instance.HasAsset(address))
			{
				AssetOperation item = AssetManager.Instance.LoadAssetAsync<EnemyDisplaySlotsConfig>(address, EAssetOperationModule.World, m_OnTaskEnemyDisplaySlotsConfigLoaded);
				if (item.IsValid)
				{
					m_TaskLoadingCount++;
					m_AssetOps.Add(item);
				}
			}
		}
		assetOperation.Dispose();
		m_TaskDataLoaded = true;
	}

	private void OnEnemyDisplaySlotsConfigLoaded(AssetOperation operation)
	{
		if (!operation.IsValid)
		{
			if (!m_IsLaunchingLoading)
			{
				m_WorldLoadingCount--;
				CheckAllLoaded();
			}
			return;
		}
		EnemyDisplaySlotsConfig asset = operation.GetAsset<EnemyDisplaySlotsConfig>();
		if (int.TryParse(asset.name.Substring(m_KeyStartIndex), out var result))
		{
			List<EnemyDisplaySlot> list = AzurCollectionPool<List<EnemyDisplaySlot>, EnemyDisplaySlot>.Get();
			list.AddRange(asset.displaySlots);
			m_EnemyGroupSlots.set_Item(result, list);
		}
		else
		{
			MJLog.LogError("怪物槽位Config名称不合法: {0}", asset.name, ELogModule.EnemyGroup);
		}
		m_WorldLoadingCount--;
		CheckAllLoaded();
	}

	public void SaveEnemyGroupRandomPropertySkills(int id, uint[] skillList)
	{
		if (m_EnemyGroupRandomPropertySkills.ContainsKey(id))
		{
			m_EnemyGroupRandomPropertySkills.get_Item(id).Clear();
		}
		else
		{
			m_EnemyGroupRandomPropertySkills.set_Item(id, new List<int>());
		}
		for (int i = 0; i < skillList.Length; i++)
		{
			m_EnemyGroupRandomPropertySkills.get_Item(id).Add((int)skillList[i]);
		}
	}

	private void OnPlayableEnemyDisplaySlotsConfigLoaded(AssetOperation operation)
	{
		if (!operation.IsValid)
		{
			if (!m_IsLaunchingLoading)
			{
				m_WorldLoadingCount--;
				CheckAllLoaded();
			}
			return;
		}
		EnemyDisplaySlotsConfig asset = operation.GetAsset<EnemyDisplaySlotsConfig>();
		string name = asset.name;
		name = name.Substring(m_KeyStartIndex);
		List<EnemyDisplaySlot> list = AzurCollectionPool<List<EnemyDisplaySlot>, EnemyDisplaySlot>.Get();
		list.AddRange(asset.displaySlots);
		m_PlayableEnemyGroupSlots.set_Item(name, list);
		m_PlayableLoadingCount--;
		CheckAllLoaded();
	}

	private void OnTaskEnemyDisplaySlotsConfigLoaded(AssetOperation operation)
	{
		if (!operation.IsValid)
		{
			if (!m_IsLaunchingLoading)
			{
				m_WorldLoadingCount--;
				CheckAllLoaded();
			}
			return;
		}
		EnemyDisplaySlotsConfig asset = operation.GetAsset<EnemyDisplaySlotsConfig>();
		if (int.TryParse(asset.name.Substring(m_KeyStartIndex), out var result))
		{
			List<EnemyDisplaySlot> list = AzurCollectionPool<List<EnemyDisplaySlot>, EnemyDisplaySlot>.Get();
			list.AddRange(asset.displaySlots);
			m_TaskEnemyGroupSlots.set_Item(result, list);
		}
		else
		{
			MJLog.LogError("怪物槽位Config名称不合法: {0}", asset.name, ELogModule.EnemyGroup);
		}
		m_TaskLoadingCount--;
		CheckAllLoaded();
	}

	private void CheckAllLoaded()
	{
		if (!IsLoading())
		{
			DisposeOperations();
		}
	}

	private void DisposeOperations()
	{
		for (int i = 0; i < m_AssetOps.Count; i++)
		{
			m_AssetOps.get_Item(i).Dispose();
		}
		m_AssetOps.Clear();
	}

	public IReadOnlyList<EnemyDisplaySlot> GetWorldEnemyGroupSlots(int mapId, int enemyGroupWorldId, int dynamicDisplayCount = 1)
	{
		if (mapId != m_CurrentMapId)
		{
			return m_DefaultList;
		}
		if (m_EnemyGroupSlots.TryGetValue(enemyGroupWorldId, out var value))
		{
			return value;
		}
		return EnemyGroupUtil.GetEnemyDisplaySlots(EnemyGroupUtil.GetWorldEnemyDisplaySlotsConfigPath(mapId, enemyGroupWorldId), dynamicDisplayCount);
	}

	public void GetWorldEnemyRandomPropertySkills(int mapId, int enemyGroupWorldId, out List<int> skillList)
	{
		skillList = null;
		if (mapId == m_CurrentMapId && m_EnemyGroupRandomPropertySkills.TryGetValue(enemyGroupWorldId, out var value))
		{
			skillList = new List<int>();
			skillList.AddRange(value);
		}
	}

	public IReadOnlyList<EnemyDisplaySlot> GetPlayableEnemyGroupSlots(string slotCustomName)
	{
		if (m_PlayableEnemyGroupSlots.TryGetValue(slotCustomName, out var value))
		{
			return value;
		}
		return EnemyGroupUtil.GetEnemyDisplaySlots(EnemyGroupUtil.GetPlayableEnemyDisplaySlotsConfigPath(slotCustomName));
	}

	public IReadOnlyList<EnemyDisplaySlot> GetTaskEnemyGroupSlots(int posAssetId)
	{
		if (m_TaskEnemyGroupSlots.TryGetValue(posAssetId, out var value))
		{
			return value;
		}
		return EnemyGroupUtil.GetEnemyDisplaySlots(EnemyGroupUtil.GetTaskEnemyDisplaySlotsConfigPath(posAssetId));
	}
}
