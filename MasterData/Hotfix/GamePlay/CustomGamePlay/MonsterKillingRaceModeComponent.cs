#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using UnityEngine;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ResetSingletonRound]
public class MonsterKillingRaceModeComponent : BaseComponent
{
	[DontSerialize]
	public List<MonsterKillStageData> MissionData = new List<MonsterKillStageData>();

	[DontSerialize]
	public int ZakoSpawnCount;

	[DontSerialize]
	public int NormalSpawnCount;

	[DontSerialize]
	public int EliteSpawnCount;

	public int RestStageInterval;

	public List<float> BattleTime = new List<float>();

	[DontSerialize]
	public List<float> ResetTime = new List<float>();

	[DontSerialize]
	public List<int> MarkEarlyResetRound = new List<int>();

	public float NextBattleStageTime;

	public float CurrentRestStageTime;

	public long CurrentMissionId;

	public float CurrentFinishTime;

	public int CurrentRound;

	public int MaxRound;

	public float NextSpawnMonsterTime;

	public MonsterKillStageEnum CurrentStage;

	public override void OnReset()
	{
		MissionData.Clear();
		ZakoSpawnCount = 0;
		NormalSpawnCount = 0;
		EliteSpawnCount = 0;
		RestStageInterval = 0;
		BattleTime.Clear();
		ResetTime.Clear();
		MarkEarlyResetRound.Clear();
		NextBattleStageTime = 0f;
		CurrentMissionId = 0L;
		CurrentRound = 0;
		MaxRound = 0;
		NextSpawnMonsterTime = 0f;
		CurrentStage = MonsterKillStageEnum.None;
	}

	public void SetMonsterKillingRaceData(World world)
	{
		MissionData.Clear();
		uint net_BattleMapID = world.GetSingletonComponent<GameFaceDataComponent>().Net_BattleMapID;
		LevelPVEMonsterKill levelPVEMonsterKill = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelPVEMonsterKill.Get((int)net_BattleMapID);
		if (levelPVEMonsterKill == null)
		{
			Log.Error($"[MonsterKillingRaceModeComponent] 地图：{net_BattleMapID}配置不存在 请配置LevelPVEMonsterKill表格里的内容，关卡暂时默认使用第一关配置！");
			levelPVEMonsterKill = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelPVEMonsterKill.DataList[0];
		}
		RestStageInterval = levelPVEMonsterKill.RestStageInterval;
		if (levelPVEMonsterKill.MissionId.Count == 0)
		{
			Log.Error($"[MonsterKillingRaceModeComponent] 地图：{net_BattleMapID} 任务配置为空不存在 请配置LevelPVEMonsterKill表格里MissionId的内容！");
		}
		MaxRound = levelPVEMonsterKill.MissionId.Count;
		Dictionary<int, List<MonsterKillBossConfig>> dictionary = new Dictionary<int, List<MonsterKillBossConfig>>();
		int[][] bossConfig = levelPVEMonsterKill.BossConfig;
		foreach (int[] array in bossConfig)
		{
			if (array.Length >= 3)
			{
				int key = array[0];
				int index = array[1];
				int configIndex = array[2];
				MonsterKillBossConfig item = new MonsterKillBossConfig
				{
					Index = index,
					ConfigIndex = configIndex
				};
				if (dictionary.TryGetValue(key, out var value))
				{
					value.Add(item);
					continue;
				}
				dictionary.Add(key, new List<MonsterKillBossConfig> { item });
			}
		}
		for (int j = 0; j < levelPVEMonsterKill.MissionId.Count; j++)
		{
			if (dictionary.TryGetValue(j + 1, out var value2))
			{
				value2.Sort((MonsterKillBossConfig a, MonsterKillBossConfig b) => a.ConfigIndex.CompareTo(b.ConfigIndex));
			}
			MonsterKillStageData item2 = new MonsterKillStageData
			{
				MissionId = GetValueOrDefault(levelPVEMonsterKill.MissionId, j, 0L),
				BattleTimeLimit = GetValueOrDefault(levelPVEMonsterKill.BattleTimeLimit, j, 10),
				MonsterRefreshInterval = GetValueOrDefault(levelPVEMonsterKill.MonsterRefreshInterval, j, 3f),
				MonsterPresentMaxCount = GetValueOrDefault(levelPVEMonsterKill.MonsterPresentMaxCount, j, 10),
				ZakoCount = GetValueOrDefault(levelPVEMonsterKill.ZakoCount, j, 10),
				NormalCount = GetValueOrDefault(levelPVEMonsterKill.NormalCount, j, 10),
				EliteCount = GetValueOrDefault(levelPVEMonsterKill.EliteCount, j, 10),
				BossConfig = value2
			};
			MissionData.Add(item2);
		}
		Log.Publish($"[MonsterKillingRaceModeComponent] 地图：{levelPVEMonsterKill.MapId} 配置设置成功");
	}

