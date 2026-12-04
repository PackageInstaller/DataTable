#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public static class MonsterUtility
{
	private static int nowNum = 0;

	private static List<int> monsterTypeOtherList = new List<int>();

	private static List<int> monsterType1List = new List<int>();

	private static List<int> monsterType2List = new List<int>();

	public static MonsterDataAnalysis MonsterDataAnalysis;

	public static bool stopAndKillSpawnMonster = false;

	private const float PI = MathF.PI;

	private const float Deg2Rad = MathF.PI / 180f;

	public static void SetMonsterGM(World world, bool intFlag)
	{
		if (intFlag)
		{
			if (world == null)
			{
				return;
			}
			stopAndKillSpawnMonster = true;
			LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
			if (moduleDataImpl == null)
			{
				return;
			}
			{
				foreach (Entity allMonsterEntity in moduleDataImpl.AllMonsterEntities)
				{
					if (!PawnUtil.IsDead(allMonsterEntity))
					{
						BaseCombatActorComponent component = allMonsterEntity.GetComponent<BaseCombatActorComponent, Game>();
						if (component != null && component.BaseCombatActor != null)
						{
							component.BaseCombatActor.KillActorImmediately(EntityDeathType.SilentRemove, isFromGM: true);
						}
					}
				}
				return;
			}
		}
		stopAndKillSpawnMonster = false;
	}

	public static bool IsBossType(Entity entity)
	{
		if (!PawnUtil.IsMonster(entity))
		{
			return false;
		}
		return IsType(entity, LevelType.Boss);
	}

	public static bool IsGuardNPCType(Entity entity)
	{
		if (!PawnUtil.IsMonster(entity))
		{
			return false;
		}
		return entity.HasTag(48);
	}

	public static bool IsEliteType(Entity entity)
	{
		if (!PawnUtil.IsMonster(entity))
		{
			return false;
		}
		return IsType(entity, LevelType.Elite);
	}

	public static bool IsNormalType(Entity entity)
	{
		if (!PawnUtil.IsMonster(entity))
		{
			return false;
		}
		return IsType(entity, LevelType.Normal);
	}

	public static bool IsType(Entity entity, LevelType aiLevelType)
	{
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null && component.HasInitialized)
		{
			return component.InstanceInfo.LevelType == aiLevelType;
		}
		return false;
	}

	public static LevelType GetMonsterType(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null || !PawnUtil.IsMonster(entity))
		{
			return LevelType.Normal;
		}
		return entity.GetComponent<MonsterInfoComponent, Game>()?.InstanceInfo.LevelType ?? LevelType.Normal;
	}

	public static LevelType GetMonsterType(World world, Entity entity)
	{
		if (entity == null || !PawnUtil.IsMonster(entity))
		{
			return LevelType.Normal;
		}
		if (entity.HasTag(1017))
		{
			return LevelType.Boss;
		}
		if (entity.HasTag(1016))
		{
			return LevelType.Elite;
		}
		return LevelType.Normal;
	}

	public static bool AllAIBehaviorEnable(World world, bool enable)
	{
		if (world == null)
		{
			return false;
		}
		MonsterInstanceComponent singletonComponent = world.GetSingletonComponent<MonsterInstanceComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		foreach (uint item in singletonComponent.MonsterSet)
		{
			Entity entity = world.GetEntity(item);
			if (entity != null)
			{
				IBrain brain = (entity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain();
				if (enable)
				{
					brain?.Restart();
				}
				else
				{
					brain?.Stop();
				}
			}
		}
		return true;
	}

	public static bool PlayerAllyAIBehaviorEnable(World world, Entity playerEntity, bool enable)
	{
		if (world == null)
		{
			return false;
		}
		MonsterInstanceComponent singletonComponent = world.GetSingletonComponent<MonsterInstanceComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		foreach (uint item in singletonComponent.MonsterSet)
		{
			Entity entity = world.GetEntity(item);
			if (entity != null && !TeamUtils.IsHostile(world, playerEntity.ID, item))
			{
				IBrain brain = (entity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain();
				if (enable)
				{
					brain?.Restart();
				}
				else
				{
					brain?.Stop();
				}
			}
		}
		return true;
	}

	public static bool PlayerEnemyAIBehaviorEnable(World world, Entity playerEntity, bool enable)
	{
		if (world == null)
		{
			return false;
		}
		MonsterInstanceComponent singletonComponent = world.GetSingletonComponent<MonsterInstanceComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		foreach (uint item in singletonComponent.MonsterSet)
		{
			Entity entity = world.GetEntity(item);
			if (entity != null && TeamUtils.IsHostile(world, playerEntity.ID, item))
			{
				IBrain brain = (entity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain();
				if (enable)
				{
					brain?.Restart();
				}
				else
				{
					brain?.Stop();
				}
			}
		}
		return true;
	}

	public static void SpawnMonster(World world, MonsterSpawnInfo spawnInfo)
	{
		if (world.IsRunningDedicatedServer())
		{
			if (!LevelUtils.CheckMatchPhase(world, new List<EGameMatchPhaseExtend>
			{
				EGameMatchPhaseExtend.kMatchPhasePrepare,
				EGameMatchPhaseExtend.kMatchPhaseRoundPrepare,
				EGameMatchPhaseExtend.kMatchRoundInProgress,
				EGameMatchPhaseExtend.kMatchPhaseRoundComplete
			}))
			{
				if (world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false) == null)
				{
					Log.Publish($"[Monster]:SpawnMonster Add WaitingSpawnEntity When MatchPhaseBaseComponent Destroy ,spawnInfo:MonsterInstanceId {spawnInfo.MonsterInstanceId},LevelType:{spawnInfo.LevelType} ");
				}
				return;
			}
			if (spawnInfo.LevelType == LevelType.Normal)
			{
				world.GetSingletonComponent<MonsterLifespanComponent>().WaitingSpawnEntity.Enqueue(spawnInfo);
			}
			else
			{
				world.GetSingletonComponent<MonsterLifespanComponent>().WaitingSpawnAtFrameEntity.Enqueue(spawnInfo);
			}
		}
		if (world.IsStandalone)
		{
			world.GetSingletonComponent<MonsterLifespanComponent>().WaitingSpawnStandaloneEntity.Enqueue(spawnInfo);
		}
	}

	public static void StaticMonsterSpawn(World world)
	{
		if (world.IsStandalone)
		{
			return;
		}
		Dictionary<int, MonsterGroupData> dataMap = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData.DataMap;
		if (dataMap == null)
		{
			return;
		}
		EGameMode gameMode = LevelUtils.GetGameMode(world);
		List<float> list = null;
		switch (gameMode)
		{
		case EGameMode.GM_PVE_Tower:
			if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_Tower) is PVETowerStageConfig pVETowerStageConfig)
			{
				list = pVETowerStageConfig.StaticMonsterDensity;
			}
			break;
		case EGameMode.GM_PVE_LITE:
			if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_LITE) is PVEPOIStageConfig pVEPOIStageConfig2)
			{
				list = pVEPOIStageConfig2.StaticMonsterDensity;
			}
			break;
		default:
			if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_POI) is PVEPOIStageConfig pVEPOIStageConfig)
			{
				list = pVEPOIStageConfig.StaticMonsterDensity;
			}
			break;
		}
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig == null)
		{
			return;
		}
		if (list != null)
		{
			foreach (KeyValuePair<int, List<string>> staticAreaMonsterGroup in originalSceneConfig.StaticAreaMonsterGroups)
			{
				float num = ((list.Count < staticAreaMonsterGroup.Key + 1) ? 1f : list[staticAreaMonsterGroup.Key]);
				List<string> list2 = staticAreaMonsterGroup.Value.OrderBy((string x) => Guid.NewGuid()).ToList();
				int num2 = (int)math.ceil((float)list2.Count * num);
				for (int num3 = 0; num3 < num2; num3++)
				{
					string key = list2[num3];
					originalSceneConfig.StaticMonsterGroups.TryGetValue(key, out List<SceneAIConfig> value);
					foreach (SceneAIConfig item in value)
					{
						(int, bool) monsterGroupData = CalculateGroupID(world, item);
						if (monsterGroupData.Item1 != -1)
						{
							SpawnMonsterByGroup(world, item._EventName, dataMap, monsterGroupData, item);
						}
					}
				}
			}
		}
		else
		{
			foreach (List<SceneAIConfig> value2 in originalSceneConfig.StaticMonsterGroups.Values)
			{
				foreach (SceneAIConfig item2 in value2)
				{
					(int, bool) monsterGroupData2 = CalculateGroupID(world, item2);
					if (monsterGroupData2.Item1 != -1)
					{
						SpawnMonsterByGroup(world, item2._EventName, dataMap, monsterGroupData2, item2);
					}
				}
			}
		}
		nowNum = 0;
	}

	public static void DynamicMonsterSpawn(World world, string eventName, float allSpawnTime, bool bSpecificTeam = false, ECamp specificTeam = ECamp.Monster, int monsSpawnPointID = -1)
	{
		Dictionary<int, MonsterGroupData> dataMap = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData.DataMap;
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig == null || !originalSceneConfig.DynamicMonsterGroups.ContainsKey(eventName))
		{
			return;
		}
		foreach (SceneAIConfig item in originalSceneConfig.DynamicMonsterGroups[eventName])
		{
			if (monsSpawnPointID <= 0 || item._MonsSpawnPointID == monsSpawnPointID)
			{
				(int, bool) monsterGroupData = CalculateGroupID(world, item);
				if (monsterGroupData.Item1 != -1)
				{
					SpawnMonsterByGroup(world, eventName, dataMap, monsterGroupData, item, allSpawnTime, bSpecificTeam, bIsDynamicSpawn: true, specificTeam);
				}
			}
		}
		nowNum = 0;
	}

	public static void SpawnMonsterByGroup(World world, string eventName, Dictionary<int, MonsterGroupData> monsterGroupTable, (int, bool) monsterGroupData, SceneAIConfig value, float? allSpawnTime = null, bool bSpecificTeam = false, bool bIsDynamicSpawn = false, ECamp specificTeam = ECamp.Monster)
	{
		if (monsterGroupTable.ContainsKey(monsterGroupData.Item1))
		{
			MonsterGroupData monsterGroupTableData = monsterGroupTable[monsterGroupData.Item1];
			int intervalFrame = CalculateIntervalFrame(world, monsterGroupTableData, allSpawnTime);
			MonsterFormationCreate(world, eventName, value, monsterGroupTableData, intervalFrame, monsterGroupData, bSpecificTeam, bIsDynamicSpawn, specificTeam);
		}
	}

	public static void MonsterFormationCreate(World world, string eventName, SceneAIConfig value, MonsterGroupData monsterGroupTableData, int intervalFrame, (int, bool) monsterGroupData, bool bSpecificTeam = false, bool bIsDynamicSpawn = false, ECamp specificTeam = ECamp.Monster)
	{
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		for (int i = 0; i < monsterGroupTableData.MonsterID.Count; i++)
		{
			for (int j = 0; j < monsterGroupTableData.MonsterNum[i]; j++)
			{
				MonsterInstance monsterInstance = tables.TbMonsterInstance.Get(monsterGroupTableData.MonsterID[i]);
				if (monsterInstance == null || monsterInstance.MonsterTypeId == 0)
				{
					break;
				}
				MonsterType byId = tables.TbMonsterType.GetById(monsterInstance.MonsterTypeId);
				if (byId.BattlePosition == 1)
				{
					monsterType1List.Add(monsterGroupTableData.MonsterID[i]);
				}
				else if (byId.BattlePosition == 2)
				{
					monsterType2List.Add(monsterGroupTableData.MonsterID[i]);
				}
				else
				{
					monsterTypeOtherList.Add(monsterGroupTableData.MonsterID[i]);
				}
			}
		}
		for (int k = 0; k < monsterTypeOtherList.Count; k++)
		{
			SpawnOneMonster(CalcMonsterPos(value._Center.ToFloat3(), value._Rotation.ToFloat3(), value._SpawnRange, k, monsterTypeOtherList.Count, 0, monsterType1List.Count == 0 && monsterType2List.Count == 0), value, world, monsterTypeOtherList[k], value._EventName, world.CommandFrame + (uint)(intervalFrame * nowNum), monsterGroupData, bSpecificTeam, bIsDynamicSpawn, specificTeam, (LevelType)value._MonsterLevelType);
			nowNum++;
		}
		monsterTypeOtherList.Clear();
		for (int l = 0; l < monsterType1List.Count; l++)
		{
			SpawnOneMonster(CalcMonsterPos(value._Center.ToFloat3(), value._Rotation.ToFloat3(), value._SpawnRange, l, monsterType1List.Count, 1, monsterTypeOtherList.Count == 0 && monsterType2List.Count == 0), value, world, monsterType1List[l], value._EventName, world.CommandFrame + (uint)(intervalFrame * nowNum), monsterGroupData, bSpecificTeam, bIsDynamicSpawn, specificTeam, (LevelType)value._MonsterLevelType);
			nowNum++;
		}
		monsterType1List.Clear();
		for (int m = 0; m < monsterType2List.Count; m++)
		{
			SpawnOneMonster(CalcMonsterPos(value._Center.ToFloat3(), value._Rotation.ToFloat3(), value._SpawnRange, m, monsterType2List.Count, 2, monsterTypeOtherList.Count == 0 && monsterType1List.Count == 0), value, world, monsterType2List[m], value._EventName, world.CommandFrame + (uint)(intervalFrame * nowNum), monsterGroupData, bSpecificTeam, bIsDynamicSpawn, specificTeam, (LevelType)value._MonsterLevelType);
			nowNum++;
		}
		monsterType2List.Clear();
	}

	public static void MonsterGroupSpawnOnce(World world, LevelModuleDataImpl_Ai subModuleImpl, string eventName, uint stageIndex)
	{
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig == null || !originalSceneConfig.GroupSpawnPointData.TryGetValue(eventName, out SceneAIGroupConfig value))
		{
			return;
		}
		uint num = value._StageLimitList[(int)stageIndex];
		if (subModuleImpl.MonsterGroupEntityCount.TryGetValue(eventName, out var value2))
		{
			num -= value2;
		}
		if (num == 0 || value._StageSpawnWeightList == null || value._StageSpawnIDList.Count <= stageIndex || value._StageSpawnWeightList == null || value._StageSpawnWeightList.Count <= stageIndex)
		{
			return;
		}
		List<int> list = value._StageSpawnIDList[(int)stageIndex];
		List<uint> weightList = value._StageSpawnWeightList[(int)stageIndex];
		if (!originalSceneConfig.DynamicMonsterGroups.TryGetValue(eventName, out List<SceneAIConfig> value3))
		{
			return;
		}
		List<SceneAIConfig> list2 = new List<SceneAIConfig>();
		foreach (SceneAIConfig item in value3)
		{
			if (list.Contains(item._MonsSpawnPointID))
			{
				list2.Add(item);
			}
		}
		SpawnMonsterByListData(CalcCurrentNeedSpawnMonsterList(list2, weightList, subModuleImpl, world, (int)num, eventName), world, eventName, world.CommandFrame);
	}

	public static void SpawnMonsterByListData(List<(int, (int, bool), SceneAIConfig)> monsterDataList, World world, string eventName, uint targetCommandFrame)
	{
		foreach (var monsterData in monsterDataList)
		{
			SpawnOneMonster(monsterData.Item3, world, monsterData.Item1, eventName, targetCommandFrame, monsterData.Item2, bSpecificTeam: false, isDynamicSpawn: false, ECamp.Monster, (LevelType)monsterData.Item3._MonsterLevelType);
		}
	}

	public static List<(int, (int, bool), SceneAIConfig)> CalcCurrentNeedSpawnMonsterList(List<SceneAIConfig> aiConfigList, List<uint> weightList, LevelModuleDataImpl_Ai subModuleImpl, World world, int maxMonsterCount, string eventName)
	{
		List<(int, (int, bool), SceneAIConfig)> list = new List<(int, (int, bool), SceneAIConfig)>();
		int num = maxMonsterCount;
		Dictionary<int, MonsterGroupData> dataMap = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData.DataMap;
		List<int> list2 = new List<int>();
		List<uint> list3 = new List<uint>();
		uint num2 = 0u;
		for (int i = 0; i < aiConfigList.Count; i++)
		{
			list2.Add(i + 1);
			list3.Add(weightList[i]);
			num2 += weightList[i];
		}
		if (list2.Count == 0)
		{
			return list;
		}
		List<int> list4 = new List<int>();
		List<uint> list5 = new List<uint>();
		foreach (int item2 in list2)
		{
			list4.Add(item2);
		}
		foreach (uint item3 in list3)
		{
			list5.Add(item3);
		}
		uint num3 = num2;
		while (num > 0)
		{
			if (list4.Count == 0)
			{
				foreach (int item4 in list2)
				{
					list4.Add(item4);
				}
				foreach (uint item5 in list3)
				{
					list5.Add(item5);
				}
				num3 = num2;
			}
			int num4 = (int)RandomUtil.worldRandomUint(0u, num3);
			int num5 = 0;
			foreach (uint item6 in list5)
			{
				num5++;
				num4 -= (int)item6;
				if (num4 <= 0)
				{
					num3 -= item6;
					break;
				}
			}
			int num6 = list4[num5 - 1];
			list4.RemoveAt(num5 - 1);
			list5.RemoveAt(num5 - 1);
			SceneAIConfig sceneAIConfig = aiConfigList[num6 - 1];
			(int, bool) item = CalculateGroupID(world, sceneAIConfig);
			MonsterGroupData monsterGroupData = dataMap[item.Item1];
			for (int j = 0; j < monsterGroupData.MonsterID.Count; j++)
			{
				if (num <= 0)
				{
					break;
				}
				int num7 = System.Math.Min(num, monsterGroupData.MonsterNum[j]);
				num -= num7;
				if (subModuleImpl.MonsterGroupEntityCount.TryGetValue(eventName, out var value))
				{
					subModuleImpl.MonsterGroupEntityCount[eventName] = value + (uint)num7;
				}
				else
				{
					subModuleImpl.MonsterGroupEntityCount[eventName] = (uint)num7;
				}
				for (int k = 0; k < num7; k++)
				{
					list.Add((monsterGroupData.MonsterID[j], item, sceneAIConfig));
				}
			}
		}
		return list;
	}

	private static void SpawnOneMonster(float3 position, SceneAIConfig aiConfig, World world, int monsterInstanceID, string eventName, uint targetCommandFrame, (int, bool) monsterGroupData, bool bSpecificTeam = false, bool isDynamicSpawn = false, ECamp specificTeam = ECamp.Monster, LevelType levelType = LevelType.Normal, bool isStandaloneMonster = false)
	{
		world.GetService<INavMeshService>(EServiceType.ServiceExtend7).GetClosePoint(ref position);
		float3 spawnEuler = new float3(aiConfig._Rotation.x, aiConfig._Rotation.y, aiConfig._Rotation.z);
		float3 combatDestination = aiConfig._MonsterGoWarPoint.ToFloat3();
		if (combatDestination.x == 0f && combatDestination.y == 0f && combatDestination.z == 0f)
		{
			combatDestination = AIUtility.InvalidLocation;
		}
		string empty = string.Empty;
		MonsterSpawnInfo monsterSpawnInfo = new MonsterSpawnInfo(position, spawnEuler, monsterInstanceID, monsterGroupData.Item1, combatDestination, aiConfig._MonsterGoWarRotation.ToFloat3(), empty, ECamp.Monster, aiConfig._TauntMultiplier, aiConfig._PatrolLineID, 0, aiConfig._bHatredInherit, startActionImmediately: true, isStandaloneMonster, isDynamicSpawn, aiConfig.PerceptionType, levelType);
		monsterSpawnInfo.SpawnEventName = eventName;
		monsterSpawnInfo.bStaticSpawnPoint = aiConfig._bStaticSpawnPoint;
		monsterSpawnInfo.team = aiConfig.team;
		monsterSpawnInfo.camp = aiConfig.camp;
		monsterSpawnInfo.bSpecialConfig = monsterGroupData.Item2;
		MonsterSpawnInfo spawnInfo = monsterSpawnInfo;
		if (bSpecificTeam)
		{
			spawnInfo.FactionTeam = specificTeam;
		}
		EntitySpawnUtil.SpawnMonsterEntity(world, spawnInfo);
	}

	private static void SpawnOneMonster(SceneAIConfig aiConfig, World world, int monsterInstanceID, string eventName, uint targetCommandFrame, (int, bool) monsterGroupData, bool bSpecificTeam = false, bool isDynamicSpawn = false, ECamp specificTeam = ECamp.Monster, LevelType mlevelType = LevelType.Normal, bool isStandaloneMonster = false)
	{
		float3 float5 = new float3(aiConfig._Center.x, aiConfig._Center.y, aiConfig._Center.z);
		float3 float6 = new float3(RandomUtil.worldRandomFloat(0f, aiConfig._SpawnRange), 0f, RandomUtil.worldRandomFloat(0f, aiConfig._SpawnRange));
		float3 position = float5 + float6;
		bool bSpecificTeam2 = bSpecificTeam;
		bool isDynamicSpawn2 = isDynamicSpawn;
		bool isStandaloneMonster2 = isStandaloneMonster;
		SpawnOneMonster(position, aiConfig, world, monsterInstanceID, eventName, targetCommandFrame, monsterGroupData, bSpecificTeam2, isDynamicSpawn2, specificTeam, mlevelType, isStandaloneMonster2);
	}

	private static int CalculateIntervalFrame(World world, MonsterGroupData monsterGroupTableData, float? allSpawnTime)
	{
		if (!allSpawnTime.HasValue)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in monsterGroupTableData.MonsterNum)
		{
			num += item;
		}
		return (int)(allSpawnTime / (float)num / world.ConstantCommandFrameInterval).Value;
	}

	public static (int, bool) CalculateGroupID(World world, SceneAIConfig aiConfig)
	{
		int num = aiConfig._MonsterGroupID;
		Dictionary<int, MonsterGroupType> dataMap = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupType.DataMap;
		if (aiConfig._MonsterGroupID == -1)
		{
			if (aiConfig._MonsterGroupTypeID != -1)
			{
				int num2 = 0;
				if (dataMap.ContainsKey(aiConfig._MonsterGroupTypeID))
				{
					for (int i = 0; i < dataMap[aiConfig._MonsterGroupTypeID].Weights.Count; i++)
					{
						num2 += dataMap[aiConfig._MonsterGroupTypeID].Weights[i];
					}
					int num3 = RandomUtil.worldRandomInt(0, num2);
					if (dataMap[aiConfig._MonsterGroupTypeID].Weights.Count != dataMap[aiConfig._MonsterGroupTypeID].GroupID.Count)
					{
						return (-1, false);
					}
					for (int j = 0; j < dataMap[aiConfig._MonsterGroupTypeID].Weights.Count; j++)
					{
						num3 -= dataMap[aiConfig._MonsterGroupTypeID].Weights[j];
						if (num3 <= 0)
						{
							num = dataMap[aiConfig._MonsterGroupTypeID].GroupID[j];
							break;
						}
					}
				}
			}
		}
		else if (aiConfig._MonsterGroupTypeID != -1 && dataMap.ContainsKey(aiConfig._MonsterGroupTypeID) && !dataMap[aiConfig._MonsterGroupTypeID].GroupID.Contains(aiConfig._MonsterGroupID))
		{
			return (-1, false);
		}
		if (num == -1)
		{
			Dictionary<LevelType, List<int>> dictionary = null;
			switch (LevelUtils.GetGameMode(world))
			{
			case EGameMode.GM_PVE_Tower:
				if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_Tower) is PVETowerStageConfig pVETowerStageConfig)
				{
					dictionary = pVETowerStageConfig.CommonMonsterConfig;
					_ = pVETowerStageConfig.Id;
				}
				break;
			case EGameMode.GM_PVE_LITE:
				if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_LITE) is PVEPOIStageConfig pVEPOIStageConfig2)
				{
					dictionary = pVEPOIStageConfig2.CommonMonsterConfig;
					_ = pVEPOIStageConfig2.Id;
				}
				break;
			default:
				if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_POI) is PVEPOIStageConfig pVEPOIStageConfig)
				{
					dictionary = pVEPOIStageConfig.CommonMonsterConfig;
					_ = pVEPOIStageConfig.Id;
				}
				break;
			}
			if (dictionary == null)
			{
				return (num, false);
			}
			if (dictionary.TryGetValue((LevelType)aiConfig._MonsterLevelType, out var value))
			{
				int num4 = RandomUtil.worldRandomInt(0, value.Count);
				for (int k = 0; k < value.Count; k++)
				{
					if (num4 == k)
					{
						return (value[num4], true);
					}
				}
			}
		}
		_ = -1;
		return (num, false);
	}

	public static int GetExp(Entity monsterEntity)
	{
		int result = 0;
		if (monsterEntity != null && PawnUtil.IsMonster(monsterEntity))
		{
			MonsterInfoComponent component = monsterEntity.GetComponent<MonsterInfoComponent>();
			if (component != null && component.InstanceInfo != null)
			{
				result = component.InstanceInfo.Exp;
			}
		}
		return result;
	}

	public static float3 CalcMonsterPos(float3 position, float3 rotation, float spawnRange, int currentIndex, int totalCount, int monsterPosType, bool pureType = false)
	{
		int num = currentIndex + 1;
		float num2 = 0f;
		float num3 = 0.25f;
		int num4 = 1;
		float num5 = 1.5f;
		float num6 = 1f;
		float3 zero = float3.zero;
		switch (monsterPosType)
		{
		case 1:
			num4 = 1;
			break;
		case 2:
			num4 = -1;
			break;
		default:
			position += zero;
			return position;
		}
		int num7 = math.min((int)(spawnRange * 2f / num5), totalCount);
		bool flag = num7 % 2 == 0;
		if (totalCount > num7 * 2)
		{
			num7 = totalCount / 2 + ((totalCount % 2 != 0) ? 1 : 0);
			flag = num7 % 2 == 0;
		}
		float num8;
		if (num <= num7)
		{
			num8 = (num3 + num6) * (float)num4;
		}
		else
		{
			num8 = (num3 + num6 * 2f) * (float)num4;
			num -= num7;
			num7 = totalCount - num7;
			flag = num7 % 2 == 0;
		}
		int num9 = num7 / 2 + ((!flag) ? 1 : 0);
		num2 = ((!flag) ? 0f : (num5 / 2f));
		num5 = spawnRange * 2f / (float)num7;
		float num10 = num2 * (float)((num - num9 > 0) ? 1 : (-1)) + (float)(num - num9 - ((flag && num - num9 > 0) ? 1 : 0)) * num5;
		zero = new float3(math.cos(rotation.y * (MathF.PI / 180f)) * num10 + math.sin(rotation.y * (MathF.PI / 180f)) * num8, 0f, math.sin(rotation.y * (MathF.PI / 180f)) * num10 + math.cos(rotation.y * (MathF.PI / 180f)) * num8);
		position += zero;
		return position;
	}

	public static void MonsterAddPassiveSkill(World world, bool add, LevelModuleDataImpl_Ai subModuleImpl, int skillGroupId, string eventName)
	{
		Dictionary<int, List<uint>> eventMonsterEntityIdDic = subModuleImpl.GetEventMonsterEntityIdDic(eventName);
		if (eventMonsterEntityIdDic != null)
		{
			foreach (KeyValuePair<int, List<uint>> item in eventMonsterEntityIdDic)
			{
				foreach (uint item2 in item.Value)
				{
					if (add)
					{
						PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
						passiveGroupFromParams.CasterEntityId = item2;
						passiveGroupFromParams.TargetEntityID = item2;
						passiveGroupFromParams.PassiveGroupID = skillGroupId;
						PassiveGroupFromParams pParams = passiveGroupFromParams;
						PassiveSkillUtils.AddPassiveSkillGroup(world, pParams);
					}
					else
					{
						PassiveSkillUtils.RemovePassiveSKill(world, item2, item2, skillGroupId);
					}
				}
			}
		}
		MonsterLifespanComponent singletonComponent = world.GetSingletonComponent<MonsterLifespanComponent>();
		if (singletonComponent.MonsterExtraPassiveSkillList.TryGetValue(eventName, out List<int> value))
		{
			if (!value.Contains(skillGroupId) & add)
			{
				value.Add(skillGroupId);
			}
			else if (!add)
			{
				value.Remove(skillGroupId);
			}
		}
		else if (add)
		{
			singletonComponent.MonsterExtraPassiveSkillList[eventName] = new List<int> { skillGroupId };
		}
	}

	public static void ProcessListenTurretHealthRate(World world, Entity turretEntity, float hpRate)
	{
		int uniqueID = turretEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI)?.CheckTurretHpRate(uniqueID, hpRate);
	}

	public static void ProcessListenTurretArmorRate(World world, Entity turretEntity, float hpRate)
	{
		int uniqueID = turretEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI)?.CheckTurretArmorRate(uniqueID, hpRate);
	}

	public static void ProcessListenTurretAttackedWhileBuffed(World world, Entity turretEntity, Entity casterEntity)
	{
		LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI)?.CheckTurretAttackedWhileBuffList(turretEntity, casterEntity);
	}

	public static void ProcessTurretHealthThreshold(World world, Entity turretEntity, float health, uint casterGroup = 0u)
	{
		int num = -1;
		int num2 = 0;
		TurretAvatarInfoComponent component = turretEntity.GetComponent<TurretAvatarInfoComponent, Game>();
		int uniqueID = component.UniqueID;
		Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(world).GetTurretConfig(uniqueID);
		if (turretConfig != null)
		{
			for (int i = (int)component.HealthThresholdIndex; i < turretConfig.HealthThreshold.Count; i++)
			{
				if (health <= (float)turretConfig.HealthThreshold[i])
				{
					num = i;
					num2 += turretConfig.HealthThresholdScore[i];
				}
			}
		}
		if (num < 0)
		{
			return;
		}
		component.HealthThresholdIndex = (uint)(num + 1);
		if ((world.IsStandalone || world.IsRunningClient()) && health > 0f)
		{
			if (turretEntity.GetEntityActor<IEntityActor>() is ISocketActor socketActor && socketActor.TryGetSocketPosition("Root", out var position))
			{
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXIndexId = 491404;
				oneObject.Scale = new float3(1f, 1f, 1f);
				oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = turretEntity.ID);
				oneObject.Position = position;
				oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.LifeSpan
				};
				VFXUtils.SpawnAsyncVFX(world, oneObject);
			}
			Entity entity = world.GetEntity(world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId);
			if (entity != null && TeamUtils.IsHostile(world, turretEntity, entity))
			{
				world.GetService<IMessageSystem>("MessageService").DoBroadCast(31010u, 1802);
			}
		}
		if (world.IsStandalone || (world.IsRunningDedicatedServer() && num2 > 0))
		{
			world.GetSingletonComponent<GameStateComponent>().AddTeamPoints(world, casterGroup, EExpObtainChannel.TurretArmor, num2);
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(3203u, casterGroup, num2, EEnterBackPackWay.TurretArmor);
		}
	}

	public static List<uint>? GetMonsterEntityIdByEventName(World world, string eventName)
	{
		LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			return null;
		}
		if (moduleDataImpl.AllMonsterID.TryGetValue(eventName, out Dictionary<int, List<uint>> value))
		{
			List<uint> list = new List<uint>();
			{
				foreach (KeyValuePair<int, List<uint>> item in value)
				{
					list.AddRange(item.Value);
				}
				return list;
			}
		}
		return null;
	}

	public static int DestroyAllEnemyMonster(World world)
	{
		LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			return 0;
		}
		int num = 0;
		foreach (Entity allMonsterEntity in moduleDataImpl.AllMonsterEntities)
		{
			if (allMonsterEntity != null)
			{
				CombatActor combatActor = PawnUtil.GetCombatActor(allMonsterEntity);
				if (combatActor != null && TeamUtils.GetTeamCamp(world, allMonsterEntity) != ECamp.Player)
				{
					num++;
					combatActor.KillActorImmediately();
				}
			}
		}
		return num;
	}

	public static int SpawnMonsterGroupAtEventLocations(World world, string eventName, int monsterGroupId, int limitCount)
	{
		Dictionary<int, MonsterGroupData> dataMap = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData.DataMap;
		if (!dataMap.ContainsKey(monsterGroupId))
		{
			return 0;
		}
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig == null)
		{
			return 0;
		}
		int num = 0;
		if (originalSceneConfig.DynamicMonsterGroups.TryGetValue(eventName, out List<SceneAIConfig> value))
		{
			foreach (SceneAIConfig item in value)
			{
				if (num >= limitCount)
				{
					return num;
				}
				SpawnMonsterByGroup(world, eventName, dataMap, (monsterGroupId, false), item, null, bSpecificTeam: false, bIsDynamicSpawn: true);
				num++;
			}
		}
		return num;
	}
}
