using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDWorldFilterMarkTable : TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>
{
	public const int KiboEggFilterMarkId = 9601;

	public const int KiboEggRareFilterMarkId = 9602;

	private Dictionary<int, List<int>> m_SceneIdToList = new Dictionary<int, List<int>>();

	private const int SpecialType_Special = 1;

	private const int SpecialType_Normal = 2;

	protected override string tableName => "world_filter_mark";

	protected override string fingerprint => "b495b198358a6ace6fb8b6459110f74a";

	protected override void ClearExtend()
	{
	}

	public static TDWorldFilterMark? GetTemplateByMarkType(int markType)
	{
		TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.TryGetValue(0, out var value))
		{
			return null;
		}
		for (int i = 0; i < value.Count; i++)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(value.get_Item(i));
			if (data.markType == markType && data.showIf == 0 && data.specialType == 2)
			{
				return data;
			}
		}
		return null;
	}

	public static TDWorldFilterMark? GetSpecialOverrideByWorldmapId(int sceneId, int worldmapId, int markType)
	{
		if (worldmapId == 0)
		{
			return null;
		}
		TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.ContainsKey(sceneId))
		{
			return null;
		}
		List<int> list = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.get_Item(sceneId);
		for (int i = 0; i < list.Count; i++)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(list.get_Item(i));
			if (data.markType == markType && data.showIf == 0 && data.specialType == 1 && data.worldId == sceneId && data.worldmapId == worldmapId)
			{
				return data;
			}
		}
		return null;
	}

	private static bool HasKiboDuelGroupInteract(TDWorldmap worldTpl)
	{
		if (worldTpl.id == 0 || worldTpl.spawnerId == 0)
		{
			return false;
		}
		IReadOnlyList<int> getInteractList = worldTpl.GetInteractList;
		if (getInteractList != null && getInteractList.Count > 0)
		{
			return ContainsInteractAction(getInteractList, 70);
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldTpl.spawnerId);
		if (data == null)
		{
			return false;
		}
		return ContainsInteractAction(data.GetIneractOps(), 70);
	}

	private static bool ContainsInteractAction(IReadOnlyList<int> interactIds, int interactAction)
	{
		if (interactIds == null || interactIds.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < interactIds.Count; i++)
		{
			TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactIds.get_Item(i));
			if (data != null && data.interactAction == interactAction)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsWorldMapNodeComplete(TDWorldmap worldTpl, int worldmapId, bool isCurrentScene)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldTpl.spawnerId);
		if (data != null && data.objectType == 101)
		{
			PlayableStore store = StoreManager.GetStore<PlayableStore>();
			if (worldTpl.expandId != 0 && store != null)
			{
				return store.CheckIsFinish((uint)worldTpl.expandId);
			}
			return false;
		}
		if (!isCurrentScene)
		{
			return worldTpl.InitialComplete;
		}
		return AzurWorld.service.map.IsObjectComplete(worldmapId);
	}

	private static bool ShouldSkipCompletedNode(TDWorldFilterMark filterMark)
	{
		return filterMark.playableFinishPerform != 1;
	}

	public static double GetBossDisplayRefreshTargetTime(ObjectServerData serverData, int mapId, int enemyPackId)
	{
		if (MapBossRefreshInfo.IsRefreshCountExhausted(mapId, enemyPackId))
		{
			return GetNextDailyRefreshTime();
		}
		return GetBossRespawnTargetTime(serverData);
	}

	public static double GetBossRespawnTargetTime(ObjectServerData serverData)
	{
		if (serverData == null || serverData.active)
		{
			return 0.0;
		}
		double nowServer = TimeUtility.NowServer;
		if (serverData.nextRefreshTime > 0)
		{
			double num = serverData.nextRefreshTime - 10;
			if (num >= nowServer)
			{
				return num;
			}
			if ((double)serverData.nextRefreshTime > nowServer)
			{
				return 0.0;
			}
		}
		if (serverData.complete || serverData.lastInteractTime > 0)
		{
			double num2 = (double)serverData.lastInteractTime + GetBossRespawnSeconds();
			if (num2 > nowServer)
			{
				return num2;
			}
		}
		return GetNextDailyRefreshTime();
	}

	private static double GetBossRespawnSeconds()
	{
		return (double)Math.Max(0, TDGameTable.GetData("BOSS_ELITE_INTO_CD").intVal) * 60.0;
	}

	public static double GetNextDailyRefreshTime()
	{
		int num = Math.Max(0, TDGameTable.GetData("DAILY_REFRESH_TIME").intVal);
		double num2 = TimeUtility.TimestampOfDate(TimeUtility.NowServer) + (double)num * 3600.0;
		if (num2 <= TimeUtility.NowServer)
		{
			num2 += 86400.0;
		}
		return num2;
	}

	public static List<WorldFilterMarkNodeData> GetListDataByType(int sceneId, int markType)
	{
		if (markType == 91)
		{
			return GetKiboEggListData(sceneId);
		}
		TDWorldFilterMark? templateByMarkType = GetTemplateByMarkType(markType);
		if (!templateByMarkType.HasValue)
		{
			return new List<WorldFilterMarkNodeData>();
		}
		List<WorldFilterMarkNodeData> list = new List<WorldFilterMarkNodeData>();
		HashSet<int> objectTypesByMarkType = TDPlayableTrackTable.GetObjectTypesByMarkType(markType);
		bool flag = sceneId == AzurWorld.Instance.CurWorldId;
		if (objectTypesByMarkType == null || objectTypesByMarkType.Count == 0)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag2 = markType == 26;
		bool flag3 = markType == 28;
		MapService map = AzurWorld.service.map;
		foreach (int item in objectTypesByMarkType)
		{
			List<int> list2;
			if (flag2)
			{
				list2 = ((!flag) ? map.GetCachedRemoteDynamicObjectsIdByType(sceneId, (EWorldObjectType)item) : map.GetObjectsIdByTypeFromRebornPos((EWorldObjectType)item));
			}
			else
			{
				list2 = map.GetObjectsIdByType(sceneId, (EWorldObjectType)item);
			}
			if (list2 == null)
			{
				continue;
			}
			foreach (int item2 in list2)
			{
				hashSet.Add(item2);
			}
		}
		if (flag3)
		{
			RebornDoorMapQuery.AppendActivePortalIds(sceneId, hashSet);
		}
		List<int> list3 = new List<int>(hashSet);
		if (list3.Count == 0)
		{
			return list;
		}
		foreach (int item3 in list3)
		{
			bool flag4 = flag2 && TDWorldmapTable.IsDynamicObject(item3);
			TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(item3, sceneId);
			if (flag4)
			{
				if ((flag ? map.GetDynamicData(item3) : map.GetRemoteDynamicData(sceneId, item3)).spawnerId == 0)
				{
					continue;
				}
			}
			else if (!dataNullable.HasValue || dataNullable.Value.id == 0 || dataNullable.Value.referObject)
			{
				continue;
			}
			if (flag4 || markType != 5 || HasKiboDuelGroupInteract(dataNullable.Value))
			{
				TDWorldFilterMark filterMark = GetSpecialOverrideByWorldmapId(sceneId, item3, markType) ?? templateByMarkType.Value;
				bool flag5 = ((!flag4) ? IsWorldMapNodeComplete(dataNullable.Value, item3, flag) : (flag && AzurWorld.service.map.IsObjectComplete(item3)));
				if ((!flag2 || map.IsDynamicObjectActive(sceneId, item3)) && (!flag3 || RebornDoorMapQuery.IsActivated(sceneId, item3)) && (!(!flag3 & flag5) || !ShouldSkipCompletedNode(filterMark)))
				{
					list.Add(new WorldFilterMarkNodeData
					{
						worldmapId = item3,
						filterMark = filterMark
					});
				}
			}
		}
		return list;
	}

	private static List<WorldFilterMarkNodeData> GetKiboEggListData(int sceneId)
	{
		List<WorldFilterMarkNodeData> list = new List<WorldFilterMarkNodeData>();
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(9601);
		if (data.id == 0)
		{
			return list;
		}
		MapService map = AzurWorld.service.map;
		bool flag = sceneId == AzurWorld.Instance.CurWorldId;
		List<int> list2 = (flag ? map.GetObjectsIdByTypeFromRebornPos(EWorldObjectType.KiboEgg) : map.GetCachedRemoteDynamicObjectsIdByType(sceneId, EWorldObjectType.KiboEgg));
		if (list2 == null || list2.Count == 0)
		{
			return list;
		}
		int intVal = TDGameTable.GetData("BIG_MAP_EGG_WATCH_LIMIT").intVal;
		foreach (int item in new List<int>(list2))
		{
			if (!TDWorldmapTable.IsDynamicObject(item))
			{
				continue;
			}
			WorldMapObjCfgData worldMapObjCfgData = (flag ? map.GetDynamicData(item) : map.GetRemoteDynamicData(sceneId, item));
			if (worldMapObjCfgData.spawnerId == 0)
			{
				continue;
			}
			int dynamicRefreshPosId = worldMapObjCfgData.dynamicRefreshPosId;
			if (dynamicRefreshPosId <= 0 || !WorldAdapter.CheckObjDiscovered(sceneId, dynamicRefreshPosId))
			{
				continue;
			}
			if (flag)
			{
				ObjectServerData serverData = map.GetServerData(item);
				if (serverData == null || !serverData.active)
				{
					continue;
				}
			}
			else if (!map.IsDynamicObjectActive(sceneId, item))
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMapObjCfgData.spawnerId);
			if (data2 == null)
			{
				continue;
			}
			TDPetEgg dataByWorldItemId = TDPetEggTable.GetDataByWorldItemId(data2.resourceId);
			if (dataByWorldItemId.rowOffset == 0)
			{
				continue;
			}
			bool flag2 = dataByWorldItemId.rare >= 4;
			if (!((intVal == 1) & flag2) && (intVal != 2 || flag2))
			{
				TDWorldFilterMark filterMark = (flag2 ? TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(9602) : data);
				if (filterMark.id != 0)
				{
					list.Add(new WorldFilterMarkNodeData
					{
						worldmapId = item,
						filterMark = filterMark
					});
				}
			}
		}
		return list;
	}

	public static List<TDWorldFilterMark> GetListDataBySceneId(int sceneId)
	{
		TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().EnsureDataParsed();
		int[] array = new int[2] { sceneId, 0 };
		foreach (int key in array)
		{
			if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.TryGetValue(key, out var value))
			{
				continue;
			}
			List<TDWorldFilterMark> list = new List<TDWorldFilterMark>();
			for (int j = 0; j < value.Count; j++)
			{
				TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(value.get_Item(j));
				if (data.showIf == 0)
				{
					list.Add(data);
				}
			}
			return list;
		}
		return null;
	}

	public static bool TryGetSwitchLockMarkWorldPos(int sceneId, out Vector3 worldPos)
	{
		worldPos = default;
		List<TDWorldFilterMark> listDataBySceneId = GetListDataBySceneId(sceneId);
		if (listDataBySceneId == null)
		{
			return false;
		}
		for (int i = 0; i < listDataBySceneId.Count; i++)
		{
			TDWorldFilterMark tDWorldFilterMark = listDataBySceneId.get_Item(i);
			if (tDWorldFilterMark.switchLockMark == 1)
			{
				TDWorldmap data = TDWorldmapTable.GetData(tDWorldFilterMark.worldmapId, sceneId);
				if (data.rowOffset == 0)
				{
					return false;
				}
				worldPos = data.Position;
				return true;
			}
		}
		return false;
	}

	public static List<WorldFilterMarkNodeData> GetListDataForNpcBySceneId(int sceneId)
	{
		List<WorldFilterMarkNodeData> list = new List<WorldFilterMarkNodeData>();
		List<TDWorldFilterMark> listDataBySceneId = GetListDataBySceneId(sceneId);
		if (listDataBySceneId != null)
		{
			foreach (TDWorldFilterMark item in listDataBySceneId)
			{
				if (!WorldFilterMarkByTypeMarkTypes.ByTypeSet.Contains(item.markType))
				{
					list.Add(new WorldFilterMarkNodeData
					{
						worldmapId = item.worldmapId,
						filterMark = item
					});
				}
			}
		}
		foreach (int item2 in WorldFilterMarkByTypeMarkTypes.ByTypeSet)
		{
			List<WorldFilterMarkNodeData> listDataByType = GetListDataByType(sceneId, item2);
			list.AddRange(listDataByType);
		}
		return list;
	}

	public static List<TDWorldFilterMark> GetListDataBySceneId(int sceneId, int markType, int markType2 = -1)
	{
		TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.ContainsKey(sceneId))
		{
			return null;
		}
		List<int> list = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.get_Item(sceneId);
		List<TDWorldFilterMark> list2 = new List<TDWorldFilterMark>();
		for (int i = 0; i < list.Count; i++)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(list.get_Item(i));
			if ((data.markType == markType || data.markType == markType2) && data.showIf == 0)
			{
				list2.Add(data);
			}
		}
		return list2;
	}

	public static bool TryGetMarkTypeByTrackType(int sceneId, int trackType, out int markType)
	{
		markType = 0;
		TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().EnsureDataParsed();
		int[] array = new int[2] { sceneId, 0 };
		foreach (int key in array)
		{
			if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.TryGetValue(key, out var value))
			{
				continue;
			}
			for (int j = 0; j < value.Count; j++)
			{
				TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(value.get_Item(j));
				if (data.trackType == trackType && data.showIf == 0)
				{
					markType = data.markType;
					return true;
				}
			}
		}
		return false;
	}

	public static bool TryGetListDataByTrackType(int sceneId, int trackType, ref List<TDWorldFilterMark> resultList)
	{
		if (resultList == null)
		{
			return false;
		}
		TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.ContainsKey(sceneId))
		{
			return false;
		}
		resultList.Clear();
		List<int> list = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.get_Item(sceneId);
		for (int i = 0; i < list.Count; i++)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(list.get_Item(i));
			if (data.trackType == trackType)
			{
				resultList.Add(data);
			}
		}
		return true;
	}

	protected override void CompleteRowAdd(TDWorldFilterMark tdData)
	{
		int worldId = tdData.worldId;
		if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.ContainsKey(worldId))
		{
			TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.set_Item(worldId, new List<int>());
		}
		if (!TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.get_Item(worldId).Contains(tdData.id))
		{
			TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance().m_SceneIdToList.get_Item(worldId).Add(tdData.id);
		}
	}

	protected override TDWorldFilterMark OnGenData(TDWorldFilterMark data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "markType", 2 },
			{ "bossType", 3 },
			{ "specialType", 4 },
			{ "worldId", 5 },
			{ "worldmapId", 6 },
			{ "showIf", 7 },
			{ "icon", 8 },
			{ "playableFinishPerform", 9 },
			{ "iconBg", 10 },
			{ "des", 11 },
			{ "posId", 12 },
			{ "bossPosId", 13 },
			{ "rewardShow", 14 },
			{ "angle", 15 },
			{ "param", 16 },
			{ "mapMaskIcon", 17 },
			{ "mapMaskLock", 18 },
			{ "unlockCondition", 19 },
			{ "trackType", 20 },
			{ "switchLockMark", 21 }
		};
	}
}