	public MonsterKillStageData? GetCurrentLevelMissionData()
	{
		if (CurrentRound == 0)
		{
			return null;
		}
		if (MissionData == null || MissionData.Count < CurrentRound)
		{
			return null;
		}
		return MissionData[CurrentRound - 1];
	}

	public bool CheckSuccessOrNextRestTime()
	{
		return CurrentRound >= MissionData.Count;
	}

	public bool CheckBattleLimitTime(World world)
	{
		MonsterKillStageData? currentLevelMissionData = GetCurrentLevelMissionData();
		if (!currentLevelMissionData.HasValue)
		{
			return false;
		}
		if (CurrentStage != MonsterKillStageEnum.Battle)
		{
			return false;
		}
		return world.CommandFrameTime > NextBattleStageTime + currentLevelMissionData.Value.BattleTimeLimit;
	}

	public void MarkEarlyEndStage()
	{
		if (CurrentRound > 0)
		{
			MarkEarlyResetRound.Add(CurrentRound);
		}
	}

	public void ActiveNextLevelMission(World world)
	{
		CurrentRound++;
		ActiveLevelMission(world);
		ChangeStage(world, MonsterKillStageEnum.Battle);
		NextBattleStageTime = world.CommandFrameTime;
		if (CurrentRestStageTime > 0f)
		{
			ResetTime.Add(world.CommandFrameTime - CurrentRestStageTime);
		}
		Log.Publish($"[MonsterKillingRaceModeComponent] 进入回合{CurrentRound}战斗阶段！");
		MonsterKillStageData? currentLevelMissionData = GetCurrentLevelMissionData();
		if (currentLevelMissionData.HasValue)
		{
			CurrentFinishTime = NextBattleStageTime + currentLevelMissionData.Value.BattleTimeLimit;
			if (ReliableMsgManager.Alloc(ReliableEventIndex<S2CMonsterKillRaceModeBattleStageReliableMsg>.Index) is S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg)
			{
				s2CMonsterKillRaceModeBattleStageReliableMsg.CurrentRound = CurrentRound;
				s2CMonsterKillRaceModeBattleStageReliableMsg.LevelMissionId = currentLevelMissionData.Value.MissionId;
				s2CMonsterKillRaceModeBattleStageReliableMsg.StartTime = NextBattleStageTime;
				s2CMonsterKillRaceModeBattleStageReliableMsg.FinishTime = CurrentFinishTime;
				ReliableEventUtil.ServerSendReliableEvent(world, s2CMonsterKillRaceModeBattleStageReliableMsg);
			}
		}
		else
		{
			Log.Error("[MonsterKillingRaceModeComponent] 可靠包错误，任务数据为空");
		}
	}

	public void EnterRestStage(World world)
	{
		CurrentRestStageTime = world.CommandFrameTime;
		CurrentMissionId = 0L;
		float currentUseTime = CalcUseTime(world);
		ChangeStage(world, MonsterKillStageEnum.Rest);
		NextBattleStageTime = world.CommandFrameTime + (float)RestStageInterval;
		CurrentFinishTime = (CheckSuccessOrNextRestTime() ? (-1f) : NextBattleStageTime);
		Log.Publish($"[MonsterKillingRaceModeComponent] 进入回合{CurrentRound}休息阶段，下次战斗开始时间为:{NextBattleStageTime}");
		MonsterUtility.DestroyAllEnemyMonster(world);
		if (ReliableMsgManager.Alloc(ReliableEventIndex<S2CMonsterKillRaceModeRestStageReliableMsg>.Index) is S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.CurrentUseTime = currentUseTime;
			s2CMonsterKillRaceModeRestStageReliableMsg.TotalTime = CalcTotalUseBattleTime();
			s2CMonsterKillRaceModeRestStageReliableMsg.RestTimeInterval = RestStageInterval;
			s2CMonsterKillRaceModeRestStageReliableMsg.FinishTime = CurrentFinishTime;
			ReliableEventUtil.ServerSendReliableEvent(world, s2CMonsterKillRaceModeRestStageReliableMsg);
		}
	}

