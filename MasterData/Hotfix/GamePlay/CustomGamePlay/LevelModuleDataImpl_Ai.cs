#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelModuleDataImpl_Ai : LevelModuleDataImplBase
{
	public enum ELevelMonsterLineLevelTipEnum
	{
		None,
		Buff1
	}

	public static List<uint> NeedRegisterEntityId = new List<uint>();

	private IPbConfigService _DataConfigService;

	private int nowNum;

	private Dictionary<string, bool> eventFirstBroadCast = new Dictionary<string, bool>();

	public Dictionary<string, Dictionary<int, List<uint>>> AllMonsterID = new Dictionary<string, Dictionary<int, List<uint>>>();

	public Dictionary<uint, MonsterGPInsInfo> Monster2Event = new Dictionary<uint, MonsterGPInsInfo>();

	public Dictionary<uint, MonsterGPInsInfo> MonsterBossAliveEvent = new Dictionary<uint, MonsterGPInsInfo>();

	public Dictionary<string, uint> MonsterGroupStage = new Dictionary<string, uint>();

	public Dictionary<string, bool> MonsterGroupFirstActiveStage = new Dictionary<string, bool>();

	public Dictionary<string, uint> MonsterGroupEntityCount = new Dictionary<string, uint>();

	public Dictionary<string, uint> MonsterRefreshNextSecond = new Dictionary<string, uint>();

	public Dictionary<string, int> EventMonsterLineLevel = new Dictionary<string, int>();

	public Dictionary<string, int> EventMonsterNextRefreshFrame = new Dictionary<string, int>();

	public List<int> TurretDeadIdList = new List<int>();

	public Dictionary<int, List<float>> TurretHealthRateListenData = new Dictionary<int, List<float>>();

	public Dictionary<int, List<float>> TurretArmorRateListenData = new Dictionary<int, List<float>>();

	private float checkTurretAttackedInterval;

	public Dictionary<uint, float> TurretAttackedNextRefreshTimeData = new Dictionary<uint, float>();

	public Dictionary<int, List<int>> TurretBuffListListenData = new Dictionary<int, List<int>>();

	private float checkAttackPlayerInterval;

	public Dictionary<uint, float> TurretAttackPlayerNextRefreshTimeData = new Dictionary<uint, float>();

	public bool IsFightingBoss;

	public bool LevelPVPBossInit;

	public LevelPVPBossData LevelPVPBossData;

	public string LittleEventName;

	public uint LittleBossEntityId;

	private float LittleBossRefreshTime = -1f;

	private float LittleBossRebornInterval = -1f;

	private float LittleBossDeadTime = -1f;

	public bool LittleBossAlreadySpawn;

	public bool LittleBossAlreadyDead;

	public string BigEventName;

	public uint BigBossEntityId;

	private float BigBossRefreshTime = -1f;

	private float BigBossRebornInterval = -1f;

	private float BigBossDeadTime = -1f;

	public bool BigBossAlreadySpawn;

	public bool BigBossAlreadyDead;

	private const int K_TIPS_MONSTER_LINE_UPGRADED_ALLY = 353;

	private const int K_TIPS_MONSTER_LINE_UPGRADED_ENEMY = 354;

	private const int K_TIPS_MONSTER_LINE_UPGRADED_ALLY_BUFF1 = 367;

	private const int K_TIPS_MONSTER_LINE_UPGRADED_ENEMY_BUFF1 = 368;

	private const int K_TIPS_MONSTER_LINE_BUFF_ALLY_BUFF1 = 369;

	private const int K_TIPS_MONSTER_LINE_BUFF_ENEMY_BUFF1 = 370;

	private List<int> needRemoveBuff = new List<int>();

	public List<Entity> AllMonsterEntities { get; private set; }

	public List<uint> AllMonsterEntityIDS { get; private set; }

	protected override void OnInit()
	{
		base.OnInit();
		_DataConfigService = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (AllMonsterEntities == null)
		{
			List<Entity> list = (AllMonsterEntities = new List<Entity>());
		}
		if (AllMonsterEntityIDS == null)
		{
			List<uint> list3 = (AllMonsterEntityIDS = new List<uint>());
		}
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<EntityDeathBroadData>(1003u, UnRegisterMonsterEntity);
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<LevelPVPBossData>(1025u, OnBossDataRefresh);
	}

	protected override void OnReset()
	{
		NeedRegisterEntityId.Clear();
		AllMonsterEntityIDS?.Clear();
		AllMonsterEntities.Clear();
		AllMonsterID.Clear();
		Monster2Event.Clear();
		MonsterBossAliveEvent.Clear();
		MonsterGroupStage.Clear();
		MonsterGroupFirstActiveStage.Clear();
		MonsterGroupEntityCount.Clear();
		MonsterRefreshNextSecond.Clear();
		EventMonsterLineLevel.Clear();
		EventMonsterNextRefreshFrame.Clear();
		TurretDeadIdList.Clear();
		TurretHealthRateListenData.Clear();
		TurretArmorRateListenData.Clear();
		TurretAttackedNextRefreshTimeData.Clear();
		TurretBuffListListenData.Clear();
		TurretAttackPlayerNextRefreshTimeData.Clear();
		checkTurretAttackedInterval = 0f;
		checkAttackPlayerInterval = 0f;
		ClearBossData();
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<EntityDeathBroadData>(1003u, UnRegisterMonsterEntity);
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<LevelPVPBossData>(1025u, OnBossDataRefresh);
		base.OnReset();
	}

	protected override bool TryGetEventName(Entity _entity, out string _eventName)
	{
		if (mWorld.IsStandalone)
		{
			_eventName = string.Empty;
			return false;
		}
		if (PawnUtil.CheckEntityType(_entity, GameTagEnumExtend.TurretTag))
		{
			_eventName = string.Empty;
			return false;
		}
		if (mWorld.IsRunningDedicatedServer())
		{
			MonsterInfoComponent component = _entity.GetComponent<MonsterInfoComponent>();
			if (component == null)
			{
				Log.Error("[DataProcess][DynamicData]RegisterEntity TryGetEventName Error!!! MonsterInfoComponent Is Null!!!");
				_eventName = string.Empty;
				return false;
			}
			_eventName = component.SpawnEventName;
			return true;
		}
		if (mWorld.IsRunningClient())
		{
			MonsterInstanceIdComponent component2 = _entity.GetComponent<MonsterInstanceIdComponent>();
			if (component2 == null)
			{
				Log.Error("[DataProcess][DynamicData]RegisterEntity TryGetEventName Error!!! MonsterInstanceIdComponent Is Null!!!");
				_eventName = string.Empty;
				return false;
			}
			_eventName = component2.EventName;
			return true;
		}
		_eventName = string.Empty;
		return false;
	}

	protected override void OnRegisterEntity(Entity _entity)
	{
		base.OnRegisterEntity(_entity);
		MonsterInfoComponent component = _entity.GetComponent<MonsterInfoComponent, Game>();
		string spawnEventName = component.SpawnEventName;
		uint iD = _entity.ID;
		int monsterInstanceId = component.SpawnInfo.MonsterInstanceId;
		AllMonsterEntityIDS.Add(_entity.ID);
		AllMonsterEntities.Add(_entity);
		if (string.IsNullOrEmpty(spawnEventName))
		{
			if (_DataConfigService.GetTables().TbMonsterInstance.Get(monsterInstanceId) == null)
			{
				Log.Error($"[SpawnMonster] Spawn {iD} ,monsterInstanceId:{monsterInstanceId} table is null and eventName IsNullOrEmpty ，check!");
			}
		}
		else if (!Monster2Event.ContainsKey(iD))
		{
			Monster2Event.Add(iD, new MonsterGPInsInfo(spawnEventName, monsterInstanceId));
			if (component.InstanceInfo.LevelType == LevelType.Boss)
			{
				MonsterBossAliveEvent.Add(iD, new MonsterGPInsInfo(spawnEventName, monsterInstanceId, mWorld.CommandFrameTime));
			}
			if (!eventFirstBroadCast.ContainsKey(spawnEventName))
			{
				eventFirstBroadCast.Add(spawnEventName, value: false);
			}
			if (!AllMonsterID.ContainsKey(spawnEventName))
			{
				AllMonsterID.Add(spawnEventName, new Dictionary<int, List<uint>>());
			}
			if (!AllMonsterID[spawnEventName].ContainsKey(monsterInstanceId))
			{
				AllMonsterID[spawnEventName].Add(monsterInstanceId, new List<uint>());
			}
			AllMonsterID[spawnEventName][monsterInstanceId].Add(iD);
			CheckBossSpawn(spawnEventName, _entity);
			if (!eventFirstBroadCast[spawnEventName] && AllMonsterID[spawnEventName][monsterInstanceId].Count > 0)
			{
				mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(6802u, spawnEventName, monsterInstanceId, (Race?)component.TypeInfo.Race, false);
				eventFirstBroadCast[spawnEventName] = true;
			}
		}
		else
		{
			Log.Error("[SpawnMonster] Spawn Entity ID repeat，check!");
		}
	}

	public void UnRegisterMonsterEntity(EntityDeathBroadData _broadData)
	{
		uint deadEntityId = _broadData.DeadEntityId;
		Entity entity = mWorld.GetEntity(deadEntityId);
		if (entity == null)
		{
			return;
		}
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
		CombatActor combatActor = PawnUtil.GetCombatActor(entity);
		if (combatActor != null && _broadData.DeathType != EntityDeathType.SilentRemove && !_broadData.withoutProgress)
		{
			LevelUtils.LevelAddBossProgress(mWorld, combatActor.GetKillBossProgress());
		}
		Race? arg = component.TypeInfo.Race;
		float3? arg2 = component2.LogicPosition;
		if (entity.HasTag(1018))
		{
			RecordTurretDead(_broadData);
			mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(3301u, _broadData);
		}
		if (Monster2Event.TryGetValue(deadEntityId, out var value))
		{
			string eventName = value.EventName;
			if (MonsterGroupEntityCount.ContainsKey(eventName))
			{
				MonsterGroupEntityCount[eventName]--;
			}
			if (AllMonsterID.ContainsKey(eventName) && AllMonsterID[eventName] != null && AllMonsterID[eventName].ContainsKey(value.MonsID))
			{
				AllMonsterID[eventName][value.MonsID].Remove(deadEntityId);
				Monster2Event.Remove(deadEntityId);
				AllMonsterEntityIDS.Remove(deadEntityId);
				mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(6803u, eventName, value.MonsID, arg, arg2);
			}
		}
		if (MonsterBossAliveEvent.TryGetValue(deadEntityId, out var value2) && _broadData.DeathType == EntityDeathType.NormalKill)
		{
			value2.SetDeadData(mWorld.CommandFrameTime);
			MonsterBossAliveEvent[deadEntityId] = value2;
		}
	}

	public void ActivityMonsterGroupSpawn(string eventName, uint stageIndex)
	{
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(mWorld, EModuleCfgType.AI);
		if (originalSceneConfig != null && originalSceneConfig.GroupSpawnPointData.TryGetValue(eventName, out SceneAIGroupConfig value))
		{
			if (value._StageLimitList.Count < stageIndex)
			{
				Log.Error($"[MonsterGroupSpawnSystem] StageLimit Out of Range.Please Check Flow of AIConfig, stageIndex {stageIndex}");
				return;
			}
			if (MonsterGroupStage.ContainsKey(eventName))
			{
				MonsterGroupStage[eventName] = stageIndex;
				return;
			}
			MonsterGroupStage.Add(eventName, stageIndex);
			MonsterGroupFirstActiveStage.Add(eventName, value: true);
		}
	}

	public void InactivityMonsterGroupSpawn(string eventName)
	{
		MonsterGroupStage.Remove(eventName);
		MonsterGroupFirstActiveStage.Remove(eventName);
	}

	public void ActiveOrUpgradeMonsterLineSpawn(string eventName)
	{
		mWorld.GetSingletonComponent<GameStateComponent>();
		MonsterLineEnhanceComponent singletonComponent = mWorld.GetSingletonComponent<MonsterLineEnhanceComponent>();
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(mWorld, EModuleCfgType.AI);
		if (originalSceneConfig == null || !originalSceneConfig.LineSpawnPointData.TryGetValue(eventName, out SceneAILineConfig value))
		{
			return;
		}
		MatchPhaseBaseComponent singletonComponent2 = mWorld.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent2 == null)
		{
			return;
		}
		if (singletonComponent2.CurrentMatchPhase != EGameMatchPhase.kMatchPhase3)
		{
			Log.Error("[ActiveOrUpgradeMonsterLineSpawn] 阶段错误");
			return;
		}
		(int, int) tuple = CalcCurrentLineMonsterLevel(value);
		if (tuple.Item1 == -1)
		{
			Log.Error("疑似没有配置阶段");
		}
		EventMonsterLineLevel[eventName] = tuple.Item1;
		singletonComponent.enhanceInterval[value.BelongTeam] = mWorld.CalcFrameAfterSecs(value.EnhanceAttrInterval);
		singletonComponent.monsterLineNextEnhanceAttr.Remove(value.BelongTeam);
		singletonComponent.monsterLineNextEnhanceAttr[value.BelongTeam] = value.EnhanceAttrRate;
	}

	public (int, int) CalcCurrentLineMonsterLevel(SceneAILineConfig config)
	{
		int value = 0;
		EventMonsterLineLevel?.TryGetValue(config.EventName, out value);
		int num = value;
		MatchPhaseBaseComponent singletonComponent = mWorld.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		uint num2 = math.max(0u, mWorld.CommandFrame - singletonComponent.EnterMatchPhaseFrame);
		for (int i = 0; i < config.TimeUpgradeList.Count; i++)
		{
			if (num2 >= mWorld.CalcFrameAfterSecs(config.TimeUpgradeList[i]) && i > value)
			{
				value = i;
			}
		}
		int num3 = 0;
		if (config.BelongTeam != ETeam.NoTeam)
		{
			GameStateComponent singletonComponent2 = mWorld.GetSingletonComponent<GameStateComponent>();
			if (singletonComponent2.TeamPointsList.Count > (int)(config.BelongTeam - 1))
			{
				num3 = singletonComponent2.TeamPointsList.get_Item((int)(config.BelongTeam - 1));
			}
		}
		for (int j = value; j < config.ScoreUpgradeList.Count; j++)
		{
			if (num3 >= config.ScoreUpgradeList[j] && j > value)
			{
				value = j;
			}
		}
		for (int k = value; k < config.TurretDeadUpgradeList.Count; k++)
		{
			if (config.TurretDeadUpgradeList[k] > 0 && TurretDeadIdList.Contains(config.TurretDeadUpgradeList[k]) && k > value)
			{
				value = k;
			}
		}
		if (num != value)
		{
			SetTeamMonsterLineLevel(config.BelongTeam, num);
		}
		return (value, num3);
	}

	public void SetTeamMonsterLineLevel(ETeam teamId, int setLevel, ELevelMonsterLineLevelTipEnum tipType = ELevelMonsterLineLevelTipEnum.None)
	{
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(mWorld, EModuleCfgType.AI);
		if (originalSceneConfig == null)
		{
			return;
		}
		foreach (KeyValuePair<string, SceneAILineConfig> lineSpawnPointDatum in originalSceneConfig.LineSpawnPointData)
		{
			if (lineSpawnPointDatum.Value.BelongTeam != teamId || !EventMonsterLineLevel.TryGetValue(lineSpawnPointDatum.Key, out var _))
			{
				continue;
			}
			EventMonsterLineLevel[lineSpawnPointDatum.Key] = setLevel;
			GameSoldierLevelEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameSoldierLevelEvent>();
			oneObject.GroupId = (uint)lineSpawnPointDatum.Value.BelongTeam;
			oneObject.soldierLevel = (uint)setLevel;
			GameStatisEventUtil.AddEvent(mWorld, oneObject);
			Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(Matcher.AllOfTags(3))
				.GetEntities();
			foreach (Entity entity in entities)
			{
				int num = 0;
				if (tipType == ELevelMonsterLineLevelTipEnum.None || tipType != ELevelMonsterLineLevelTipEnum.Buff1)
				{
					num = ((TeamUtils.GetTeamGroupId(mWorld, entity) == (uint)teamId) ? 353 : 354);
				}
				else
				{
					num = ((TeamUtils.GetTeamGroupId(mWorld, entity) == (uint)teamId) ? 367 : 368);
				}
				if (!(ReliableMsgManager.Alloc(ReliableEventIndex<BroadcastNotifyReliable>.Index) is BroadcastNotifyReliable broadcastNotifyReliable))
				{
					return;
				}
				broadcastNotifyReliable.TipsID = num;
				PlayerIdComponent component = entity.GetComponent<PlayerIdComponent, Game>();
				ReliableEventUtil.ServerSendReliableEventToPlayer(mWorld, broadcastNotifyReliable, component.PlayerId);
			}
		}
	}

	public Dictionary<int, List<uint>>? GetEventMonsterEntityIdDic(string _eventName)
	{
		if (AllMonsterID.TryGetValue(_eventName, out Dictionary<int, List<uint>> value))
		{
			return value;
		}
		return null;
	}

	public List<uint> GetEventMonsterEntityIdListByInstanceId(string _eventName, int _instanceId)
	{
		if (!AllMonsterID.TryGetValue(_eventName, out Dictionary<int, List<uint>> value))
		{
			return null;
		}
		if (value.TryGetValue(_instanceId, out var value2))
		{
			return value2;
		}
		return null;
	}

	public void AddSubModuleConfigInfo(AISpawnConfig? allMonsterConfig)
	{
		if (allMonsterConfig == null)
		{
			Log.Error("[Configs]:AddSubModuleConfigInfo allMonsterConfig NULL");
		}
	}

	public void EventAIGuideState(string eventName, bool bState, World world)
	{
	}

	public void RecordTurretDead(EntityDeathBroadData _broadData)
	{
		if (_broadData.DeathType == EntityDeathType.SilentRemove)
		{
			return;
		}
		uint deadEntityId = _broadData.DeadEntityId;
		Entity entity = mWorld.GetEntity(deadEntityId);
		if (entity == null)
		{
			return;
		}
		TurretAvatarInfoComponent component = entity.GetComponent<TurretAvatarInfoComponent, Game>();
		if (component != null)
		{
			int uniqueID = component.UniqueID;
			if (!TurretDeadIdList.Contains(uniqueID))
			{
				TurretDeadIdList.Add(uniqueID);
			}
		}
	}

	public void AddMonsterLineBuff(World world, ETeam teamId, int buffId, int count, InGameGoodsType goodsType)
	{
		VersionList<MonsterLineNextEnhanceBuff> monsterLineNextEnhanceBuff = world.GetSingletonComponent<MonsterLineEnhanceComponent>().monsterLineNextEnhanceBuff;
		bool flag = false;
		VersionList<MonsterLineEnhanceBuffData> versionList = new VersionList<MonsterLineEnhanceBuffData>();
		foreach (MonsterLineNextEnhanceBuff item3 in monsterLineNextEnhanceBuff)
		{
			if (item3.TeamId != teamId)
			{
				continue;
			}
			flag = true;
			bool flag2 = false;
			for (int i = 0; i < item3.LineEnhanceBuffData.Count; i++)
			{
				MonsterLineEnhanceBuffData monsterLineEnhanceBuffData = item3.LineEnhanceBuffData[i];
				if (monsterLineEnhanceBuffData.buffId == buffId)
				{
					flag2 = true;
					List<MonsterLineEnhanceBuffData> lineEnhanceBuffData = item3.LineEnhanceBuffData;
					int index = i;
					MonsterLineEnhanceBuffData value = monsterLineEnhanceBuffData;
					value.count = count;
					value.maxCount = count;
					lineEnhanceBuffData[index] = value;
					versionList.Add(item3.LineEnhanceBuffData[i]);
					break;
				}
			}
			if (!flag2)
			{
				MonsterLineEnhanceBuffData item = new MonsterLineEnhanceBuffData
				{
					teamId = teamId,
					buffId = buffId,
					count = count,
					maxCount = count,
					itemType = (short)goodsType
				};
				item3.LineEnhanceBuffData.Add(item);
				versionList.Add(item);
			}
			break;
		}
		if (!flag)
		{
			MonsterLineEnhanceBuffData item2 = new MonsterLineEnhanceBuffData
			{
				teamId = teamId,
				buffId = buffId,
				count = count,
				maxCount = count,
				itemType = (short)goodsType
			};
			versionList.Add(item2);
			monsterLineNextEnhanceBuff.Add(new MonsterLineNextEnhanceBuff
			{
				TeamId = teamId,
				LineEnhanceBuffData = new VersionList<MonsterLineEnhanceBuffData> { item2 }
			});
		}
		if (versionList.Count <= 0)
		{
			return;
		}
		MonsterLineBuffChangeNotifyReliable oneObject = CommonObjectPool.Instance().GetOneObject<MonsterLineBuffChangeNotifyReliable>();
		oneObject.TeamMonsterBuffData = versionList;
		ReliableEventUtil.ServerSendReliableEvent(world, oneObject);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(Matcher.AllOfTags(3))
			.GetEntities();
		foreach (Entity entity in entities)
		{
			int tipsID = ((TeamUtils.GetTeamGroupId(world, entity) == (uint)teamId) ? 369 : 370);
			if (!(ReliableMsgManager.Alloc(ReliableEventIndex<BroadcastNotifyReliable>.Index) is BroadcastNotifyReliable broadcastNotifyReliable))
			{
				break;
			}
			broadcastNotifyReliable.TipsID = tipsID;
			PlayerIdComponent component = entity.GetComponent<PlayerIdComponent, Game>();
			ReliableEventUtil.ServerSendReliableEventToPlayer(world, broadcastNotifyReliable, component.PlayerId);
		}
	}

	public List<MonsterLineEnhanceBuffData> CheckAndRemoveMonsterLineBuff(World world, ETeam teamId)
	{
		VersionList<MonsterLineNextEnhanceBuff> monsterLineNextEnhanceBuff = world.GetSingletonComponent<MonsterLineEnhanceComponent>().monsterLineNextEnhanceBuff;
		List<MonsterLineEnhanceBuffData> list = new List<MonsterLineEnhanceBuffData>();
		foreach (MonsterLineNextEnhanceBuff item in monsterLineNextEnhanceBuff)
		{
			if (item.TeamId != teamId)
			{
				continue;
			}
			for (int num = item.LineEnhanceBuffData.Count - 1; num >= 0; num--)
			{
				MonsterLineEnhanceBuffData monsterLineEnhanceBuffData = item.LineEnhanceBuffData[num];
				if (monsterLineEnhanceBuffData.count <= 0)
				{
					needRemoveBuff.Add(num);
				}
				MonsterLineEnhanceBuffData monsterLineEnhanceBuffData2 = monsterLineEnhanceBuffData;
				monsterLineEnhanceBuffData2.count = monsterLineEnhanceBuffData.count - 1;
				MonsterLineEnhanceBuffData monsterLineEnhanceBuffData3 = monsterLineEnhanceBuffData2;
				list.Add(monsterLineEnhanceBuffData3);
				item.LineEnhanceBuffData[num] = monsterLineEnhanceBuffData3;
			}
			foreach (int item2 in needRemoveBuff)
			{
				item.LineEnhanceBuffData.RemoveAt(item2);
			}
			needRemoveBuff.Clear();
		}
		return list;
	}

	public void SetTurretHpRateListenData(int turretId, float hpRate, bool changeFlag)
	{
		if (TurretHealthRateListenData.TryGetValue(turretId, out List<float> value))
		{
			if (!changeFlag)
			{
				value.Remove(hpRate);
			}
			else if (!value.Contains(hpRate))
			{
				value.Add(hpRate);
				value.Sort((float a, float b) => b.CompareTo(a));
			}
		}
		else if (changeFlag)
		{
			TurretHealthRateListenData[turretId] = new List<float> { hpRate };
		}
	}

	public void CheckTurretHpRate(int turretId, float currentRate)
	{
		if (!TurretHealthRateListenData.TryGetValue(turretId, out List<float> value))
		{
			return;
		}
		foreach (float item in value)
		{
			if (currentRate <= item)
			{
				mWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3302u, turretId, currentRate);
				break;
			}
		}
	}

	public void SetTurretArmorRateListenData(int turretId, float hpRate, bool changeFlag)
	{
		if (TurretArmorRateListenData.TryGetValue(turretId, out List<float> value))
		{
			if (!changeFlag)
			{
				value.Remove(hpRate);
			}
			else if (!value.Contains(hpRate))
			{
				value.Add(hpRate);
				value.Sort((float a, float b) => b.CompareTo(a));
			}
		}
		else if (changeFlag)
		{
			TurretArmorRateListenData[turretId] = new List<float> { hpRate };
		}
	}

	public void CheckTurretArmorRate(int turretId, float currentRate)
	{
		if (!TurretArmorRateListenData.TryGetValue(turretId, out List<float> value))
		{
			return;
		}
		foreach (float item in value)
		{
			if (currentRate <= item)
			{
				mWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3303u, turretId, currentRate);
				break;
			}
		}
	}

	public void SetCheckTurretAttackedInterval(float timeInterval)
	{
		checkTurretAttackedInterval = timeInterval;
	}

	public void SetTurretBuffListListenData(int turretId, List<int> newBuffList, bool changeFlag)
	{
		if (TurretBuffListListenData.TryGetValue(turretId, out List<int> value))
		{
			if (changeFlag)
			{
				foreach (int newBuff in newBuffList)
				{
					if (!value.Contains(newBuff))
					{
						value.Add(newBuff);
					}
				}
				return;
			}
			for (int num = value.Count; num >= 0; num--)
			{
				if (newBuffList.Contains(value[num]))
				{
					value.RemoveAt(num);
				}
			}
		}
		else if (changeFlag)
		{
			TurretBuffListListenData[turretId] = newBuffList;
		}
	}

	public void CheckTurretAttackedWhileBuffList(Entity turretEntity, Entity casterEntity)
	{
		int uniqueID = turretEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		if (!TurretBuffListListenData.TryGetValue(uniqueID, out List<int> value))
		{
			return;
		}
		float commandFrameTime = mWorld.CommandFrameTime;
		if (TurretAttackedNextRefreshTimeData.TryGetValue(casterEntity.ID, out var value2) && commandFrameTime < value2)
		{
			return;
		}
		TurretAttackedNextRefreshTimeData[casterEntity.ID] = commandFrameTime + checkTurretAttackedInterval;
		if (PassiveSkillUtils.IsPassiveSkillExist(mWorld, turretEntity.ID, value))
		{
			PlayerIdComponent component = GamePlayStaticUtils.GetPlayerEntityByRole(mWorld, casterEntity).GetComponent<PlayerIdComponent, Game>();
			if (component != null)
			{
				mWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3306u, uniqueID, component.PlayerId);
			}
			else
			{
				Log.Error("[DataProcess][DynamicData]playerIdCom Is Null!!!");
			}
		}
	}

	public void SetCheckTurretAttackPlayerInterval(float timeInterval)
	{
		checkAttackPlayerInterval = timeInterval;
	}

	public void TurretAttackPlayer(Entity casterEntity)
	{
		float commandFrameTime = mWorld.CommandFrameTime;
		if (!TurretAttackPlayerNextRefreshTimeData.TryGetValue(casterEntity.ID, out var value) || !(commandFrameTime < value))
		{
			PlayerIdComponent component = GamePlayStaticUtils.GetPlayerEntityByRole(mWorld, casterEntity).GetComponent<PlayerIdComponent, Game>();
			if (component != null)
			{
				mWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3305u, component.PlayerId);
			}
			TurretAttackPlayerNextRefreshTimeData[casterEntity.ID] = commandFrameTime + checkAttackPlayerInterval;
		}
	}

	public void InitPVPBossSpawnTime()
	{
		if (LevelPVPBossData.LittleBossRefreshTime >= 0f)
		{
			LittleBossRefreshTime = mWorld.CommandFrameTime + LevelPVPBossData.LittleBossRefreshTime;
		}
		if (LevelPVPBossData.BigBossRefreshTime >= 0f)
		{
			BigBossRefreshTime = mWorld.CommandFrameTime + LevelPVPBossData.BigBossRefreshTime;
		}
	}

	public void ExecutePVPBossLogic()
	{
		if (LevelPVPBossInit)
		{
			float commandFrameTime = mWorld.CommandFrameTime;
			if (((!LittleBossAlreadySpawn && LittleBossRefreshTime >= 0f && commandFrameTime >= LittleBossRefreshTime) || (LittleBossAlreadySpawn && LittleBossAlreadyDead && LittleBossDeadTime > 0f && LittleBossRebornInterval > 0f && commandFrameTime >= LittleBossDeadTime + LittleBossRebornInterval)) && LittleEventName != "")
			{
				MonsterUtility.DynamicMonsterSpawn(mWorld, LittleEventName, 0f);
				LittleBossAlreadySpawn = true;
				LittleBossAlreadyDead = false;
			}
			if (((!BigBossAlreadySpawn && BigBossRefreshTime >= 0f && commandFrameTime >= BigBossRefreshTime) || (BigBossAlreadySpawn && BigBossAlreadyDead && BigBossDeadTime > 0f && BigBossRebornInterval > 0f && commandFrameTime >= BigBossDeadTime + BigBossRebornInterval)) && BigEventName != "")
			{
				MonsterUtility.DynamicMonsterSpawn(mWorld, BigEventName, 0f);
				BigBossAlreadySpawn = true;
				BigBossAlreadyDead = false;
			}
		}
	}

	private void CheckBossSpawn(string eventName, Entity entity)
	{
		if (!LevelPVPBossInit)
		{
			return;
		}
		if (LittleEventName == eventName && LittleBossEntityId != entity.ID)
		{
			LittleBossAlreadySpawn = true;
			LittleBossAlreadyDead = false;
			LittleBossEntityId = entity.ID;
			MonsterLevelPVPBossSingletonComponent singletonComponent = mWorld.GetSingletonComponent<MonsterLevelPVPBossSingletonComponent>(createNew: false);
			if (singletonComponent != null)
			{
				singletonComponent.LittleBossEntityId = entity.ID;
				singletonComponent.SendMsg(mWorld);
			}
			mWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(1026u, LittleEventName);
		}
		else if (BigEventName == eventName && BigBossEntityId != entity.ID)
		{
			BigBossAlreadySpawn = true;
			BigBossAlreadyDead = false;
			BigBossEntityId = entity.ID;
			MonsterLevelPVPBossSingletonComponent singletonComponent2 = mWorld.GetSingletonComponent<MonsterLevelPVPBossSingletonComponent>(createNew: false);
			if (singletonComponent2 != null)
			{
				singletonComponent2.BigBossEntityId = entity.ID;
				singletonComponent2.SendMsg(mWorld);
			}
			mWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(1026u, BigEventName);
		}
	}

	public void ClearBossData()
	{
		LevelPVPBossInit = false;
		LittleBossEntityId = 0u;
		LittleEventName = "";
		LittleBossRefreshTime = -1f;
		LittleBossRebornInterval = -1f;
		LittleBossDeadTime = -1f;
		LittleBossAlreadySpawn = false;
		LittleBossAlreadyDead = false;
		BigBossEntityId = 0u;
		BigEventName = "";
		BigBossRefreshTime = -1f;
		BigBossRebornInterval = -1f;
		BigBossDeadTime = -1f;
		BigBossAlreadySpawn = false;
		BigBossAlreadyDead = false;
	}

	private void OnBossDataRefresh(LevelPVPBossData data)
	{
		LevelPVPBossData = data;
		LittleEventName = LevelPVPBossData.LittleEventName;
		LittleBossRebornInterval = LevelPVPBossData.LittleBossRebornInterval;
		BigEventName = LevelPVPBossData.BigEventName;
		BigBossRebornInterval = LevelPVPBossData.BigBossRebornInterval;
		LevelPVPBossInit = true;
	}

	public void KillBossReward(World world, uint killerEntityId, int index)
	{
		IsFightingBoss = false;
		if (index == 0)
		{
			BigBossAlreadyDead = true;
			BigBossAlreadySpawn = false;
			BigBossDeadTime = world.CommandFrameTime;
		}
		else
		{
			LittleBossAlreadyDead = true;
			LittleBossAlreadySpawn = false;
			LittleBossDeadTime = world.CommandFrameTime;
		}
		if (killerEntityId == 0)
		{
			Log.Error($"[LevelPVPBossSystem] 天外来客击杀了大小龙？ killerEntityId:{killerEntityId} index:{index}");
			return;
		}
		EGameMode gameMode = LevelUtils.GetGameMode(world);
		GameModeConst gameModeConst = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameModeConst.Get((int)gameMode);
		if (gameModeConst == null)
		{
			return;
		}
		int num = gameModeConst.DragonCoin[index];
		if (num <= 0)
		{
			return;
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(world, killerEntityId);
		List<Entity> allTeammatePlayers = TeamUtils.GetAllTeammatePlayers(world, teamGroupId);
		GameConst gameConst = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst.Get(60004);
		foreach (Entity item in allTeammatePlayers)
		{
			BackPackUtils.ChangeBackPackItemToEntity(world, item.ID, EBackPackItemType.Item, gameConst.IntData, num, EEnterBackPackWay.None);
			world.GetSingletonComponent<GameStaticsDetailComponent>().AddCoinObtainRecord(world, item.ID, EEnterBackPackWay.None, num);
		}
	}
}
