using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.KiboArea;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.worldExplore;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class WorldParser : IServerParser
{
	private readonly Dictionary<int, SCDynamicObjInfosSync> m_PendingKiboAreaSnapshots = new Dictionary<int, SCDynamicObjInfosSync>(4);

	public WorldParser()
	{
		GameFlow.flowEvent?.Listen(EGameFlowEvent.ScenePrepared, OnWorldFlowReady);
		GameFlow.flowEvent?.Listen(EGameFlowEvent.CutWorldComplete, OnWorldFlowReady);
	}

	public void OnSocket_9103(int errorCode, WorldMapNotify data)
	{
		WorldMap mapInfo = data.mapInfo;
		if (mapInfo == null || !(mapInfo.objs?.Count > 0))
		{
			return;
		}
		foreach (WorldObj obj in data.mapInfo.objs)
		{
			if (obj.expand_data != null)
			{
				RandomMonsterGroupIfValid(obj.expand_data.randomBattleGroup, obj.objId);
				ProcessMonsterGroupIfValid(obj.expand_data.battleGroup, obj.objId);
			}
		}
	}

	public void OnSocket_9198(int errorCode, SCDynamicObjInfosSync data)
	{
		if (errorCode != 0)
		{
			return;
		}
		if (data == null)
		{
			MJLog.LogError("[KiboArea][9198] 协议数据为空", ELogModule.World);
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (!data.ShouldSerializeMapId() || data.mapId == 0 || data.mapId > int.MaxValue)
		{
			return;
		}
		int mapId = (int)data.mapId;
		_ = data.objs.Count;
		if (curWorldId <= 0)
		{
			CachePendingKiboAreaSnapshot(mapId, data);
			return;
		}
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null || mapId <= 0 || mapId != curWorldId)
		{
			return;
		}
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		List<KeyValuePair<WorldObj, int>> list2 = AzurCollectionPool<List<KeyValuePair<WorldObj, int>>, KeyValuePair<WorldObj, int>>.Get();
		AzurWorld.KiboAreaManager?.BeginWaveRefreshBatch();
		for (int i = 0; i < data.objs.Count; i++)
		{
			WorldObj worldObj = data.objs.get_Item(i);
			if (worldObj == null)
			{
				continue;
			}
			if (!worldObj.active)
			{
				list.Add(worldObj.objId);
				if (worldObj.objId <= int.MaxValue)
				{
					WorldMapObjCfgData dynamicData = mapService.GetDynamicData((int)worldObj.objId);
					mapService.ParseDelObject((int)worldObj.objId);
					AzurWorld.KiboAreaManager?.OnAreaEnemyGroupRemoved(dynamicData.dynamicRefreshPosId, (int)worldObj.objId);
					AzurWorld.KiboAreaManager?.RemoveObjectAliveCount((int)worldObj.objId);
				}
				continue;
			}
			WorldObj.DynamicObjInfo dynamicObjInfo = worldObj.expand_data?.dynamicObj;
			if (dynamicObjInfo == null)
			{
				continue;
			}
			list.Add(worldObj.objId);
			if (worldObj.expand_data?.battleGroup != null)
			{
				AzurWorld.KiboAreaManager?.RecordObjectAliveCount((int)worldObj.objId, worldObj.expand_data.battleGroup.worldIndexes?.Length ?? 0);
			}
			if (mapService.GetDynamicData((int)worldObj.objId).worldMapId != 0)
			{
				continue;
			}
			if (dynamicObjInfo.refreshPosId == 0)
			{
				KiboAreaData kiboAreaData = FindKiboAreaData(mapId, worldObj.objId);
				if (kiboAreaData == null || kiboAreaData.worldRebornPosConfigId <= 0)
				{
					continue;
				}
				dynamicObjInfo.refreshPosId = (uint)kiboAreaData.worldRebornPosConfigId;
			}
			int num = worldObj.expand_data?.battleGroup?.worldIndexes?.Length ?? (worldObj.expand_data?.battleGroup?.monsters?.Count).GetValueOrDefault();
			if (num <= 0)
			{
				num = 1;
			}
			list2.Add(new KeyValuePair<WorldObj, int>(worldObj, num));
		}
		EnsureAreaCapacityBeforeCreate(mapService, mapId, list2);
		for (int j = 0; j < list2.Count; j++)
		{
			WorldObj key = list2.get_Item(j).Key;
			int value = list2.get_Item(j).Value;
			WorldObj.DynamicObjInfo dynamicObjInfo2 = key.expand_data?.dynamicObj;
			RandomMonsterGroupIfValid(key.expand_data.randomBattleGroup, key.objId);
			ProcessMonsterGroupIfValid(key.expand_data.battleGroup, key.objId);
			mapService.ApplyDynamicWorldObject(key);
			AzurWorld.KiboAreaManager?.OnAreaEnemyGroupCreated((int)dynamicObjInfo2.refreshPosId, (int)key.objId, value);
		}
		if (list2.Count > 0)
		{
			int num2 = 0;
			for (int k = 0; k < list2.Count; k++)
			{
				num2 += list2.get_Item(k).Value;
			}
		}
		DeleteMissingKiboAreaObjects(mapService, mapId, list);
		AzurCollectionPool<List<uint>, uint>.Release(list);
		AzurCollectionPool<List<KeyValuePair<WorldObj, int>>, KeyValuePair<WorldObj, int>>.Release(list2);
	}

	private void CachePendingKiboAreaSnapshot(int mapId, SCDynamicObjInfosSync data)
	{
		if (m_PendingKiboAreaSnapshots.TryGetValue(mapId, out var value))
		{
			value.Release();
		}
		data.Retain();
		m_PendingKiboAreaSnapshots.set_Item(mapId, data);
	}

	private void OnWorldFlowReady(EGameFlowEvent eventId, VarList args = null)
	{
		TryReplayPendingKiboAreaSnapshots();
	}

	private void TryReplayPendingKiboAreaSnapshots()
	{
		if (m_PendingKiboAreaSnapshots.Count != 0)
		{
			int curWorldId = AzurWorld.Instance.CurWorldId;
			if (curWorldId > 0 && AzurWorld.service?.map != null && m_PendingKiboAreaSnapshots.TryGetValue(curWorldId, out var value))
			{
				m_PendingKiboAreaSnapshots.Remove(curWorldId);
				OnSocket_9198(0, value);
				value.Release();
			}
		}
	}

	private static void EnsureAreaCapacityBeforeCreate(MapService mapService, int mapId, List<KeyValuePair<WorldObj, int>> createList)
	{
		if (createList.Count == 0)
		{
			return;
		}
		Dictionary<int, KiboAreaData> dictionary = AzurWorld.KiboAreaManager?.GetKiboAreaDataBySceneId(mapId);
		if (dictionary == null)
		{
			return;
		}
		Dictionary<int, KeyValuePair<int, int>> dictionary2 = new Dictionary<int, KeyValuePair<int, int>>();
		for (int i = 0; i < createList.Count; i++)
		{
			int refreshPosId = (int)createList.get_Item(i).Key.expand_data.dynamicObj.refreshPosId;
			if (dictionary2.TryGetValue(refreshPosId, out var value))
			{
				dictionary2.set_Item(refreshPosId, new KeyValuePair<int, int>(value.Key, value.Value + createList.get_Item(i).Value));
				continue;
			}
			foreach (KiboAreaData value2 in dictionary.Values)
			{
				if (value2 != null && value2.worldRebornPosConfigId == refreshPosId)
				{
					dictionary2.Add(refreshPosId, new KeyValuePair<int, int>(value2.kiboAreaConfigId, createList.get_Item(i).Value));
					break;
				}
			}
		}
		foreach (KeyValuePair<int, KeyValuePair<int, int>> item in dictionary2)
		{
			AzurWorld.KiboAreaManager?.EnsureAreaEnemyCapacity(item.Key, item.Value.Key, item.Value.Value);
		}
	}

	private static void DeleteMissingKiboAreaObjects(MapService mapService, int mapId, List<uint> presentIds)
	{
		List<int> dynamicObjects = mapService.GetDynamicObjects();
		if (dynamicObjects == null)
		{
			return;
		}
		int num = 0;
		foreach (int item in dynamicObjects)
		{
			if (item > 0 && !presentIds.Contains((uint)item))
			{
				WorldMapObjCfgData dynamicData = mapService.GetDynamicData(item);
				if (dynamicData.worldMapId != 0 && dynamicData.dynamicRefreshPosId > 0 && IsKiboAreaRefreshPos(mapId, dynamicData.dynamicRefreshPosId))
				{
					mapService.ParseDelObject(item);
					AzurWorld.KiboAreaManager?.OnAreaEnemyGroupRemoved(dynamicData.dynamicRefreshPosId, item);
					AzurWorld.KiboAreaManager?.RemoveObjectAliveCount(item);
					num++;
				}
			}
		}
		_ = 0;
	}

	private static KiboAreaData FindKiboAreaData(int mapId, uint objectId)
	{
		Dictionary<int, KiboAreaData> dictionary = AzurWorld.KiboAreaManager?.GetKiboAreaDataBySceneId(mapId);
		if (dictionary == null)
		{
			return null;
		}
		foreach (KiboAreaData value in dictionary.Values)
		{
			if (value != null && value.ContainsKiboObject(objectId))
			{
				return value;
			}
		}
		return null;
	}

	private static bool IsKiboAreaRefreshPos(int mapId, int refreshPosId)
	{
		Dictionary<int, KiboAreaData> dictionary = AzurWorld.KiboAreaManager?.GetKiboAreaDataBySceneId(mapId);
		if (dictionary == null)
		{
			return false;
		}
		foreach (KiboAreaData value in dictionary.Values)
		{
			if (value != null && value.worldRebornPosConfigId == refreshPosId)
			{
				return true;
			}
		}
		return false;
	}

	private void ProcessMonsterGroupIfValid(WorldObj.BattleGroup group, uint id)
	{
		if (group != null && group.monsters?.Count > 0)
		{
			ProcessMonsterGroup(group.monsters, id, group.worldIndexes);
		}
	}

	private void RandomMonsterGroupIfValid(WorldObj.RandomBattleGroup group, uint id)
	{
		if (group != null && group.monsters?.Count > 0)
		{
			ProcessMonsterGroup(group.monsters, id, group.worldIndexes);
		}
	}

	private void ProcessMonsterGroup(List<FObjInfo> monsters, uint id, uint[] indexs)
	{
		for (int i = 0; i < monsters.Count; i++)
		{
			FObjInfo fObjInfo = monsters.get_Item(i);
			if (fObjInfo.randPropSkills != null)
			{
				AzurWorld.EnemyGroupMgr.DataManager.SaveEnemyGroupRandomPropertySkills((int)id, fObjInfo.randPropSkills);
			}
			if (fObjInfo.petLenId != 0)
			{
				AzurWorld.ScanMgr.OnAddScanEntity((int)id, (int)fObjInfo.level, i);
				AzurWorld.ScanMgr.OnAddScanEntityBoss((int)fObjInfo.id, (int)fObjInfo.level, i);
			}
		}
	}

	public void OnSocket_10762(int errorCode, SCDayWeatherSync data)
	{
		GameTime.ServerSyncTimePeriod((ETimePeriod)data.weather);
	}

	public void OnSocket_6102(int errorCode, SCHomeSync sData)
	{
		StoreManager.GetStore<WildBuffBuildStore>().SyncData(sData);
	}

	public void OnExplorationSync(int errorCode, SCExplorationSync data)
	{
		StoreManager.GetStore<WorldExploreStore>().OnExplorationSync(errorCode, data);
	}

	public void Dispose()
	{
		GameFlow.flowEvent?.Cancel(EGameFlowEvent.ScenePrepared, OnWorldFlowReady);
		GameFlow.flowEvent?.Cancel(EGameFlowEvent.CutWorldComplete, OnWorldFlowReady);
		foreach (SCDynamicObjInfosSync value in m_PendingKiboAreaSnapshots.Values)
		{
			value?.Release();
		}
		m_PendingKiboAreaSnapshots.Clear();
	}
}