	public float CalcUseTime(World world)
	{
		float num = world.CommandFrameTime - NextBattleStageTime;
		BattleTime.Add(num);
		return num;
	}

	public float CalcTotalUseBattleTime()
	{
		float num = 0f;
		foreach (float item in BattleTime)
		{
			num += item;
		}
		return num;
	}

	public float CalcTotalUseRestTime()
	{
		float num = 0f;
		foreach (float item in ResetTime)
		{
			num += item;
		}
		return num;
	}

	private void ChangeStage(World world, MonsterKillStageEnum newStage)
	{
		CurrentStage = newStage;
		world.GetService<IMessageSystem>("MessageService").DoBroadCast(3400u, CurrentStage);
		Log.Publish($"[MonsterKillingRaceModeComponent] 切换新阶段：{CurrentRound}");
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		switch (newStage)
		{
		case MonsterKillStageEnum.Battle:
		{
			foreach (RoleStatisDetail value3 in singletonComponent.RoleStatisDict.Values)
			{
				if (!value3.StagePlayerStatisDic.TryGetValue(CurrentRound, out StagePlayerStatis value2))
				{
					value2 = new StagePlayerStatis();
					value2.smId = (uint)CurrentRound;
					(value2.rangeMin, value2.rangeMax) = GameStatisUtils.GetSettleDownStageScoreRange(world);
					value3.StagePlayerStatisDic.Add(CurrentRound, value2);
				}
			}
			break;
		}
		case MonsterKillStageEnum.Rest:
		{
			foreach (RoleStatisDetail value4 in singletonComponent.RoleStatisDict.Values)
			{
				if (!value4.StagePlayerStatisDic.TryGetValue(CurrentRound, out StagePlayerStatis value))
				{
					value = new StagePlayerStatis();
					value.smId = (uint)CurrentRound;
					(float, float) settleDownStageScoreRange = GameStatisUtils.GetSettleDownStageScoreRange(world);
					value.rangeMin = settleDownStageScoreRange.Item1;
					value.rangeMax = settleDownStageScoreRange.Item2;
					value.score = 0f;
					value4.StagePlayerStatisDic.Add(CurrentRound, value);
				}
				value.isPass = true;
				int num = CurrentRound - 1;
				if (BattleTime.Count > num)
				{
					float num2 = BattleTime[num] * 1000f;
					value.passTime = (int)num2;
				}
			}
			break;
		}
		}
	}

	public void ClearLastData()
	{
		EliteSpawnCount = 0;
		NormalSpawnCount = 0;
		ZakoSpawnCount = 0;
		NextSpawnMonsterTime = 0f;
	}

	private void ActiveLevelMission(World world)
	{
		MonsterKillStageData? currentLevelMissionData = GetCurrentLevelMissionData();
		if (!currentLevelMissionData.HasValue)
		{
			Log.Error($"[MonsterKillingRaceModeComponent] 当前回合没有任务配置！CurrentRound:{CurrentRound}");
			return;
		}
		Log.Publish($"[MonsterKillingRaceModeComponent] 启动下一回合！CurrentRound:{CurrentRound} missionId：{currentLevelMissionData.Value.MissionId}");
		CurrentMissionId = currentLevelMissionData.Value.MissionId;
		LevelMissionUtils.CreateLevelMissionData(world, currentLevelMissionData.Value.MissionId, _isInsertMission: false);
	}

