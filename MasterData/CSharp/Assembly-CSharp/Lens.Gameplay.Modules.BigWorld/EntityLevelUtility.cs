using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityLevelUtility
{
	private const int DUNGEON_MAP_ID = 0;

	private static int GetEnemyLevelByRegular(int levelParameter)
	{
		return levelParameter;
	}

	private static int GetEnemyLevelByWorldLevel(int levelParameter)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int worldNowLevelByMapId = WorldAdapter.GetWorldNowLevelByMapId(curWorldId);
		TDWorldDifficultyObjLevel dataByGroupIdAndDifficultLevel = TDWorldDifficultyObjLevelTable.GetDataByGroupIdAndDifficultLevel(levelParameter, worldNowLevelByMapId, curWorldId);
		if (dataByGroupIdAndDifficultLevel == null)
		{
			return TDGameTable.GetDataByDefaultInt("DEFAULT_MONSTER_LEVEL", 1);
		}
		return dataByGroupIdAndDifficultLevel.monsterLevel;
	}

	public static int GetEnemyLevelByWorldLevel(int levelParameter, int worldId)
	{
		int worldNowLevelByMapId = WorldAdapter.GetWorldNowLevelByMapId(worldId);
		TDWorldDifficultyObjLevel dataByGroupIdAndDifficultLevel = TDWorldDifficultyObjLevelTable.GetDataByGroupIdAndDifficultLevel(levelParameter, worldNowLevelByMapId, worldId);
		if (dataByGroupIdAndDifficultLevel == null)
		{
			return TDGameTable.GetDataByDefaultInt("DEFAULT_MONSTER_LEVEL", 1);
		}
		return dataByGroupIdAndDifficultLevel.monsterLevel;
	}

	public static int GetMapNodeEnemyLevel(int enemyPackId, int worldMapObjectId, int mapId)
	{
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		if (data == null)
		{
			return 0;
		}
		return ((BattleEnemyLevelPolicyType)data.levelPolicy) switch
		{
			BattleEnemyLevelPolicyType.BelptWorldDifficult => GetEnemyLevelByWorldLevel(ResolveWorldDifficultLevelParameter(data, worldMapObjectId, mapId), mapId), 
			BattleEnemyLevelPolicyType.BelptFix => GetEnemyLevelByRegular(data.levelParameter), 
			BattleEnemyLevelPolicyType.BelptDungeon => GetEnemyLevelByDungeon(data.levelParameter), 
			_ => 0, 
		};
	}

	private static int ResolveWorldDifficultLevelParameter(TDEnemyPack data, int worldMapObjectId, int mapId)
	{
		int result = data.levelParameter;
		TDWorldmap data2 = TDWorldmapTable.GetData(worldMapObjectId, mapId);
		if (data2 != null && data2.worldAreaIds != null && data2.worldAreaIds.Count > 0 && data.levelAreaParameter != null)
		{
			int key = data2.worldAreaIds.get_Item(0);
			if (data.levelAreaParameter.TryGetValue(key, out var value))
			{
				result = value;
			}
		}
		return result;
	}

	private static int GetEnemyLevelByDungeon(int levelParameter)
	{
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		int num = -1;
		switch (proxyType)
		{
		case EWorldType.NestCoop:
		{
			TDNestcoopLevel data3 = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(AzurWorld.NestCoopMgr.GetNestCoopId);
			if (data3 != null)
			{
				num = data3.enemyLv;
			}
			break;
		}
		case EWorldType.Rogue:
			if (!AzurWorld.rogueMgr.isInRogue)
			{
			}
			break;
		case EWorldType.Abyss:
			if (AzurWorld.abyssMgr.isInAbyss)
			{
				TDDungeon data4 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.abyssMgr.dungeonId);
				if (data4 != null)
				{
					num = data4.diffType;
				}
			}
			break;
		case EWorldType.CulTrial:
			if (AzurWorld.culTrialMgr.IsInCulTrial)
			{
				TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.culTrialMgr.dungeonId);
				if (data2 != null)
				{
					num = data2.diffType;
				}
			}
			break;
		default:
		{
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			if (dungeonMgr != null)
			{
				TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonMgr.GetDungeonInstanceId());
				if (data == null)
				{
					data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.MultipleDungeonMgr.GetDungeonID());
				}
				if (data != null)
				{
					num = data.diffType;
				}
			}
			break;
		}
		}
		if (num != -1)
		{
			TDWorldDifficultyObjLevel dataByGroupIdAndDifficultLevel = TDWorldDifficultyObjLevelTable.GetDataByGroupIdAndDifficultLevel(levelParameter, num, 0);
			if (dataByGroupIdAndDifficultLevel == null)
			{
				return TDGameTable.GetDataByDefaultInt("DEFAULT_MONSTER_LEVEL", 1);
			}
			return dataByGroupIdAndDifficultLevel.monsterLevel;
		}
		return 0;
	}

	public static int GetEnemyLevelByTask(int taskId, int levelParameter, int objId, int Index)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		int num = 0;
		if (data != null && data.levelParameter != 0)
		{
			num = GetLevel(BattleEnemyLevelPolicyType.BelptWorldDifficult, data.levelParameter, objId, Index, 0);
		}
		if (num <= 0)
		{
			return GetLevel(BattleEnemyLevelPolicyType.BelptWorldDifficult, levelParameter, objId, Index, 0);
		}
		return num;
	}

	private static int GetLevel(BattleEnemyLevelPolicyType levelType, int levelParameter, int objId, int Index, int taskId)
	{
		switch (levelType)
		{
		case BattleEnemyLevelPolicyType.BelptWorldDifficult:
		{
			int num = AzurWorld.ScanMgr.OnGetScanEntity(objId, Index);
			if (num != 0)
			{
				return num;
			}
			num = AzurWorld.ScanMgr.OnGetScanEntityBoss(objId, Index);
			if (num != 0)
			{
				return num;
			}
			return GetEnemyLevelByWorldLevel(levelParameter);
		}
		case BattleEnemyLevelPolicyType.BelptFix:
			return GetEnemyLevelByRegular(levelParameter);
		case BattleEnemyLevelPolicyType.BelptDungeon:
			return GetEnemyLevelByDungeon(levelParameter);
		case BattleEnemyLevelPolicyType.BelptTask:
			return GetEnemyLevelByTask(taskId, levelParameter, objId, Index);
		default:
			return 0;
		}
	}

	public static int GetPlayableCreateWorldmapId(EnemyGroupUnit groupUnit)
	{
		int result = 0;
		if (groupUnit.GetRunTimeVal<int>("PlayableCreateWorldMapId", out var val))
		{
			result = val;
		}
		return result;
	}

	public static int GetEnemyLevel(int enemyPackId, int objId, int Index, int taskId, int playableCreateWorldmapId)
	{
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		if (data == null)
		{
			return 0;
		}
		int levelPolicy = data.levelPolicy;
		int levelParameter = data.levelParameter;
		if (levelPolicy == 1)
		{
			int worldMapObjectId = ((playableCreateWorldmapId > 0) ? playableCreateWorldmapId : objId);
			levelParameter = ResolveWorldDifficultLevelParameter(data, worldMapObjectId, AzurWorld.Instance.CurWorldId);
		}
		return GetLevel((BattleEnemyLevelPolicyType)levelPolicy, levelParameter, objId, Index, taskId);
	}
}
