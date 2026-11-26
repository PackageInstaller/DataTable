using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class EnemyGroupUtil
{
	private static float DYNAMIC_SLOT_MIN_RADIUS = 0.25f;

	private static float DYNAMIC_SLOT_MAX_RADIUS = 1f;

	public static EnemyGroupUnit CreateEnemyGroup(List<ulong> uuidList, int groupID, Vector3 position, Quaternion rotation, IReadOnlyList<EnemyDisplaySlot> slots, bool showLastDeadAnim = true, float aoiRange = 0f, int spawnerId = 0, EnemyUnit.CreateLoadPriorityData loadPriorityData = default(EnemyUnit.CreateLoadPriorityData), bool hideViewWhenCreate = false, EAOIItemCreateSource createSource = EAOIItemCreateSource.Unknown, int createSourceExpandData = 0, bool isLocalDirectCreate = false)
	{
		EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
		enemyGroupCreateArgs.position = position;
		enemyGroupCreateArgs.rotation = rotation;
		enemyGroupCreateArgs.groupID = groupID;
		enemyGroupCreateArgs.slots = slots;
		enemyGroupCreateArgs.worldID = AzurWorld.Instance.CurWorldId;
		enemyGroupCreateArgs.aoiRange = aoiRange;
		enemyGroupCreateArgs.spawnerID = spawnerId;
		enemyGroupCreateArgs.hideViewWhenCreate = hideViewWhenCreate;
		enemyGroupCreateArgs.isLocalDirectCreate = isLocalDirectCreate;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		FightObjType objType = FightObjType.FONone;
		int containerObjID = 0;
		foreach (ulong uuid in uuidList)
		{
			int index = 0;
			EntityManager.ConvertUUID2WorldObjInfo(uuid, ref objType, ref containerObjID, ref index);
			if (enemyGroupCreateArgs.objType != FightObjType.FONone && enemyGroupCreateArgs.objType != objType)
			{
				MJLog.LogError("列表里存在类型不同的uuid");
			}
			if (enemyGroupCreateArgs.objID != 0 && enemyGroupCreateArgs.objID != containerObjID)
			{
				MJLog.LogError("列表里存在objID不同的uuid");
			}
			enemyGroupCreateArgs.objType = objType;
			enemyGroupCreateArgs.objID = containerObjID;
			list.Add(index);
		}
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.CreateEnemyGroupUnit(enemyGroupCreateArgs);
		enemyGroupUnit.FillDisplaySlot(list, withEffect: false, createSource, createSourceExpandData, loadPriorityData);
		enemyGroupUnit.BattleContext.NeedShowLastDeadAnim = showLastDeadAnim;
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
		ClassManager.Free(enemyGroupCreateArgs);
		return enemyGroupUnit;
	}

	public static string GetWorldEnemyDisplaySlotsConfigPath(int worldId, int worldMapId)
	{
		string arg = ZString.Format("display_slots_{0}.asset", worldMapId);
		return ZString.Format("Config/World/EnemiesConfig/DisplaySlots/{0}/{1}", worldId, arg);
	}

	public static string GetPlayableEnemyDisplaySlotsConfigPath(string slotCustomName)
	{
		string arg = ZString.Format("display_slots_{0}.asset", slotCustomName);
		return ZString.Format("Config/World/EnemiesConfig/DisplaySlotsPlayable/{0}", arg);
	}

	public static string GetTaskEnemyDisplaySlotsConfigPath(int posAssetId)
	{
		string arg = ZString.Format("display_slots_{0}.asset", posAssetId);
		return ZString.Format("Config/World/EnemiesConfig/DisplaySlotsTask/{0}", arg);
	}

	public static IReadOnlyList<EnemyDisplaySlot> GetEnemyDisplaySlots(string slotConfigPath, int dynamicDisplayCount = 1)
	{
		List<EnemyDisplaySlot> list = new List<EnemyDisplaySlot>();
		if (AssetManager.Instance.HasAsset(slotConfigPath))
		{
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<EnemyDisplaySlotsConfig>(slotConfigPath, EAssetOperationModule.Enemy);
			EnemyDisplaySlotsConfig asset = assetOperation.GetAsset<EnemyDisplaySlotsConfig>();
			for (int i = 0; i < asset.displaySlots.Count; i++)
			{
				list.Add(asset.displaySlots.get_Item(i));
			}
			assetOperation.Dispose();
		}
		else if (dynamicDisplayCount == 1)
		{
			list.Add(new EnemyDisplaySlot
			{
				pos = Vector3.zero
			});
		}
		else
		{
			for (int j = 0; j < dynamicDisplayCount; j++)
			{
				list.Add(new EnemyDisplaySlot
				{
					pos = RandomHelper.RandomInsideCircularRingPolar(DYNAMIC_SLOT_MIN_RADIUS, DYNAMIC_SLOT_MAX_RADIUS)
				});
			}
		}
		return list;
	}

	public static EnemyUnit GetEnemyUnit(EnemyUnitKey key)
	{
		return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(key.ObjType, key.ObjID)?.GetEnemyUnitByEnemyIndex(key.ObjIndex);
	}

	public static List<AttScale> GetEnemyGroupAttScale(int enemyGroupId, ulong uuid, int taskId)
	{
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		List<AttScale> value = null;
		if (taskId != 0)
		{
			TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).GetGroup2AttScaleDict.TryGetValue(enemyGroupId, out value);
			return value;
		}
		int key;
		List<AttScale> value2;
		switch (proxyType)
		{
		case EWorldType.MultiDungeon:
		{
			TDDungeon data3 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.MultipleDungeonMgr.GetDungeonID());
			if (data3 == null)
			{
				return null;
			}
			foreach (KeyValuePair<int, List<AttScale>> item in data3.GetWorldMap2AttScaleDict)
			{
				item.Deconstruct(out key, out value2);
				int worldMapId2 = key;
				List<AttScale> list3 = value2;
				TDWorldmap data4 = TDWorldmapTable.GetData(worldMapId2, curWorldId);
				if (!(data4 == null) && enemyGroupId == data4.expandId)
				{
					value = list3;
					break;
				}
			}
			if (data3.multiIndex != 0)
			{
				int teamMemberCount = AzurWorld.MultipleDungeonMgr.GetTeamMemberCount();
				List<AttScale> multiAttScale = GetMultiAttScale(data3.multiIndex, teamMemberCount, value);
				if (multiAttScale != null)
				{
					value = multiAttScale;
				}
			}
			return value;
		}
		case EWorldType.Dungeon:
		{
			TDDungeon data7 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.DungeonMgr.DungeonID);
			if (data7 == null)
			{
				return null;
			}
			foreach (KeyValuePair<int, List<AttScale>> item2 in data7.GetWorldMap2AttScaleDict)
			{
				item2.Deconstruct(out key, out value2);
				int worldMapId4 = key;
				List<AttScale> list5 = value2;
				TDWorldmap data8 = TDWorldmapTable.GetData(worldMapId4, curWorldId);
				if (!(data8 == null) && enemyGroupId == data8.expandId)
				{
					value = list5;
					break;
				}
			}
			return value;
		}
		case EWorldType.Abyss:
		{
			TDDungeon data5 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.abyssMgr.dungeonId);
			if (data5 == null)
			{
				return null;
			}
			foreach (KeyValuePair<int, List<AttScale>> item3 in data5.GetWorldMap2AttScaleDict)
			{
				item3.Deconstruct(out key, out value2);
				int worldMapId3 = key;
				List<AttScale> list4 = value2;
				TDWorldmap data6 = TDWorldmapTable.GetData(worldMapId3, curWorldId);
				if (!(data6 == null) && enemyGroupId == data6.expandId)
				{
					value = list4;
					break;
				}
			}
			return value;
		}
		case EWorldType.Rogue:
		{
			if (!AzurWorld.rogueMgr.isInRogue)
			{
				return null;
			}
			int difficulty = TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetData((int)AzurWorld.rogueMgr.rogueProgressData.rogueId).difficulty;
			int level = (int)AzurWorld.rogueMgr.rogueRuntimeData.level;
			TDRogueActivityDifficulty dataByDiffAndFloor = TDRogueActivityDifficultyTable.GetDataByDiffAndFloor(difficulty, level);
			if (dataByDiffAndFloor == null)
			{
				return null;
			}
			if (!AzurWorld.EnemyGroupMgr.GetEnemyGroupType(uuid, enemyGroupId, out var enemyGroupType))
			{
				return null;
			}
			dataByDiffAndFloor.GetGroup2AttScaleDict.TryGetValue(enemyGroupType, out value);
			return value;
		}
		case EWorldType.CulTrial:
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.culTrialMgr.dungeonId);
			if (data == null)
			{
				return null;
			}
			foreach (KeyValuePair<int, List<AttScale>> item4 in data.GetWorldMap2AttScaleDict)
			{
				item4.Deconstruct(out key, out value2);
				int worldMapId = key;
				List<AttScale> list = value2;
				TDWorldmap data2 = TDWorldmapTable.GetData(worldMapId, curWorldId);
				if (!(data2 == null) && enemyGroupId == data2.expandId)
				{
					value = list;
					break;
				}
			}
			if (AzurWorld.culTrialMgr.CheckInfinity())
			{
				if (value == null)
				{
					return null;
				}
				int infinityDifficultyFactor = AzurWorld.culTrialMgr.GetInfinityDifficultyFactor();
				if (infinityDifficultyFactor <= 0)
				{
					return value;
				}
				int currentWave = AzurWorld.culTrialMgr.GetCurrentWave();
				if (currentWave > 1)
				{
					int num = currentWave - 1;
					List<AttScale> list2 = new List<AttScale>(value.Count);
					{
						foreach (AttScale item5 in value)
						{
							list2.Add(new AttScale
							{
								id = item5.id,
								scale = (int)((float)item5.scale * (1f + (float)infinityDifficultyFactor / 10000f * (float)num))
							});
						}
						return list2;
					}
				}
			}
			return value;
		}
		default:
			return null;
		}
	}

	private static List<AttScale> GetMultiAttScale(int multiIndex, int teamCount, List<AttScale> res)
	{
		if (multiIndex == 0)
		{
			return null;
		}
		TDDungeonMultiIndex data = TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetData(multiIndex);
		if (data == null)
		{
			return null;
		}
		Dictionary<int, float> dictionary = null;
		switch (teamCount)
		{
		case 1:
			dictionary = data.GetSimpleNum();
			break;
		case 2:
			dictionary = data.GetDoubleNum();
			break;
		case 3:
			dictionary = data.GetTripleNum();
			break;
		}
		if (dictionary == null)
		{
			return null;
		}
		List<AttScale> list = new List<AttScale>();
		foreach (KeyValuePair<int, float> item in dictionary)
		{
			int key = item.Key;
			float num = item.Value;
			if (res != null)
			{
				foreach (AttScale re in res)
				{
					if (re.id == key)
					{
						num = (float)re.scale / 10000f * num;
						break;
					}
				}
			}
			list.Add(new AttScale
			{
				id = key,
				scale = (int)num
			});
		}
		if (res != null)
		{
			foreach (AttScale re2 in res)
			{
				if (!dictionary.ContainsKey(re2.id))
				{
					list.Add(re2);
				}
			}
		}
		return list;
	}

	public static EnemyDisplaySlot GetSlotByMoveInfo(MoveInfo info)
	{
		return new EnemyDisplaySlot
		{
			pos = info.pos.ToClientPos(),
			rot = Quaternion.Euler(new Vector3(0f, (float)info.angle / 100f, 0f))
		};
	}

	public static bool IsDynamicEnemyGroup(FightObjType ObjType)
	{
		return ObjType == FightObjType.FOMobMonster;
	}
}