	public void SpawnMonsterByEvent(World world)
	{
		MonsterKillStageData? currentLevelMissionData = GetCurrentLevelMissionData();
		if (currentLevelMissionData.HasValue)
		{
			MonsterKillStageData value = currentLevelMissionData.Value;
			LevelMissionData levelMissionDataByMissionId = world.GetSingletonComponent<LevelMissionComponent>().GetLevelMissionDataByMissionId(value.MissionId);
			if (levelMissionDataByMissionId == null)
			{
				NextSpawnMonsterTime = world.CommandFrameTime + 1f;
				return;
			}
			LevelMissionConditionBaseGroup levelMissionConditionGroup = levelMissionDataByMissionId.GetLevelMissionConditionGroup(1);
			if (levelMissionConditionGroup == null || levelMissionConditionGroup.ConditionBaseList.Count == 0)
			{
				NextSpawnMonsterTime = world.CommandFrameTime + 1f;
				Log.Error($"[MonsterKillingRaceModeComponent] 任务没有胜利条件？！！dataMissionId：{value.MissionId}");
				return;
			}
			LevelMissionConditionBase levelMissionConditionBase = levelMissionConditionGroup.ConditionBaseList[0];
			if (levelMissionConditionBase == null)
			{
				NextSpawnMonsterTime = world.CommandFrameTime + 1f;
				Log.Error($"[MonsterKillingRaceModeComponent] 任务组条件不存在！！dataMissionId：{value.MissionId}");
				return;
			}
			if (levelMissionConditionBase.ConditionXls.EvnetNameParam.Count == 0)
			{
				Log.Error($"[MonsterKillingRaceModeComponent] 任务组EventName不存在！！dataMissionId：{value.MissionId} levelMissionId:{levelMissionConditionBase.Id}");
				return;
			}
			string text = levelMissionConditionBase.ConditionXls.EvnetNameParam[0];
			int allTargetNum = levelMissionDataByMissionId.GetAllTargetNum();
			if (allTargetNum == 0)
			{
				Log.Error($"[MonsterKillingRaceModeComponent] 任务目标为0？data.MissionId:{value.MissionId}");
				NextSpawnMonsterTime = world.CommandFrameTime + value.MonsterRefreshInterval * 100f;
				return;
			}
			int num = allTargetNum - EliteSpawnCount - NormalSpawnCount - ZakoSpawnCount;
			if (num == 0)
			{
				Log.Publish($"[MonsterKillingRaceModeComponent] 任务目标为已完成!将刷新时间延长到1000秒以后，避免反复刷新 MissionId:{value.MissionId} targetNum：{allTargetNum} EliteSpawnCount：{EliteSpawnCount} NormalSpawnCount:{NormalSpawnCount} ZakoSpawnCount:{ZakoSpawnCount}");
				NextSpawnMonsterTime = world.CommandFrameTime + 1000f;
				return;
			}
			int num2 = 0;
			num2 = (GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI).DynamicMonsterGroups.TryGetValue(text, out List<SceneAIConfig> value2) ? value2.Count : 0);
			if (num2 == 0)
			{
				Log.Error($"[MonsterKillingRaceModeComponent] 任务eventName未有刷怪点？targetEventName：{text} data.MissionId:{value.MissionId}");
				NextSpawnMonsterTime = world.CommandFrameTime + value.MonsterRefreshInterval * 100f;
				return;
			}
			List<uint> monsterEntityIdByEventName = MonsterUtility.GetMonsterEntityIdByEventName(world, text);
			num = ((monsterEntityIdByEventName == null) ? math.min(num, value.MonsterPresentMaxCount) : math.min(num, math.max(0, value.MonsterPresentMaxCount - monsterEntityIdByEventName.Count)));
			if (num <= 0)
			{
				NextSpawnMonsterTime = world.CommandFrameTime + 1f;
				return;
			}
			num = math.min(num, num2);
			Dictionary<LevelType, List<int>> dictionary = null;
			if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_LITE) is PVEPOIStageConfig pVEPOIStageConfig)
			{
				dictionary = pVEPOIStageConfig.CommonMonsterConfig;
			}
			if (dictionary == null)
			{
				Log.Error("[MonsterKillingRaceModeComponent] PVEStageConfig_POI 通用怪物栏未配置，请检查");
				return;
			}
			Dictionary<int, MonsterGroupData> dataMap = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData.DataMap;
			for (int i = 0; i < num; i++)
			{
				(LevelType, int) randomMonsterType = GetRandomMonsterType(dictionary);
				LevelType item = randomMonsterType.Item1;
				int item2 = randomMonsterType.Item2;
				MonsterGroupData monsterGroupData = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterGroupData.Get(item2);
				if (monsterGroupData == null)
				{
					Log.Error($"[MonsterKillingRaceModeComponent] TbMonsterGroupData怪物组不存在！monsterGroupId：{item2}");
					return;
				}
				if (monsterGroupData.MonsterID.Count == 0)
				{
					Log.Error($"[MonsterKillingRaceModeComponent] TbMonsterGroupData怪物组 MonsterID为空！monsterGroupId：{item2}");
				}
				MonsterUtility.SpawnMonsterByGroup(world, text, dataMap, (item2, false), value2[i], null, bSpecificTeam: false, bIsDynamicSpawn: true);
				switch (item)
				{
				case LevelType.Zako:
					ZakoSpawnCount++;
					break;
				case LevelType.Normal:
					NormalSpawnCount++;
					break;
				case LevelType.Elite:
				case LevelType.Boss:
					EliteSpawnCount++;
					break;
				}
			}
			NextSpawnMonsterTime = world.CommandFrameTime + value.MonsterRefreshInterval;
		}
		else
		{
			Log.Error($"[MonsterKillingRaceModeComponent] 回合错误！CurrentRound：{CurrentRound}");
		}
	}

	private (LevelType, int) GetRandomMonsterType(Dictionary<LevelType, List<int>> commonMonsterConfig)
	{
		int item = -1;
		LevelType levelType = LevelType.Zako;
		MonsterKillStageData? currentLevelMissionData = GetCurrentLevelMissionData();
		if (!currentLevelMissionData.HasValue)
		{
			return (levelType, item);
		}
		List<LevelType> list = new List<LevelType>();
		if (currentLevelMissionData.Value.ZakoCount != 0 && ZakoSpawnCount < currentLevelMissionData.Value.ZakoCount)
		{
			list.Add(LevelType.Zako);
		}
		if (currentLevelMissionData.Value.NormalCount != 0 && NormalSpawnCount < currentLevelMissionData.Value.NormalCount)
		{
			list.Add(LevelType.Normal);
		}
		if (currentLevelMissionData.Value.EliteCount != 0 && EliteSpawnCount < currentLevelMissionData.Value.EliteCount)
		{
			list.Add(LevelType.Elite);
		}
		int num = 0;
		List<MonsterKillBossConfig> bossConfig = currentLevelMissionData.GetValueOrDefault().BossConfig;
		if (bossConfig != null)
		{
			int num2 = ZakoSpawnCount + NormalSpawnCount + EliteSpawnCount + 1;
			foreach (MonsterKillBossConfig item2 in bossConfig)
			{
				if (item2.Index > num2)
				{
					break;
				}
				if (item2.Index == num2)
				{
					levelType = LevelType.Boss;
					num = item2.ConfigIndex;
					break;
				}
			}
		}
		if (levelType != LevelType.Boss && list.Count != 0)
		{
			levelType = list[RandomUtil.worldRandomInt(0, list.Count)];
		}
		if (!commonMonsterConfig.TryGetValue(levelType, out List<int> value))
		{
			Log.Error($"[MonsterKillingRaceModeComponent] PVEStageConfig_POI {levelType}怪物栏未配置，请检查");
			commonMonsterConfig.TryGetValue(LevelType.Zako, out value);
		}
		if (value == null || value.Count == 0)
		{
			Log.Error($"[MonsterKillingRaceModeComponent] PVEStageConfig_POI {levelType}怪物栏未配置，请检查");
			return (levelType, item);
		}
		if (levelType == LevelType.Boss)
		{
			if (value.Count < num || num == 0)
			{
				List<int> list2 = value;
				item = list2[list2.Count - 1];
				Log.Error($"[MonsterKillingRaceModeComponent] PVEStageConfig_POI {levelType}怪物栏数量比LevelPVEMonsterKill里BossConfig配置的Index更少，已选取最后一栏boss配置，请仔细检查配置");
			}
			else
			{
				item = value[num - 1];
			}
		}
		else
		{
			num = RandomUtil.worldRandomInt(0, value.Count);
			item = value[num];
		}
		return (levelType, item);
	}

	private static T GetValueOrDefault<T>(IList<T>? list, int index, T defaultV)
	{
		if (list == null || list.Count == 0)
		{
			Log.Error($"[MonsterKillingRaceModeComponent] 配置值 列表为空，使用默认值:{defaultV}");
			return defaultV;
		}
		if (index > list.Count)
		{
			Log.Error("[MonsterKillingRaceModeComponent] 配置值 列表数量小于任务列表数量，使用最后一个值");
		}
		return list[Mathf.Min(index, list.Count - 1)];
	}
}
