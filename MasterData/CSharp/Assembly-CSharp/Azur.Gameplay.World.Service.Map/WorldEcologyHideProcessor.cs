using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public class WorldEcologyHideProcessor
{
	public struct AreaParams
	{
		public int areaKey;

		public Vector3 center;

		public float radius;

		public string logIdentity;

		public bool blockAOICreate;

		public int aoiExcludeId;

		public float aoiExcludeHeight;

		public EAOIExcludeType aoiExcludeType;
	}

	public delegate bool ProtectedEnemyGroupHandler(int enemyId, MapService mapService);

	private readonly Dictionary<int, HashSet<int>> m_AreaEnemyIds = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, string> m_AreaLogIdentities = new Dictionary<int, string>();

	private readonly Dictionary<int, int> m_AreaExcludeRangeIds = new Dictionary<int, int>();

	private readonly Dictionary<int, int> m_EnemyReferenceCounts = new Dictionary<int, int>();

	private readonly HashSet<int> m_HiddenEnemyIds = new HashSet<int>();

	private readonly HashSet<int> m_PendingEnemyIds = new HashSet<int>();

	private List<int> m_AreaIdBuffer = AzurCollectionPool<List<int>, int>.Get();

	private List<int> m_EnemyIdBuffer = AzurCollectionPool<List<int>, int>.Get();

	private readonly EEntityHideSource m_HideSource;

	private readonly string m_LogTag;

	private readonly ProtectedEnemyGroupHandler m_ProtectedHandler;

	private bool m_BattleBlockActive;

	private static HashSet<int> s_BossWorldMapIds;

	internal Dictionary<int, HashSet<int>> AreaEnemyIds => m_AreaEnemyIds;

	internal Dictionary<int, int> EnemyReferenceCounts => m_EnemyReferenceCounts;

	internal HashSet<int> HiddenEnemyIds => m_HiddenEnemyIds;

	internal HashSet<int> PendingEnemyIds => m_PendingEnemyIds;

	public WorldEcologyHideProcessor(EEntityHideSource hideSource, string logTag, ProtectedEnemyGroupHandler protectedHandler = null)
	{
		m_HideSource = hideSource;
		m_LogTag = logTag;
		m_ProtectedHandler = protectedHandler;
	}

	public bool IsAreaActive(int areaKey)
	{
		return m_AreaEnemyIds.ContainsKey(areaKey);
	}

	public bool TryActivateOrRefresh(AreaParams area)
	{
		if (area.radius <= 0f)
		{
			return false;
		}
		HashSet<int> hashSet = AzurCollectionPool<HashSet<int>, int>.Get();
		CollectEnemyGroups(EWorldObjectType.FixedEnemies, area.center, area.radius, hashSet);
		CollectEnemyGroups(EWorldObjectType.RandomEnemies, area.center, area.radius, hashSet);
		if (m_AreaEnemyIds.TryGetValue(area.areaKey, out var value))
		{
			int num = 0;
			int num2 = 0;
			foreach (int item in value)
			{
				if (!hashSet.Contains(item))
				{
					RemoveEnemyReference(item);
					num++;
				}
			}
			foreach (int item2 in hashSet)
			{
				if (!value.Contains(item2))
				{
					AddEnemyReference(item2);
					num2++;
				}
			}
			AzurCollectionPool<HashSet<int>, int>.Release(value);
			m_AreaEnemyIds.set_Item(area.areaKey, hashSet);
			if (num2 <= 0)
			{
				_ = 0;
			}
			return true;
		}
		foreach (int item3 in hashSet)
		{
			AddEnemyReference(item3);
		}
		m_AreaEnemyIds.Add(area.areaKey, hashSet);
		m_AreaLogIdentities.set_Item(area.areaKey, string.IsNullOrEmpty(area.logIdentity) ? area.areaKey.ToString() : area.logIdentity);
		TryRegisterExcludeRange(area);
		return true;
	}

	private void TryRegisterExcludeRange(AreaParams area)
	{
		if (area.blockAOICreate && !m_AreaExcludeRangeIds.ContainsKey(area.areaKey) && AzurWorld.AOI != null && area.aoiExcludeId > 0)
		{
			EAOIExcludeType exType = ((area.aoiExcludeType == EAOIExcludeType.None) ? EAOIExcludeType.Ecology : area.aoiExcludeType);
			int value = AzurWorld.AOI.AddExcludeRange(exType, area.aoiExcludeId, area.center, area.radius, area.aoiExcludeHeight, EAOIExcludeMode.Realtime);
			m_AreaExcludeRangeIds.set_Item(area.areaKey, value);
		}
	}

	private void TryRemoveExcludeRange(int areaKey)
	{
		if (m_AreaExcludeRangeIds.TryGetValue(areaKey, out var value))
		{
			m_AreaExcludeRangeIds.Remove(areaKey);
			if (AzurWorld.AOI != null)
			{
				AzurWorld.AOI.RemoveExcludeRange(value);
			}
			m_AreaLogIdentities.TryGetValue(areaKey, out var _);
		}
	}

	public void ProcessPending()
	{
		int count = m_HiddenEnemyIds.Count;
		m_EnemyIdBuffer.Clear();
		foreach (int hiddenEnemyId in m_HiddenEnemyIds)
		{
			if (!m_EnemyReferenceCounts.ContainsKey(hiddenEnemyId))
			{
				m_EnemyIdBuffer.Add(hiddenEnemyId);
			}
		}
		for (int i = 0; i < m_EnemyIdBuffer.Count; i++)
		{
			TryShowEnemyGroup(m_EnemyIdBuffer.get_Item(i));
		}
		int num = count - m_HiddenEnemyIds.Count;
		int count2 = m_HiddenEnemyIds.Count;
		m_EnemyIdBuffer.Clear();
		foreach (int pendingEnemyId in m_PendingEnemyIds)
		{
			m_EnemyIdBuffer.Add(pendingEnemyId);
		}
		for (int j = 0; j < m_EnemyIdBuffer.Count; j++)
		{
			TryHideEnemyGroup(m_EnemyIdBuffer.get_Item(j));
		}
		m_EnemyIdBuffer.Clear();
		if (m_HiddenEnemyIds.Count - count2 <= 0)
		{
			_ = 0;
		}
	}

	public void SetBattleBlock(bool block)
	{
		if (m_BattleBlockActive != block)
		{
			m_BattleBlockActive = block;
			AzurWorld.AOI?.BlockBattleItemShow(block);
		}
	}

	public void DeactivateArea(int areaKey)
	{
		if (!m_AreaEnemyIds.TryGetValue(areaKey, out var value))
		{
			return;
		}
		int count = m_HiddenEnemyIds.Count;
		int num = 0;
		foreach (int item in value)
		{
			RemoveEnemyReference(item);
			if (m_EnemyReferenceCounts.ContainsKey(item))
			{
				num++;
			}
		}
		m_AreaEnemyIds.Remove(areaKey);
		m_AreaLogIdentities.TryGetValue(areaKey, out var _);
		m_AreaLogIdentities.Remove(areaKey);
		TryRemoveExcludeRange(areaKey);
		_ = m_HiddenEnemyIds.Count;
		AzurCollectionPool<HashSet<int>, int>.Release(value);
	}

	public void DeactivateAreasExcept(ISet<int> retainedAreaKeys)
	{
		m_AreaIdBuffer.Clear();
		foreach (int key in m_AreaEnemyIds.Keys)
		{
			if (!retainedAreaKeys.Contains(key))
			{
				m_AreaIdBuffer.Add(key);
			}
		}
		for (int i = 0; i < m_AreaIdBuffer.Count; i++)
		{
			DeactivateArea(m_AreaIdBuffer.get_Item(i));
		}
		m_AreaIdBuffer.Clear();
	}

	public void Clear()
	{
		int count = m_AreaEnemyIds.Count;
		int count2 = m_EnemyReferenceCounts.Count;
		int count3 = m_HiddenEnemyIds.Count;
		int count4 = m_PendingEnemyIds.Count;
		if (AzurWorld.visbleMgr != null)
		{
			foreach (int hiddenEnemyId in m_HiddenEnemyIds)
			{
				AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, hiddenEnemyId, m_HideSource);
			}
		}
		else
		{
			_ = 0;
		}
		foreach (HashSet<int> value in m_AreaEnemyIds.Values)
		{
			AzurCollectionPool<HashSet<int>, int>.Release(value);
		}
		if (m_AreaExcludeRangeIds.Count > 0)
		{
			m_AreaIdBuffer.Clear();
			m_AreaIdBuffer.AddRange(m_AreaExcludeRangeIds.Keys);
			for (int i = 0; i < m_AreaIdBuffer.Count; i++)
			{
				TryRemoveExcludeRange(m_AreaIdBuffer.get_Item(i));
			}
			m_AreaIdBuffer.Clear();
		}
		m_AreaEnemyIds.Clear();
		m_AreaLogIdentities.Clear();
		m_EnemyReferenceCounts.Clear();
		m_HiddenEnemyIds.Clear();
		m_PendingEnemyIds.Clear();
		m_AreaIdBuffer.Clear();
		m_EnemyIdBuffer.Clear();
		if (count <= 0 && count2 <= 0 && count3 <= 0)
		{
			_ = 0;
		}
	}

	public void Dispose()
	{
		SetBattleBlock(block: false);
		Clear();
		if (m_AreaIdBuffer != null)
		{
			AzurCollectionPool<List<int>, int>.Release(m_AreaIdBuffer);
			m_AreaIdBuffer = null;
		}
		if (m_EnemyIdBuffer != null)
		{
			AzurCollectionPool<List<int>, int>.Release(m_EnemyIdBuffer);
			m_EnemyIdBuffer = null;
		}
	}

	public static bool IsSpecialOrMascotEnemyGroup(int enemyId, MapService mapService)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldmap data = TDWorldmapTable.GetData(enemyId, curWorldId);
		if (data.rowOffset != 0 && data.expandParams != null && data.expandParams.ContainsKey("specialRandomBornPos"))
		{
			return true;
		}
		ObjectServerData serverData = mapService.GetServerData(enemyId);
		if (serverData != null)
		{
			EnemyGroupSync syncData = serverData.GetSyncData<EnemyGroupSync>();
			if (syncData != null && (syncData.SpecialType > 0 || syncData.ColorfulId > 0))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsBossWorldMapId(int worldMapId)
	{
		if (s_BossWorldMapIds == null)
		{
			s_BossWorldMapIds = new HashSet<int>();
			foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
			{
				TDWorldFilterMark value = item.Value;
				if (value.rowOffset != 0 && (value.markType == 11 || value.markType == 96) && value.worldId > 0 && value.worldmapId > 0)
				{
					s_BossWorldMapIds.Add(value.worldmapId);
				}
			}
			_ = s_BossWorldMapIds.Count;
			_ = 0;
		}
		return s_BossWorldMapIds.Contains(worldMapId);
	}

	public static bool IsDefaultProtectedEnemyGroup(int enemyId, MapService mapService)
	{
		if (!IsSpecialOrMascotEnemyGroup(enemyId, mapService))
		{
			return IsBossWorldMapId(enemyId);
		}
		return true;
	}

	public static bool IsEnemyGroupProtected(int enemyId, WorldEnemyGroup worldEnemyGroup)
	{
		SceneService service = AzurWorld.service;
		if (service != null && service.map?.IsObjStateLocked(enemyId) == true)
		{
			return true;
		}
		if (worldEnemyGroup?.Group == null)
		{
			return false;
		}
		if (!worldEnemyGroup.Group.IsLocked)
		{
			return worldEnemyGroup.Group.CurrentEnemyState != EWorldEnemyState.World;
		}
		return true;
	}

	private void CollectEnemyGroups(EWorldObjectType objectType, Vector3 areaCenter, float radius, HashSet<int> result)
	{
		MapService mapService = AzurWorld.service?.map;
		if (mapService != null)
		{
			float radiusSqr = radius * radius;
			CollectEnemyGroups(mapService.GetObjectsIdByType(objectType), areaCenter, radiusSqr, result);
			CollectEnemyGroups(mapService.GetObjectsIdByTypeFromRebornPos(objectType), areaCenter, radiusSqr, result);
		}
	}

	private void CollectEnemyGroups(List<int> enemyIds, Vector3 areaCenter, float radiusSqr, HashSet<int> result)
	{
		if (enemyIds == null)
		{
			return;
		}
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			return;
		}
		for (int i = 0; i < enemyIds.Count; i++)
		{
			int num = enemyIds.get_Item(i);
			WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(num);
			Vector3 pos;
			if (TDWorldmapTable.IsDynamicObject(num))
			{
				WorldMapObjCfgData dynamicData = mapService.GetDynamicData(num);
				if (dynamicData.worldMapId == 0 || dynamicData.dynamicRefreshPosId > 0)
				{
					continue;
				}
				pos = worldMapUnit?.BornPos ?? dynamicData.pos;
			}
			else if (worldMapUnit != null)
			{
				pos = worldMapUnit.BornPos;
			}
			else if (!AzurWorld.WorldMapMgr.GetWorldMapCreatePos(num, out pos))
			{
				continue;
			}
			float num2 = pos.x - areaCenter.x;
			float num3 = pos.y - areaCenter.y;
			float num4 = pos.z - areaCenter.z;
			if (num2 * num2 + num3 * num3 + num4 * num4 <= radiusSqr && (m_ProtectedHandler == null || !m_ProtectedHandler(num, mapService)))
			{
				result.Add(num);
			}
		}
	}

	private void AddEnemyReference(int enemyId)
	{
		if (m_EnemyReferenceCounts.TryGetValue(enemyId, out var value))
		{
			m_EnemyReferenceCounts.set_Item(enemyId, value + 1);
			return;
		}
		m_EnemyReferenceCounts.Add(enemyId, 1);
		TryHideEnemyGroup(enemyId);
	}

	private void RemoveEnemyReference(int enemyId)
	{
		if (m_EnemyReferenceCounts.TryGetValue(enemyId, out var value))
		{
			if (value > 1)
			{
				m_EnemyReferenceCounts.set_Item(enemyId, value - 1);
				return;
			}
			m_EnemyReferenceCounts.Remove(enemyId);
			m_PendingEnemyIds.Remove(enemyId);
			TryShowEnemyGroup(enemyId);
		}
	}

	private void TryHideEnemyGroup(int enemyId)
	{
		if (!m_EnemyReferenceCounts.ContainsKey(enemyId) || m_HiddenEnemyIds.Contains(enemyId))
		{
			m_PendingEnemyIds.Remove(enemyId);
			return;
		}
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(enemyId);
		if (IsEnemyGroupProtected(enemyId, worldMapUnit))
		{
			m_PendingEnemyIds.Add(enemyId);
			return;
		}
		if (AzurWorld.visbleMgr == null)
		{
			m_PendingEnemyIds.Add(enemyId);
			return;
		}
		AzurWorld.visbleMgr.SetWorldObjectVisible(show: false, enemyId, m_HideSource);
		m_HiddenEnemyIds.Add(enemyId);
		m_PendingEnemyIds.Remove(enemyId);
	}

	private void TryShowEnemyGroup(int enemyId)
	{
		if (m_HiddenEnemyIds.Contains(enemyId) && AzurWorld.visbleMgr != null)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, enemyId, m_HideSource);
			m_HiddenEnemyIds.Remove(enemyId);
		}
	}

	private static int CountMatches(HashSet<int> enemyIds, HashSet<int> stateEnemyIds)
	{
		int num = 0;
		foreach (int enemyId in enemyIds)
		{
			if (stateEnemyIds.Contains(enemyId))
			{
				num++;
			}
		}
		return num;
	}
}
