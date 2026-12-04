using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelRegion : BaseLevelEO, IConditionEnviromentPropFetcher
{
	private Dictionary<int, bool> _execNavEntityMap = new Dictionary<int, bool>();

	private int _aoiUpdateFrame;

	private HashSet<LevelEntity> _areaEntities = new HashSet<LevelEntity>();

	private int _elevatorUpdateFrame;

	private List<LevelElevatorMoveData> _runningElevators = new List<LevelElevatorMoveData>();

	private HashSet<LevelEntity> _checkPoints = new HashSet<LevelEntity>();

	private LevelEntity _bornPointEntity;

	private HashSet<long> _enterTriggered = new HashSet<long>();

	private Dictionary<long, List<LevelEntity>> _entitiesInBattle = new Dictionary<long, List<LevelEntity>>();

	private Dictionary<long, int> _execBattleCustomMonsterTGCid = new Dictionary<long, int>();

	private static Converter<BaseEntity, LevelEntityPOD> _converterEntitiesToPODs = (BaseEntity entity) => entity.GeneratePOD() as LevelEntityPOD;

	private static Converter<LevelEntity, int> _converterEntitiesToIds = (LevelEntity entity) => entity.id;

	private List<LevelEntity> _tempQueryEntities = new List<LevelEntity>();

	private List<LevelEntity> _tempAOIMoveNewEntities = new List<LevelEntity>();

	private List<LevelEntity> _tempAOIMoveRemoveEntities = new List<LevelEntity>();

	private List<LevelEntity> _tempSendEntities = new List<LevelEntity>();

	private List<LevelBuffChangeParam> _tempBuffChanges = new List<LevelBuffChangeParam>();

	private List<long> _tempBuffHostIds = new List<long>();

	public bool isActive { get; set; }

	public List<LevelPlayer> players { get; private set; }

	public List<LevelEntity> entities { get; private set; }

	public Dictionary<int, LevelEntity> entityMap { get; private set; }

	public Dictionary<int, LevelEntity> uniqueEntityMcidMap { get; private set; }

	public LevelGamePlayConfig gameplayConfig { get; private set; }

	public CfgRegionInstance CfgRegionInstance { get; private set; }

	public Level level { get; private set; }

	public LevelRegionTerrain terrain { get; private set; }

	public List<int> effectIds { get; private set; }

	public int customBgmCid { get; set; }

	public bool isRestrictedSaveMode { get; private set; }

	public Dictionary<int, int> customWeathers { get; private set; }

	public int customSceneId { get; set; }

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEnviromentPropType type, IReadOnlyList<int> curValueParams)
	{
		switch (type)
		{
		case ConditionEnviromentPropType.LevelParams:
			return level.GetLevelParam(curValueParams.get_Item(0));
		case ConditionEnviromentPropType.EntityActive:
			if (GetEntityByTagOrMcid(curValueParams.get_Item(0)) == null)
			{
				return 0;
			}
			return 1;
		case ConditionEnviromentPropType.EntityExist:
			if (GetEntityByTagOrMcid(curValueParams.get_Item(0), includeInactive: true) == null)
			{
				return 0;
			}
			return 1;
		case ConditionEnviromentPropType.ClientTimeDayHour:
			return level.curTimeHour;
		case ConditionEnviromentPropType.Random:
		{
			int bound = curValueParams.get_Item(0);
			return level.random.randomInt(bound);
		}
		case ConditionEnviromentPropType.Entity2SpePointWithinDistance:
		{
			int tagOrMcid = curValueParams.get_Item(0);
			int num = curValueParams.get_Item(1);
			int num2 = curValueParams.get_Item(2);
			int num3 = curValueParams.get_Item(3);
			int num4 = curValueParams.get_Item(4);
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			GetEntitiesByTagOrMcid(tagOrMcid, list);
			Vector3Logic vector3Logic = new Vector3Logic(num, num2, num3);
			int num5 = 0;
			foreach (LevelEntity item in list)
			{
				if ((vector3Logic - item.position).sqrMagnitude < (float)(num4 * num4))
				{
					num5++;
				}
			}
			ListPool<LevelEntity>.Put(list);
			return num5;
		}
		default:
			throw new Exception($"关卡逻辑层不支持的条件类型：1 - {type}");
		}
	}

	public IConditionEntityPropTypeFetcher GetPropFetcherById(int id)
	{
		return GetEntityByTagOrMcid(id);
	}

	public void Init(int cid, LevelRegionSavePOD regionSavePOD, Level level, LevelPlayer player)
	{
		CfgRegionInstance = TableCenter.regionInstance.Get(cid);
		this.level = level;
		LevelRegionPackConfig levelRegionPackConfig = LogicHelper.GetLevelRegionPackConfig(cid);
		gameplayConfig = levelRegionPackConfig.gamePlayConfig;
		players = new List<LevelPlayer>();
		terrain = new LevelRegionTerrain(cid);
		entities = new List<LevelEntity>();
		entityMap = new Dictionary<int, LevelEntity>();
		uniqueEntityMcidMap = new Dictionary<int, LevelEntity>();
		int num = 0;
		if (regionSavePOD != null)
		{
			effectIds = regionSavePOD.effectCids.Clone();
			customBgmCid = regionSavePOD.customBgmCid;
			customWeathers = regionSavePOD.customWeathers.Clone();
			customSceneId = regionSavePOD.customSceneId;
			num = regionSavePOD.modifiedEntities.Count;
		}
		Dictionary<int, LevelEntityConfig> dictionary = new Dictionary<int, LevelEntityConfig>();
		LevelEntityConfig[] entityConfigs = gameplayConfig.entityConfigs;
		foreach (LevelEntityConfig levelEntityConfig in entityConfigs)
		{
			dictionary.Add(levelEntityConfig.id, levelEntityConfig);
		}
		for (int j = 0; j < num; j++)
		{
			LevelEntityPOD levelEntityPOD = regionSavePOD.modifiedEntities.get_Item(j);
			dictionary.Remove(levelEntityPOD.normal.mcid);
			CreateEntity(levelEntityPOD.id, new LevelEntityCtorData(levelEntityPOD), isDynamic: false);
		}
		foreach (LevelEntityConfig value in dictionary.Values)
		{
			CreateEntity(level.AllocateId(), new LevelEntityCtorData(value), isDynamic: false);
		}
	}

	public void Enable()
	{
		terrain.Init();
		DoAllCreateEntityEndJobs();
	}

	public void StartEntityAI()
	{
		foreach (LevelEntity entity in entities)
		{
			entity.StartAI();
		}
	}

	public void LogicOnUpdate()
	{
		if (players.Count > 0)
		{
			_aoiUpdateFrame++;
			for (int i = 0; i < entities.Count; i++)
			{
				entities.get_Item(i).LogicOnUpdate();
			}
			terrain.LogicOnUpdate();
			if ((float)_aoiUpdateFrame >= 30f)
			{
				_aoiUpdateFrame = 0;
				for (int j = 0; j < players.Count; j++)
				{
					LevelPlayer player = players.get_Item(j);
					RefreshPlayerAOIEntities(player, refreshAreaEntity: false);
				}
			}
		}
		if (_runningElevators.Count <= 0)
		{
			return;
		}
		_elevatorUpdateFrame++;
		bool flag = false;
		if (_elevatorUpdateFrame >= 3)
		{
			_elevatorUpdateFrame = 0;
			flag = true;
		}
		for (int num = _runningElevators.Count - 1; num >= 0; num--)
		{
			LevelElevatorMoveData value = _runningElevators.get_Item(num);
			if (value.StopLeftFrame > 0)
			{
				value.StopLeftFrame--;
				_runningElevators.set_Item(num, value);
				if (value.StopLeftFrame == 0)
				{
					StopElevator(value.elevator, value.targetFloor, value.status);
					_runningElevators.RemoveAt(num);
				}
			}
			else
			{
				float num2 = Math.Min((float)(level.levelFrame - value.startFrame) / (float)value.frameDuration, 1f);
				Vector3Logic position = value.elevator.position;
				value.elevator.UpdateMove(Vector3Logic.Lerp(value.startPos, value.targetPos, num2), EntityMoveDirType.None);
				if (value.carryingEntity != null)
				{
					Vector3Logic position2 = value.carryingEntity.position + (value.elevator.position - position);
					value.carryingEntity.UpdateMove(position2, EntityMoveDirType.None);
				}
				if (flag || num2 == 1f)
				{
					NotifySyncMove(value.operatorPlayer, LevelMoveReason.TakeElevator, LevelEntityType.Normal, value.elevator, value.elevator.position, value.elevator.position, null, value.elevator.buffSpeedRatio, EntityMoveDirType.KeepRotation);
					if (value.carryingEntity != null)
					{
						NotifySyncMove(value.operatorPlayer, LevelMoveReason.TakeElevator, LevelEntityType.Hero, value.carryingEntity, value.carryingEntity.position, value.carryingEntity.position, null, value.carryingEntity.buffSpeedRatio, EntityMoveDirType.KeepRotation);
					}
				}
				if (num2 == 1f)
				{
					value.StopLeftFrame = 3;
					_runningElevators.set_Item(num, value);
				}
			}
		}
	}

	public void AddPlayer(LevelPlayer player, Vector3Logic position, Vector3Logic dirUnnormalized)
	{
		player.entity.UpdateMove(position);
		if (dirUnnormalized != Vector3Logic.zero)
		{
			player.entity.dirUnnormalized = dirUnnormalized;
		}
		players.Add(player);
		player.OnEnterRegion(this);
	}

	public void RemovePlayer(LevelPlayer player)
	{
		LevelHeroEntity entity = player.entity;
		player.region.terrain.RemoveObstacle(isStatic: false, entity.ObstacleId);
		entity.ObstacleId = 0u;
		for (int i = 0; i < _runningElevators.Count; i++)
		{
			LevelElevatorMoveData value = _runningElevators.get_Item(i);
			if (value.operatorPlayer == player)
			{
				value.operatorPlayer = null;
			}
			if (value.carryingEntity == entity)
			{
				value.carryingEntity = null;
			}
			_runningElevators.set_Item(i, value);
		}
		_enterTriggered.Remove(player.id);
		if (_entitiesInBattle.TryGetValue(player.id, out var value2))
		{
			value2.Clear();
		}
		foreach (LevelEntity entity2 in entities)
		{
			entity2.DiscardDelayedInteraction(player.id);
		}
		players.Remove(player);
		player.OnLeaveRegion();
	}

	public LevelPlayer GetPlayer(long playerId)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.id == playerId)
			{
				return levelPlayer;
			}
		}
		return null;
	}

	public LevelPlayer GetUniqPlayer()
	{
		return players.get_Item(0);
	}

	public void OnEnterRegionAfterActiveAll(LevelPlayer player)
	{
		CheckAreaChange(player);
		TriggerEnter(player);
	}

	private void TriggerEnter(LevelPlayer player)
	{
		if (_enterTriggered.Contains(player.id))
		{
			return;
		}
		_enterTriggered.Add(player.id);
		foreach (LevelEntity entity in entities)
		{
			if (entity.isAvailable)
			{
				entity.TryTriggerService(player, ServiceTriggerType.EnterRegion);
			}
		}
	}

	public void TriggerEntitiesBorn()
	{
		foreach (LevelEntity entity in entities)
		{
			if (entity.isAvailable)
			{
				entity.TryTriggerService(null, ServiceTriggerType.EntityBorn);
			}
		}
	}

	public bool InteractWithEntity(LevelPlayer player, int entityId, int delayMilliseconds)
	{
		if (delayMilliseconds < 0)
		{
			LogicLog.LogError($"交互失败，延迟不能为负数：player={player.id}, entity={entityId}, delay={delayMilliseconds}。");
			return false;
		}
		if (!player.isInMainPhasing)
		{
			LogicLog.LogError("交互失败，该玩家不在主位面。");
			return false;
		}
		LevelEntity entityById = GetEntityById(entityId);
		if (ValidInteract(player.entity, entityById) && !entityById.isOccupied && !player.entity.isOccupied && !player.isTeamWipe && (entityById.monsterTeamGroupCid == 0 || !player.isUndetectable))
		{
			int num = 101;
			ObstacleInfo obstacle = entityById.entityConfig.obstacle;
			if (obstacle != null && !obstacle.invalid)
			{
				num = obstacle.maxDisToCenter + 30 + 10;
				num = ((num < 101) ? 101 : num);
			}
			CfgEntityInteractType cfgEntityInteractType = TableCenter.entityInteractType.Get(entityById.interactType);
			if (cfgEntityInteractType == null)
			{
				LogicLog.LogError($"实体[{entityById.entityConfig.id}]上配置的interactType[{entityById.interactType}]在EntityInteractType表里找不到。");
				return false;
			}
			if (cfgEntityInteractType.IsExtendRange)
			{
				num += player.entity.cfgEntity.InteractExtendedRange;
			}
			int num2 = ((entityById.customEntityCid != 0) ? entityById.customEntityCid : entityById.entityConfig.entityCid);
			if (num2 != 0)
			{
				num += TableCenter.physicalEntity.Get(num2).ExtraInteractionDistance;
			}
			if (cfgEntityInteractType.Id == 101)
			{
				num += 120;
			}
			if ((entityById.position - player.entity.position).sqrMagnitude <= (float)(num * num))
			{
				if (delayMilliseconds > 0)
				{
					entityById.BeginDelayedInteraction(player, delayMilliseconds);
					return true;
				}
				return ExecuteInteraction(player, entityById);
			}
		}
		return false;
	}

	internal void ExecuteDelayedInteraction(LevelPlayer player, LevelEntity entity)
	{
		if (player == null || player.region != this || player.entity == null || !player.isInMainPhasing || player.isTeamWipe || player.entity.isOccupied || entity.isOccupied || entity.interactType == 0 || !ValidInteract(player.entity, entity))
		{
			LogicLog.LogError($"延迟交互被忽略：玩家或实体状态已失效，player={player?.id}, entity={entity.id}, region={CfgRegionInstance.Id}。");
		}
		else if (entity.monsterTeamGroupCid != 0 && player.isUndetectable)
		{
			LogicLog.LogError($"延迟战斗交互被忽略：玩家当前不能进入战斗，player={player.id}, entity={entity.id}。");
		}
		else
		{
			ExecuteInteraction(player, entity);
		}
	}

	private bool ExecuteInteraction(LevelPlayer player, LevelEntity entity)
	{
		if (entity.monsterTeamGroupCid != 0)
		{
			BattleTeamId strikeTeam = (entity.IsEntityInSight(player.entity) ? BattleTeamId.Null : BattleTeamId.Red);
			return TryStartBattle(player, entity, strikeTeam);
		}
		return LevelServiceModule.TriggerInteractiveEntity(player, entity, ServiceTriggerType.Interact);
	}

	private bool ValidInteract(LevelHeroEntity heroEntity, LevelEntity entity, bool mute = false)
	{
		if (entity == null)
		{
			LogicLog.LogWarning("交互验证失败，实体为空。");
			return false;
		}
		if (!entity.isAvailable)
		{
			LogicLog.LogWarning("交互验证失败，实体状态为休眠或移除。");
			return false;
		}
		if (heroEntity.navigator.isPhysical)
		{
			if (heroEntity.houseEntity != null)
			{
				if (heroEntity.houseEntity != entity && !heroEntity.houseEntity.GetEntityOBBRect().Contains(entity.position))
				{
					if (!mute)
					{
						LogicLog.LogWarning("交互验证失败，英雄在房间内而实体不在。");
					}
					return false;
				}
			}
			else
			{
				LevelEntity levelEntity = null;
				if (heroEntity.isOccupied)
				{
					levelEntity = heroEntity.GetInteractingEntity(EntityOccupationStatus.UseElevator) as LevelEntity;
				}
				if (levelEntity != null && IsRunningElevator(levelEntity.id))
				{
					if (!mute)
					{
						LogicLog.LogWarning("交互验证失败，电梯还未停止。");
					}
					return false;
				}
			}
		}
		else if (heroEntity.isOccupied || entity.isOccupied)
		{
			if (!mute)
			{
				LevelEntity levelEntity2 = (heroEntity.isOccupied ? (heroEntity.GetAnyInteractingEntity() as LevelEntity) : entity);
				string text = string.Empty;
				int num = 0;
				if (levelEntity2?.entityConfig != null)
				{
					if (levelEntity2.entityConfig.infoCid != 0)
					{
						CfgLevelEntityInfo cfgLevelEntityInfo = TableCenter.levelEntityInfo.Get(levelEntity2.entityConfig.infoCid);
						text = cfgLevelEntityInfo.Name;
						num = cfgLevelEntityInfo.Id;
					}
					else
					{
						text = levelEntity2.entityConfig.id.ToString();
						num = levelEntity2.entityConfig.id;
					}
				}
				LogicLog.LogWarning(heroEntity.isOccupied ? $"$level={level.cfgLevel.Id}, 交互验证失败，英雄被实体[{entity.entityConfig.id}]->[{num}]【{text}】占用。注：如果实体名为空，可能是因为某些功能策划要求支持群体，且同时存在占用，但获取交互实体接口暂不支持多个实体（如对话气泡））" : $"$level={level.cfgLevel.Id}, 交互验证失败，实体【{text}】被占用 {levelEntity2?.DebugOccupationLog()}");
			}
			return false;
		}
		return true;
	}

	public bool TryStartBattle(LevelPlayer player, LevelEntity entity, BattleTeamId strikeTeam, int customEntityMonsterTGCid = 0)
	{
		if (player.level == null)
		{
			return false;
		}
		if (player.isUndetectable)
		{
			return false;
		}
		if (player.entity.isOccupied)
		{
			LogicLog.LogError("触发战斗失败：玩家已处于占用状态：" + player.entity.DebugOccupationLog() + "。");
			return false;
		}
		if (entity.isOccupied)
		{
			LogicLog.LogError($"触发战斗失败：实体[mcid: {entity.entityConfig.id}]已处于占用状态：{entity.DebugOccupationLog()}。");
			return false;
		}
		if (!_entitiesInBattle.TryGetValue(player.id, out var value))
		{
			value = new List<LevelEntity>();
			_entitiesInBattle.Add(player.id, value);
		}
		try
		{
			int num = entity.monsterTeamGroupCid;
			if (customEntityMonsterTGCid != 0)
			{
				num = customEntityMonsterTGCid;
				_execBattleCustomMonsterTGCid.set_Item(player.id, num);
			}
			player.entity.OccupiedBy(EntityOccupationStatus.Battle, num, entity);
			entity.OccupiedBy(EntityOccupationStatus.Battle, 0, player.entity);
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			List<int> list2 = ListPool<int>.Get();
			list2.Add(num);
			value.Add(entity);
			terrain.QuadSearchEntity(list, player.entity.position);
			foreach (LevelEntity item in list)
			{
				if (item != entity && item.monsterTeamGroupCid != 0)
				{
					LgChaseEnemyComponent component = item.GetComponent<LgChaseEnemyComponent>();
					if (component != null && component.lockingEntity == player.entity)
					{
						list2.Add(item.monsterTeamGroupCid);
						item.OccupiedBy(EntityOccupationStatus.Battle, 0, player.entity);
						value.Add(item);
					}
				}
			}
			StartBattle(player, list2, strikeTeam);
			ListPool<LevelEntity>.Put(list);
			ListPool<int>.Put(list2);
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
			entity.ReleaseOccupation(EntityOccupationStatus.Battle);
			foreach (LevelEntity item2 in value)
			{
				item2.ReleaseOccupation(EntityOccupationStatus.Battle);
			}
			value.Clear();
			_entitiesInBattle.Remove(player.id);
			player.entity.ReleaseOccupation(EntityOccupationStatus.Battle);
			_execBattleCustomMonsterTGCid.Remove(player.id);
		}
		return true;
	}

	public void StartBattle(LevelPlayer player, List<int> monsterTeamGroupCids, BattleTeamId strikeTeam)
	{
		int num = monsterTeamGroupCids.get_Item(0);
		CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(num);
		int battleScene = 0;
		if (cfgMonsterTeamGroup.BattleScene.Count == 1)
		{
			battleScene = cfgMonsterTeamGroup.BattleScene.get_Item(0);
		}
		else if (cfgMonsterTeamGroup.BattleScene.Count == 2)
		{
			battleScene = (level.CheckIsNight() ? cfgMonsterTeamGroup.BattleScene.get_Item(1) : cfgMonsterTeamGroup.BattleScene.get_Item(0));
		}
		CreateBattlePOD battlePOD = new CreateBattlePOD
		{
			id = LogicHelper.AllocGUID(),
			battleType = BattleType.Level,
			randomSeed = level.random.randomInt(int.MaxValue),
			battleScene = battleScene,
			hostPlayerId = player.id,
			isLocal = level.isLocal,
			strikeTeam = strikeTeam,
			unsafe_redTeams = CreatePlayerTeam(player),
			unsafe_blueTeams = CreateMonsterTeam(monsterTeamGroupCids),
			unsafe_allPlayers = new List<long> { player.id },
			successId = cfgMonsterTeamGroup.BattleSuccID,
			monsterTeamGroupCid = num
		};
		LogicPlayerPOD logicPlayerPOD = new LogicPlayerPOD();
		logicPlayerPOD.pid = player.id;
		logicPlayerPOD.name = player.logicPlayer.name;
		foreach (int monsterTeamGroupCid in monsterTeamGroupCids)
		{
			CfgMonsterTeamGroup cfgMonsterTeamGroup2 = TableCenter.monsterTeamGroup.Get(monsterTeamGroupCid);
			List<int> list = ListPool<int>.Get();
			list.Add(cfgMonsterTeamGroup2.Tag);
			LogicQuestModule.Instance.TargetListen(player.logicPlayer, QuestTargetType.FightWithMonster, list);
			ListPool<int>.Put(list);
		}
		Singleton<SLevelLogicModule>.Instance.StartBattle(player, battlePOD, logicPlayerPOD);
	}

	private List<BattleTeamPOD> CreatePlayerTeam(LevelPlayer player)
	{
		List<BattleUnitPOD> list = new List<BattleUnitPOD>();
		BattleTeamPOD battleTeamPOD = new BattleTeamPOD
		{
			teamIndex = 0,
			unsafe_units = list
		};
		CfgItem cfgItem = null;
		foreach (LogicItemData value in player.logicPlayer.items.Values)
		{
			if (value.cfg.Type == ItemType.Food)
			{
				cfgItem = value.cfg;
				break;
			}
		}
		foreach (KeyValuePair<int, LevelFormationHeroData> hero in player.logicPlayer.formation.heroes)
		{
			if (!hero.Value.HasHero)
			{
				continue;
			}
			int formationIndex = hero.Key - 1;
			LogicHeroData heroData = hero.Value.heroData;
			int pet = ((heroData.petId != 0L) ? player.logicPlayer.pets.get_Item(heroData.petId).cid : 0);
			int num = heroData.attrs[1];
			int num2 = heroData.attrs[7];
			heroData.attrs[1] = GetHeroSpeAttrValue(player.heroHpMap, heroData.id, heroData.attrs[2]);
			heroData.attrs[7] = GetHeroSpeAttrValue(player.heroSpMap, heroData.id, heroData.attrs[8]);
			BattleUnitPOD battleUnitPOD = UnitFactory.CreateHeroPOD(heroData.cid, heroData.skinCid, heroData.attrs, heroData.allSkills, heroData.level, heroData.equips, heroData.accessory, pet);
			heroData.attrs[1] = num;
			heroData.attrs[7] = num2;
			battleUnitPOD.pid = player.id;
			battleUnitPOD.formationIndex = formationIndex;
			battleUnitPOD.leader = heroData.id == player.logicPlayer.formation.leaderHeroId;
			if (cfgItem != null)
			{
				for (int i = 0; i < cfgItem.AttTypes.Count; i++)
				{
					int num3 = cfgItem.AttTypes.get_Item(i);
					int num4 = cfgItem.AttValues.get_Item(i);
					battleUnitPOD.attrs[num3] += num4;
					CfgAttribute cfgAttribute = TableCenter.attribute.Get(num3);
					battleUnitPOD.attrs[num3] = Math.Clamp(battleUnitPOD.attrs[num3], cfgAttribute.Min, cfgAttribute.Max);
					if (num3 == 2)
					{
						battleUnitPOD.attrs[1] += num4;
						CfgAttribute cfgAttribute2 = TableCenter.attribute.Get(1);
						battleUnitPOD.attrs[1] = Math.Clamp(battleUnitPOD.attrs[1], cfgAttribute2.Min, cfgAttribute2.Max);
					}
				}
			}
			if (!hero.Value.isBench)
			{
				list.Add(battleUnitPOD);
			}
			else
			{
				battleTeamPOD.substitute = battleUnitPOD;
			}
		}
		return new List<BattleTeamPOD> { battleTeamPOD };
	}

	private int GetHeroSpeAttrValue(Dictionary<long, int> map, long heroId, int defaultValue)
	{
		if (map != null && map.TryGetValue(heroId, out var value))
		{
			return value;
		}
		return defaultValue;
	}

	private List<BattleTeamPOD> CreateMonsterTeam(List<int> monsterTeamGroupCids)
	{
		List<BattleTeamPOD> list = new List<BattleTeamPOD>();
		foreach (int monsterTeamGroupCid in monsterTeamGroupCids)
		{
			CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(monsterTeamGroupCid);
			for (int i = 0; i < cfgMonsterTeamGroup.MonsterTeamID.Count; i++)
			{
				list.Add(UnitFactory.CreateMonsterTeamPOD(cfgMonsterTeamGroup.MonsterTeamID.get_Item(i)));
			}
		}
		return list;
	}

	public void EndBattle(LevelPlayer player, BattleResultType battleResult, BattleEndData data)
	{
		foreach (BattleUnitStatistics statistic in data.statistics)
		{
			BattleUnitPOD unit = statistic.unit;
			if (unit.pid != player.id)
			{
				continue;
			}
			LevelHero formationHero = player.GetFormationHero(unit.configID);
			if (formationHero != null)
			{
				int num = unit.attrs[1];
				if (battleResult == BattleResultType.Success && num <= 0)
				{
					num = 1;
				}
				int sP = unit.attrs[7];
				formationHero.SetHP(num);
				formationHero.SetSP(sP);
			}
		}
		player.entity.ReleaseOccupation(EntityOccupationStatus.Battle);
		if (!_entitiesInBattle.TryGetValue(player.id, out var value) || value == null || value.Count == 0)
		{
			LogicLog.LogFatal($"玩家 {player.id} 不在战斗缓存中");
			return;
		}
		TrigValueTypeParam valueTypeParam = new TrigValueTypeParam
		{
			param1 = (int)battleResult
		};
		player.TriggerBuffService(ServiceTriggerType.EndBattle, null, valueTypeParam);
		if (value == null)
		{
			return;
		}
		if (battleResult == BattleResultType.Success)
		{
			try
			{
				List<RawItemData> list = ListPool<RawItemData>.Get();
				foreach (LevelEntity item in value)
				{
					int value2 = item.monsterTeamGroupCid;
					if (value2 == 0 && !_execBattleCustomMonsterTGCid.TryGetValue(player.id, out value2))
					{
						LogicLog.LogFatal($"战斗不是由怪物（而是特殊执行）发起，且玩家[{player.id}]对应的策划指定的怪物队伍组id找不到。");
						continue;
					}
					CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(value2);
					List<int> list2 = ListPool<int>.Get();
					list2.Add(cfgMonsterTeamGroup.Tag);
					LogicQuestModule.Instance.TargetListen(player.logicPlayer, QuestTargetType.FightMonsterWin, list2);
					ListPool<int>.Put(list2);
					List<int> list3 = ListPool<int>.Get();
					list3.Add(cfgMonsterTeamGroup.Type);
					LogicQuestModule.Instance.TargetListen(player.logicPlayer, QuestTargetType.FIGHT_MONSTER_WIN_WITH_TYPE, list3);
					ListPool<int>.Put(list3);
					List<RawItemData> collection = LogicDropModule.Instance.Drop(player, cfgMonsterTeamGroup.DropID);
					list.AddRange(collection);
				}
				foreach (int deadMonster in data.deadMonsters)
				{
					CfgMonster cfgMonster = TableCenter.monster.Get(deadMonster);
					List<RawItemData> collection2 = LogicDropModule.Instance.Drop(player, cfgMonster.LevelSpeDropID);
					list.AddRange(collection2);
				}
				if (list.Count > 0)
				{
					List<int> list4 = ListPool<int>.Get();
					foreach (RawItemData item2 in list)
					{
						list4.Add(item2.cid);
						list4.Add(item2.num);
					}
					LogicItemModule.Instance.AddItem(player.logicPlayer, list4, 10002);
					ListPool<int>.Put(list4);
					LevelEntity entity = value.get_Item(0);
					player.region.NotifyDrop(player, entity, list);
				}
				ListPool<RawItemData>.Put(list);
			}
			catch (Exception e)
			{
				LogicLog.LogException(e);
			}
		}
		foreach (LevelEntity item3 in value)
		{
			item3.ReleaseOccupation(EntityOccupationStatus.Battle);
			if (battleResult == BattleResultType.Failed)
			{
				item3.StartAI();
			}
			item3.TryTriggerService(player, ServiceTriggerType.EndBattle, null, valueTypeParam);
		}
		value.Clear();
		_entitiesInBattle.Remove(player.id);
		_execBattleCustomMonsterTGCid.Remove(player.id);
	}

	public void StartGuideBattle(LevelPlayer player, int localBattleCid, int conectingLoadingType, LevelEntity triggerBattleEntity)
	{
		player.level.CheckSaveInstantly();
		player.entity.OccupiedBy(EntityOccupationStatus.Battle, localBattleCid, triggerBattleEntity);
		triggerBattleEntity?.OccupiedBy(EntityOccupationStatus.Battle, 0, player.entity);
		SLevelLogicModule.NetCore.SC_NotifyStartGuideBattle(player.session, localBattleCid, conectingLoadingType);
	}

	public void EndGuideBattle(LevelPlayer player, BattleResultType battleResult)
	{
		LevelEntity obj = player.entity.GetInteractingEntity(EntityOccupationStatus.Battle) as LevelEntity;
		TrigValueTypeParam valueTypeParam = new TrigValueTypeParam
		{
			param1 = (int)battleResult
		};
		player.entity.ReleaseOccupation(EntityOccupationStatus.Battle);
		obj?.ReleaseOccupation(EntityOccupationStatus.Battle);
		player.TriggerBuffService(ServiceTriggerType.EndBattle, null, valueTypeParam);
		obj?.TryTriggerService(player, ServiceTriggerType.EndBattle, null, valueTypeParam);
	}

	public bool MoveTrigger(LevelPlayer player, LevelEntity entity)
	{
		if (entity.isAvailable && ValidInteract(player.entity, entity, mute: true) && entity.TryTriggerService(player, ServiceTriggerType.MoveInRange))
		{
			return true;
		}
		return false;
	}

	public bool Move(LevelPlayer player, Vector3Logic position, bool needSync = true)
	{
		if (!player.isInMainPhasing)
		{
			return false;
		}
		LevelHeroEntity entity = player.entity;
		if (entity.IsInFreezeMoveOccupationStatus())
		{
			return false;
		}
		Vector3Logic position2 = entity.position;
		bool flag = player.ClientMoveHero(position);
		if (flag)
		{
			entity.EntityDisNowToPrev();
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			terrain.QuadSearchEntity(list, entity.position);
			bool flag2 = false;
			for (int i = 0; i < list.Count; i++)
			{
				LevelEntity levelEntity = list.get_Item(i);
				float sqrMagnitude = (levelEntity.position - entity.position).sqrMagnitude;
				if (sqrMagnitude <= 360000f)
				{
					entity.UpdateEntityDisForTrig(levelEntity.id, sqrMagnitude);
				}
				if (!flag2)
				{
					if (levelEntity.monsterTeamGroupCid != 0 && sqrMagnitude < 1225f)
					{
						flag2 = TryStartBattle(player, levelEntity, BattleTeamId.Null);
					}
					else if (!flag2)
					{
						flag2 = MoveTrigger(player, levelEntity);
					}
				}
			}
			ListPool<LevelEntity>.Put(list);
			CheckAreaChange(player);
		}
		if (needSync)
		{
			if (flag)
			{
				NotifySyncMove(player, LevelMoveReason.Move, LevelEntityType.Hero, entity, entity.position, entity.position, null, entity.buffSpeedRatio, EntityMoveDirType.KeepVertical);
			}
			else
			{
				NotifySyncMove(player, LevelMoveReason.MoveFail, LevelEntityType.Hero, entity, position2, position2, null, entity.buffSpeedRatio, EntityMoveDirType.KeepVertical);
			}
		}
		return flag;
	}

	public void CheckAllPlayerAreaChange()
	{
		if (players.Count == 0)
		{
			return;
		}
		foreach (LevelPlayer player in players)
		{
			CheckAreaChange(player);
		}
	}

	private void CheckAreaChange(LevelPlayer player)
	{
		if (_areaEntities.Count <= 0)
		{
			return;
		}
		LevelHeroEntity entity = player.entity;
		LevelEntity areaEntity = entity.areaEntity;
		int areaEntityId = 0;
		LevelEntity levelEntity = null;
		foreach (LevelEntity areaEntity2 in _areaEntities)
		{
			if (areaEntity2.isAvailable && CheckIntersect(entity, areaEntity2))
			{
				areaEntityId = areaEntity2.id;
				levelEntity = areaEntity2;
				break;
			}
		}
		entity.SetAreaEntityId(areaEntityId);
		bool num = levelEntity != null && levelEntity != areaEntity;
		if (areaEntity != null && levelEntity != areaEntity)
		{
			areaEntity.TryTriggerService(player, ServiceTriggerType.EnterOrLeaveArea, null, new TrigValueTypeParam
			{
				param1 = 0
			});
		}
		if (num)
		{
			levelEntity.TryTriggerService(player, ServiceTriggerType.EnterOrLeaveArea, null, new TrigValueTypeParam
			{
				param1 = 1
			});
		}
	}

	public LevelEntity GetNearestPortal(LevelPlayer player)
	{
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (_bornPointEntity != null)
		{
			list.Add(_bornPointEntity);
		}
		foreach (LevelEntity checkPoint in _checkPoints)
		{
			if (checkPoint.isCheckPointActive && checkPoint.entityConfig.mapUIEntityCid != 0)
			{
				list.Add(checkPoint);
			}
		}
		float num = 2.1474836E+09f;
		LevelEntity levelEntity = null;
		foreach (LevelEntity item in list)
		{
			float sqrMagnitude = (item.position - player.entity.position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				levelEntity = item;
			}
		}
		ListPool<LevelEntity>.Put(list);
		if (levelEntity != null)
		{
			return levelEntity;
		}
		return null;
	}

	public bool InnerTeleport(LevelPlayer player, Vector3Logic position, Vector3Logic dirUnnormalized = default(Vector3Logic), bool isNotify = false, LevelMoveReason teleportReason = LevelMoveReason.Teleport)
	{
		if (!player.isInMainPhasing)
		{
			LogicLog.LogImportantWarning($"InnerTeleport level = {player.level.cfgLevel.Id}, 传送失败，该玩家不在主位面");
			return false;
		}
		LevelHeroEntity entity = player.entity;
		Vector3Logic position2 = entity.position;
		bool flag = player.entity.Teleport(position);
		if (flag)
		{
			if (dirUnnormalized != Vector3Logic.zero)
			{
				player.entity.dirUnnormalized = dirUnnormalized;
			}
			CheckAreaChange(player);
			if (isNotify)
			{
				NotifySyncMove(player, teleportReason, LevelEntityType.Hero, entity, position, position, null, 1f, EntityMoveDirType.KeepVertical);
				if (dirUnnormalized != Vector3Logic.zero)
				{
					UpdateEntityRotationY(player, entity, LevelEntityType.Hero, (int)Vector3Logic.DirectionToEulerXy(dirUnnormalized.normalized).y, isInstantly: true);
					return flag;
				}
			}
		}
		else if (isNotify)
		{
			NotifySyncMove(player, LevelMoveReason.MoveFail, LevelEntityType.Hero, entity, position2, position2, null, 1f, EntityMoveDirType.KeepVertical);
		}
		return flag;
	}

	public LevelEntity CreateEntity(int id, LevelEntityCtorData data, bool isDynamic)
	{
		LevelEntity levelEntity = ClassPool.Get<LevelEntity>();
		if (!levelEntity.Init(id, this, data))
		{
			ClassPool.Put(levelEntity);
			return null;
		}
		entities.Add(levelEntity);
		entityMap.Add(levelEntity.id, levelEntity);
		if (level.IsDroppedEntity(levelEntity.entityConfig.id))
		{
			levelEntity.curAnimationCid = 124;
		}
		if (isDynamic)
		{
			uniqueEntityMcidMap.Remove(levelEntity.mcid);
			CreateEntityEnd(levelEntity, true, startAINow: true);
		}
		else
		{
			uniqueEntityMcidMap.Add(levelEntity.mcid, levelEntity);
		}
		return levelEntity;
	}

	public void DoAllCreateEntityEndJobs()
	{
		foreach (LevelEntity entity in entities)
		{
			CreateEntityEnd(entity, null, startAINow: false);
		}
	}

	private void CreateEntityEnd(LevelEntity entity, bool? customMeetShowCondition, bool startAINow)
	{
		if (!customMeetShowCondition.HasValue)
		{
			entity.meetShowCondition = LgLevelEntityUtil.CheckEntityShow(level.GetHostPlayer(), entity);
		}
		else
		{
			entity.meetShowCondition = customMeetShowCondition.Value;
		}
		if (entity.isAvailable)
		{
			entity.EnableFunction(startAI: false);
		}
	}

	public bool AddEntityObstacle(LevelEntity entity)
	{
		ObstacleInfo obstacle = entity.entityConfig.obstacle;
		if (obstacle != null && !obstacle.invalid && !obstacle.isClient)
		{
			entity.ObstacleId = terrain.AddObstacle(entity.position, entity.dir, entity.entityConfig.obstacle, 150);
			return entity.ObstacleId != 0;
		}
		return false;
	}

	public void RemoveEntityObstacle(LevelEntity entity)
	{
		if (entity.ObstacleId != 0)
		{
			terrain.RemoveObstacle(entity.entityConfig.obstacle.isStatic, entity.ObstacleId);
		}
	}

	public void ChangeEntityAgentSpeed(LevelEntity entity, int speed, int acceleration)
	{
		if (entity.ObstacleId != 0)
		{
			terrain.ChangeAgentSpeed(entity.ObstacleId, speed, acceleration);
		}
	}

	public void CacheSpeEntity(LevelEntity entity, LevelEntityTag speTag, bool isActive)
	{
		switch (speTag)
		{
		case LevelEntityTag.DefaultBorn:
			_bornPointEntity = (isActive ? entity : null);
			break;
		case LevelEntityTag.CheckPoint:
			if (isActive)
			{
				_checkPoints.Add(entity);
			}
			else
			{
				_checkPoints.Remove(entity);
			}
			break;
		}
	}

	public void RemoveEntitys(List<LevelEntity> entities)
	{
		foreach (LevelEntity entity in entities)
		{
			RemoveEntity(entity);
		}
	}

	public void RemoveEntity(LevelEntity entity)
	{
		entity.SetActive(false);
		entity.OnRemove();
	}

	public LevelEntity GetEntityByTagOrMcid(int tagOrMcid, bool includeInactive = false, bool includeRemoved = false)
	{
		if (LgLevelEntityUtil.IsTag(tagOrMcid))
		{
			return GetEntityByTag((ushort)tagOrMcid, includeInactive, includeRemoved);
		}
		return GetEntityByMcid(tagOrMcid, includeInactive, includeRemoved);
	}

	private LevelEntity GetEntityByTag(ushort tag, bool includeInactive, bool includeRemoved)
	{
		foreach (LevelEntity entity in entities)
		{
			if (entity.tags.Contains(tag) && (includeInactive || entity.isActive) && (includeRemoved || !entity.isRemoved))
			{
				return entity;
			}
		}
		return null;
	}

	public LevelEntity GetEntityById(int id, bool includeInactive = false, bool includeRemoved = false)
	{
		if (entityMap.TryGetValue(id, out var value) && (includeInactive || value.isActive) && (includeRemoved || !value.isRemoved))
		{
			return value;
		}
		return null;
	}

	public void GetEntitiesByTagOrMcid(int tagOrMcid, List<LevelEntity> resultList, bool includeInactive = false, bool includeRemoved = false)
	{
		if (LgLevelEntityUtil.IsTag(tagOrMcid))
		{
			GetEntitiesByTag((ushort)tagOrMcid, resultList, includeInactive, includeRemoved);
		}
		else
		{
			GetEntitiesByMcid(tagOrMcid, resultList, includeInactive, includeRemoved);
		}
	}

	private void GetEntitiesByTag(ushort tag, List<LevelEntity> resultList, bool includeInactive, bool includeRemoved)
	{
		foreach (LevelEntity entity in entities)
		{
			if (entity.tags.Contains(tag) && (includeInactive || entity.isActive) && (includeRemoved || !entity.isRemoved))
			{
				resultList.Add(entity);
			}
		}
	}

	public void GetAllEntities(List<LevelEntity> resultList)
	{
		foreach (LevelEntity entity in entities)
		{
			resultList.Add(entity);
		}
	}

	private LevelEntity GetEntityByMcid(int mcid, bool includeInactive = false, bool includeRemoved = false)
	{
		if (uniqueEntityMcidMap.TryGetValue(mcid, out var value) && (includeInactive || value.isActive) && (includeRemoved || !value.isRemoved))
		{
			return value;
		}
		for (int i = 0; i < entities.Count; i++)
		{
			value = entities.get_Item(i);
			if (value.entityConfig.id == mcid && (includeInactive || value.isActive) && (includeRemoved || !value.isRemoved))
			{
				return value;
			}
		}
		return null;
	}

	public void GetEntitiesByMcid(int mcid, List<LevelEntity> resultEntities, bool includeInactive = false, bool includeRemoved = false)
	{
		if (uniqueEntityMcidMap.TryGetValue(mcid, out var value) && (includeInactive || value.isActive) && (includeRemoved || !value.isRemoved))
		{
			resultEntities.Add(value);
			return;
		}
		for (int i = 0; i < entities.Count; i++)
		{
			value = entities.get_Item(i);
			if (value.entityConfig.id == mcid && (includeInactive || value.isActive) && (includeRemoved || !value.isRemoved))
			{
				resultEntities.Add(value);
			}
		}
	}

	public int HeroJump(LevelPlayer player, int entityId, float dirX, float dirZ)
	{
		LevelEntity entityById = GetEntityById(entityId);
		if (entityById == null)
		{
			return 7;
		}
		LevelHeroEntity entity = player.entity;
		if (!CheckIntersect(entity, entityById))
		{
			return 8;
		}
		if (!(entityById.GetDynamicParam(EntityDynamicParamType.Ledge) is EntityParamLedgeData entityParamLedgeData))
		{
			return 5;
		}
		Vector3Logic position = entity.position + entityById.dir * entityParamLedgeData.jumpDistance;
		position.y += entityParamLedgeData.jumpHeight;
		if (InnerTeleport(player, position, Vector3Logic.zero, isNotify: false, LevelMoveReason.ShortTeleport))
		{
			return 0;
		}
		return 9;
	}

	public bool CheckIntersect(LevelHeroEntity heroEntity, LevelEntity entity)
	{
		Vector3Logic position = heroEntity.position;
		Vector3Logic position2 = entity.position;
		float num = position2.y - (float)entity.triggerRectHalfHeight;
		float num2 = position2.y + (float)entity.triggerRectHalfHeight;
		if (position.y > num2 || position.y < num)
		{
			return false;
		}
		FixedOBBRect fixedOBBRect = new FixedOBBRect(position, heroEntity.obbSize, 0f);
		FixedOBBRect entityOBBRect = entity.GetEntityOBBRect();
		return fixedOBBRect.IsIntersecting(entityOBBRect);
	}

	private void GetTrigRectIntersectEntities(LevelPlayer player, List<LevelEntity> resultList, bool checkEntityTriggerRectHeight = true)
	{
		LevelHeroEntity entity = player.entity;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		terrain.BvhSearchEntity(list, entity.position, entity.obbSize, 0);
		foreach (LevelEntity item in list)
		{
			if (CheckIntersect(entity, item) && (!checkEntityTriggerRectHeight || item.IsInTriggerRectHeightRange(entity.position)))
			{
				resultList.Add(item);
			}
		}
		ListPool<LevelEntity>.Put(list);
	}

	private void GetTrigRectIntersectEntities(LevelPlayer player, List<int> limitEntityIds, List<LevelEntity> resultList)
	{
		LevelHeroEntity entity = player.entity;
		foreach (int limitEntityId in limitEntityIds)
		{
			LevelEntity entityById = GetEntityById(limitEntityId);
			if (CheckIntersect(entity, entityById) && entityById.IsInTriggerRectHeightRange(entity.position))
			{
				resultList.Add(entityById);
			}
		}
	}

	public int SwitchPhysicNavMode(LevelPlayer player, bool isPhysical, Vector3Logic exitPhysicPos)
	{
		LevelHeroEntity entity = player.entity;
		LevelEntity levelEntity2;
		if (isPhysical)
		{
			if (entity.isOccupied || entity.houseEntity != null)
			{
				return 11;
			}
			LevelEntity levelEntity = null;
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			GetTrigRectIntersectEntities(player, list);
			float num = float.MaxValue;
			foreach (LevelEntity item in list)
			{
				if (item.GetPhysicType() != EntityDynamicParamType.None)
				{
					float num2 = Math.Abs(item.position.y - entity.position.y);
					if (!(num2 > 30f) && num2 < num)
					{
						num = num2;
						levelEntity = item;
					}
				}
			}
			ListPool<LevelEntity>.Put(list);
			if (levelEntity == null)
			{
				return 8;
			}
			entity.enterPhysicAreaPos = entity.position;
			entity.houseEntity = levelEntity;
			levelEntity2 = levelEntity;
		}
		else
		{
			if (!entity.isOccupied && entity.houseEntity == null)
			{
				return 10;
			}
			if (entity.houseEntity == null)
			{
				LogicLog.LogError("切换网格寻路模式出错：当前未处于物理寻路模式特殊实体占用状态。");
				return 10;
			}
			if (!ValidPositionFromPhysicToRecast(player, exitPhysicPos, entity.enterPhysicAreaPos))
			{
				return 8;
			}
			levelEntity2 = entity.houseEntity;
			entity.houseEntity = null;
			entity.enterPhysicAreaPos = default;
		}
		player.entity.navigator.SwitchPhysicNavMode(levelEntity2);
		TrigValueTypeParam valueTypeParam = new TrigValueTypeParam
		{
			param1 = (isPhysical ? 1 : 0)
		};
		levelEntity2.TryTriggerService(player, ServiceTriggerType.SwitchPhysicalArea, null, valueTypeParam);
		if (player.entityFollowingMe != null)
		{
			player.entityFollowingMe.TryTriggerService(player, ServiceTriggerType.SwitchPhysicalArea, null, valueTypeParam);
		}
		return 0;
	}

	private bool ValidPositionFromPhysicToRecast(LevelPlayer player, Vector3Logic clientHeroPos, Vector3Logic referencePos)
	{
		if ((clientHeroPos - referencePos).sqrMagnitude > 40000f)
		{
			LogicLog.LogError($"切换网格寻路模式出错：英雄位置离合法位置太远。合法参考点位置:{referencePos / 100f}。");
			return false;
		}
		if (!terrain.TryMove(clientHeroPos, referencePos, out var _))
		{
			LogicLog.LogError($"切换网格寻路模式出错：英雄位置无法行进到合法位置。合法参考点位置:{referencePos / 100f}。");
			return false;
		}
		InnerTeleport(player, clientHeroPos, Vector3Logic.zero, isNotify: false, LevelMoveReason.ShortTeleport);
		return true;
	}

	public int TriggerEntityState(LevelPlayer player, int entityId, int state)
	{
		if (entityMap.TryGetValue(entityId, out var value))
		{
			TrigValueTypeParam valueTypeParam = new TrigValueTypeParam
			{
				param1 = state
			};
			value.TryTriggerService(player, ServiceTriggerType.EntityState, null, valueTypeParam);
			return 0;
		}
		LogicLog.LogError("触发实体状态错误。没有找到实体：" + entityId);
		return 7;
	}

	public void HandleEntityByPlayerRevive(LevelPlayer player)
	{
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		List<LevelEntity> list2 = ListPool<LevelEntity>.Get();
		foreach (LevelEntity entity in entities)
		{
			if (entity.isNonpersistent)
			{
				list.Add(entity);
			}
			else if (entity.isActive)
			{
				list2.Add(entity);
			}
		}
		ResetEntities(player, list, cleanBuffEvenIsSave: true);
		List<LevelBuffChangeParam> list3 = ListPool<LevelBuffChangeParam>.Get();
		foreach (LevelEntity item2 in list2)
		{
			List<int> list4 = ListPool<int>.Get();
			item2.buffManager?.RemoveAll(cleanBuffEvenIsSave: false, list4);
			foreach (int item3 in list4)
			{
				LevelBuffChangeParam item = new LevelBuffChangeParam(LevelBuffHostType.Entity, item2, LevelBuffOperationType.Remove, null, item3);
				list3.Add(item);
			}
			ListPool<int>.Put(list4);
		}
		NotifyBuffChange(list3);
		ListPool<LevelBuffChangeParam>.Put(list3);
		ListPool<LevelEntity>.Put(list);
		ListPool<LevelEntity>.Put(list2);
	}

	public void ResetEntities(LevelPlayer player, List<LevelEntity> entities, bool cleanBuffEvenIsSave)
	{
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		List<LevelEntity> list2 = ListPool<LevelEntity>.Get();
		foreach (LevelEntity entity in entities)
		{
			bool isAvailable = entity.isAvailable;
			entity.Reset(cleanBuffEvenIsSave);
			if (entity.isAvailable)
			{
				list.Add(entity);
			}
			else if (isAvailable != entity.isAvailable)
			{
				list2.Add(entity);
			}
		}
		if (list.Count > 0)
		{
			UpdateEntities(player, list, LevelEntityShowHideAction.None, stopMoveAndSyncPos: true);
		}
		if (list2.Count > 0)
		{
			UpdateRemoveEntities(player, list2, LevelEntityShowHideAction.None);
		}
		ListPool<LevelEntity>.Put(list);
		ListPool<LevelEntity>.Put(list2);
	}

	public void StartElevator(LevelPlayer player, LevelEntity elevator, int targetFloor, bool isRideMode)
	{
		elevator.SetInteractType(1, syncToClientIfChanged: false);
		LevelHeroEntity entity = player.entity;
		if (isRideMode)
		{
			Vector3Logic position = entity.position;
			if (!LgLevelEntityUtil.XYCenterRectContains(position, elevator.position, elevator.triggerRect))
			{
				RectInt triggerRect = elevator.triggerRect;
				Vector3Logic vector3Logic = LgLevelEntityUtil.GetNearestPosFromXYCenterRect(rect: new RectInt(triggerRect.X, triggerRect.Y, (int)((float)triggerRect.Width * 0.95f), (int)((float)triggerRect.Height * 0.95f)), targetPos: position, rectEntityPos: elevator.position);
				entity.UpdateMove(vector3Logic, EntityMoveDirType.None);
				NotifySyncMove(player, LevelMoveReason.MoveFail, LevelEntityType.Hero, entity, vector3Logic, vector3Logic, null, entity.buffSpeedRatio, EntityMoveDirType.KeepVertical);
			}
			entity.OccupiedBy(EntityOccupationStatus.UseElevator, 0, elevator);
		}
		EntityOccupationStatus status = (isRideMode ? EntityOccupationStatus.UseElevator : EntityOccupationStatus.CallElevator);
		elevator.OccupiedBy(status, 0, entity);
		Vector3Logic vector3Logic2 = (elevator.GetDynamicParam(EntityDynamicParamType.Elevator) as EntityParamElevator).floors.get_Item(targetFloor).position;
		CfgPhysicalEntity cfgPhysicalEntity = TableCenter.physicalEntity.Get(elevator.entityConfig.entityCid);
		int frameDuration = (int)((vector3Logic2 - elevator.position).magnitude / (float)cfgPhysicalEntity.DefaultSpeed * 30f);
		_runningElevators.Add(new LevelElevatorMoveData(player, elevator, targetFloor, status, level.levelFrame, frameDuration, elevator.position, vector3Logic2, isRideMode ? entity : null));
		if (isRideMode)
		{
			bool forbiddenMove = vector3Logic2.x != elevator.position.x || vector3Logic2.z != elevator.position.z;
			player.entity.navigator.SwitchPhysicNavMode(elevator);
			UpdateHeroCarrier(player, elevator, forbiddenMove, isRemoved: false);
		}
		NotifyActivateElevator(player, elevator, targetFloor, isRideMode, isMoveState: true);
	}

	public int StopElevator(LevelEntity elevator, int targetFloor, EntityOccupationStatus occupationStatus)
	{
		(elevator.GetDynamicProperty(EntityDynamicPropertyType.Elevator) as EntityPropElevator).curFloor = targetFloor;
		bool flag = occupationStatus == EntityOccupationStatus.UseElevator;
		LevelPlayer levelPlayer = null;
		if (elevator.GetInteractingEntity(occupationStatus) is LevelHeroEntity levelHeroEntity)
		{
			levelPlayer = levelHeroEntity.player;
			elevator.EndOccupationAction(levelPlayer, occupationStatus);
			if (flag)
			{
				levelPlayer.entity.navigator.SwitchPhysicNavMode(null);
				Vector3Logic position = levelPlayer.entity.position;
				position.y = elevator.position.y;
				if (terrain.FindNearestPoint(position, out var realEndPos))
				{
					levelPlayer.entity.UpdateMove(realEndPos, EntityMoveDirType.KeepRotation);
				}
				else
				{
					LogicLog.LogFatal($"电梯停止时，找不到离玩家最近的合法网格位置。关卡：{level?.cfgLevel?.Id}，地区：{CfgRegionInstance?.Id}，电梯：{elevator.entityConfig.id}，当前位置：{levelPlayer.entity.position}");
				}
				levelHeroEntity.EndOccupationAction(levelPlayer, EntityOccupationStatus.UseElevator);
				UpdateHeroCarrier(levelPlayer, elevator, forbiddenMove: false, isRemoved: true);
			}
		}
		NotifyActivateElevator(levelPlayer, elevator, targetFloor, flag, isMoveState: false);
		elevator.RecoverInteractType(syncToClientIfChanged: false);
		elevator.TryTriggerService(levelPlayer, ServiceTriggerType.ElevatorArrive, null, new TrigValueTypeParam
		{
			param1 = targetFloor
		});
		return 0;
	}

	public bool IsRunningElevator(int entityId)
	{
		foreach (LevelElevatorMoveData runningElevator in _runningElevators)
		{
			if (runningElevator.elevator.id == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public void ChangeSceneEffect(int effectCid, bool isAdd)
	{
		if (effectCid > 0)
		{
			if (isAdd)
			{
				effectIds = effectIds ?? new List<int>();
				effectIds.Add(effectCid);
			}
			else if (effectIds != null)
			{
				effectIds.Remove(effectCid);
			}
		}
	}

	public void SetWeather(int id, int type)
	{
		if (!gameplayConfig.weatherTypes.ContainsKey(id))
		{
			LogicLog.LogError($"设置天气失败，不支持的id：{id}");
		}
		else if (GetWeather(id) != type)
		{
			customWeathers = customWeathers ?? new Dictionary<int, int>();
			customWeathers.set_Item(id, type);
			NotifyChangeWeather(id, type);
		}
	}

	public int GetWeather(int id)
	{
		if (customWeathers != null && customWeathers.TryGetValue(id, out var value))
		{
			return value;
		}
		if (gameplayConfig.weatherTypes.TryGetValue(id, out value))
		{
			return value;
		}
		return 0;
	}

	public bool CanSave(bool logFailure = true)
	{
		if (isRestrictedSaveMode)
		{
			if (logFailure)
			{
				LogicLog.LogImportantWarning("无法存档，当前处于限制存档模式。");
			}
			return false;
		}
		if (_execNavEntityMap.Count > 0)
		{
			if (logFailure)
			{
				LogicLog.LogImportantWarning("无法存档，当前关卡有npc正在寻路。");
			}
			return false;
		}
		if (_runningElevators.Count > 0)
		{
			if (logFailure)
			{
				LogicLog.LogImportantWarning("无法存档，当前关卡有电梯正在运行。");
			}
			return false;
		}
		for (int i = 0; i < players.Count; i++)
		{
			if (players.get_Item(i).entity.isOccupied)
			{
				if (logFailure)
				{
					LogicLog.LogImportantWarning("无法存档，有玩家处于占用状态。");
				}
				return false;
			}
		}
		return true;
	}

	public void RestrictSave()
	{
		level?.CheckSaveInstantly();
		isRestrictedSaveMode = true;
	}

	public void UnrestrictSave()
	{
		isRestrictedSaveMode = false;
	}

	public void RecordNavEntity(LevelEntity entity)
	{
		_execNavEntityMap.Add(entity.id, value: true);
	}

	public void RemoveNavEntityRecord(LevelEntity entity)
	{
		_execNavEntityMap.Remove(entity.id);
	}

	public void SwitchEntityBehaviour(bool isPause)
	{
		foreach (LevelEntity entity in entities)
		{
			entity.SwitchEntityBehaviour(isPause);
		}
	}

	public bool ConfirmItemSubmit(LevelPlayer player, List<long> submittedItemList, out bool isPass)
	{
		LevelEntity levelEntity = (LevelEntity)player.entity.GetInteractingEntity(EntityOccupationStatus.ItemSubmit);
		if (levelEntity == null)
		{
			LogicLog.LogError("未找到被道具提交功能占用的实体。");
			isPass = false;
			return false;
		}
		int num = submittedItemList?.Count ?? 0;
		isPass = false;
		if (num == 0)
		{
			ReleaseItemSubmitOccupation(player, levelEntity);
			return true;
		}
		if (!player.entity.TryGetOccupation(EntityOccupationStatus.ItemSubmit, out int value))
		{
			LogicLog.LogError("玩家实体不处于道具提交状态");
			return false;
		}
		CfgLevelItemSubmit cfgLevelItemSubmit = TableCenter.levelItemSubmit.Get(value);
		if (cfgLevelItemSubmit.JudgeID.Count == 0)
		{
			LogicLog.LogError($"道具提交失败，submit cid: {value}没有配置judge。");
			return false;
		}
		int count = TableCenter.levelItemJudge.Get(cfgLevelItemSubmit.JudgeID.get_Item(0)).ItemJudge.Count;
		if (count != num)
		{
			LogicLog.LogError($"道具提交失败，submit cid: {value}，judge数量和提交的数量不匹配，judge数量: {count}, 提交的数量: {num}");
			return false;
		}
		CfgLevelItemJudge cfgLevelItemJudge = null;
		foreach (int item in cfgLevelItemSubmit.JudgeID)
		{
			CfgLevelItemJudge cfgLevelItemJudge2 = TableCenter.levelItemJudge.Get(item);
			HashSet<int> hashSet = HashSetPool<int>.Get();
			bool flag = true;
			for (int i = 0; i < cfgLevelItemJudge2.ItemJudge.Count; i++)
			{
				int num2 = cfgLevelItemJudge2.ItemJudge.get_Item(i);
				if (num2 <= 0)
				{
					LogicLog.LogError($"道具提交失败。submit cid: {value}, ItemJudge不能为0。");
					flag = false;
					break;
				}
				if (!hashSet.Add(num2))
				{
					LogicLog.LogError($"道具提交失败。submit cid: {value}, ItemJudge内的道具id不能重复。");
					flag = false;
					break;
				}
				if (!cfgLevelItemSubmit.AllowItem.TryGetValue(num2, out var value2) || value2 <= 0)
				{
					LogicLog.LogError($"道具提交失败，judge配置的cid在Allow里找不到或需求数量为0。submit cid: {value}, error item cid: {num2}");
					flag = false;
					break;
				}
			}
			HashSetPool<int>.Put(hashSet);
			if (!flag)
			{
				return false;
			}
			bool flag2 = true;
			if (cfgLevelItemSubmit.Type == ItemSubmitType.Ordered)
			{
				for (int j = 0; j < cfgLevelItemJudge2.ItemJudge.Count; j++)
				{
					int num3 = cfgLevelItemJudge2.ItemJudge.get_Item(j);
					long num4 = submittedItemList.get_Item(j);
					int itemCount = LogicItemModule.Instance.GetItemCount(player.logicPlayer, num4, includeExpired: false, out var itemCid);
					if (itemCid == 0)
					{
						LogicLog.LogError($"道具提交错误，找不到道具id：{num4}");
						return false;
					}
					if (num3 != itemCid)
					{
						flag2 = false;
						break;
					}
					cfgLevelItemSubmit.AllowItem.TryGetValue(num3, out var value3);
					if (itemCount < value3)
					{
						LogicLog.LogError($"道具提交失败，submit cid: {value}, 道具 {num4} 数量不够，客户端未拦截。");
						return false;
					}
				}
			}
			else
			{
				HashSet<long> hashSet2 = HashSetPool<long>.Get();
				try
				{
					foreach (long submittedItem in submittedItemList)
					{
						if (!hashSet2.Add(submittedItem))
						{
							LogicLog.LogError("道具提交失败（无序模式），提交列表存在重复道具：[" + string.Join(',', submittedItemList) + "]。");
							return false;
						}
					}
				}
				finally
				{
					HashSetPool<long>.Put(hashSet2);
				}
				HashSet<int> hashSet3 = HashSetPool<int>.Get();
				hashSet3.AddRange(cfgLevelItemJudge2.ItemJudge);
				if (hashSet3.Count != cfgLevelItemJudge2.ItemJudge.Count)
				{
					LogicLog.LogError($"道具提交失败（无序模式），配置里存在重复道具：ItemJudge.Id = {cfgLevelItemJudge2.Id}。");
					return false;
				}
				foreach (long submittedItem2 in submittedItemList)
				{
					int itemCount2 = LogicItemModule.Instance.GetItemCount(player.logicPlayer, submittedItem2, includeExpired: false, out var itemCid2);
					if (itemCid2 == 0)
					{
						LogicLog.LogError($"道具提交错误，找不到道具id：{submittedItem2}");
						return false;
					}
					if (!hashSet3.Contains(itemCid2))
					{
						flag2 = false;
						break;
					}
					cfgLevelItemSubmit.AllowItem.TryGetValue(itemCid2, out var value4);
					if (itemCount2 < value4)
					{
						LogicLog.LogError($"道具提交失败，submit cid: {value}, 道具 {submittedItem2} 数量不够，客户端未拦截。");
						return false;
					}
				}
				HashSetPool<int>.Put(hashSet3);
			}
			if (flag2)
			{
				cfgLevelItemJudge = cfgLevelItemJudge2;
				break;
			}
		}
		if (cfgLevelItemJudge == null && !cfgLevelItemSubmit.IsFailCostItem)
		{
			ReleaseItemSubmitOccupation(player, levelEntity);
			LevelServiceModule.TriggerSystemServices(this, player, levelEntity, cfgLevelItemSubmit.FailServices);
			return true;
		}
		List<int> list = ListPool<int>.Get();
		foreach (long submittedItem3 in submittedItemList)
		{
			int num5 = 0;
			LogicItemData value5;
			if (submittedItem3 <= int.MaxValue)
			{
				num5 = (int)submittedItem3;
			}
			else if (player.logicPlayer.items.TryGetValue(submittedItem3, out value5))
			{
				num5 = value5.cid;
			}
			if (cfgLevelItemSubmit.AllowItem.TryGetValue(num5, out var value6))
			{
				list.Add(num5);
				list.Add(value6);
			}
			else
			{
				LogicLog.LogError($"提交道具错误：提交的道具id在配置的AllowItem不存在。上报的itemId：{submittedItem3}，计算后的itemCid：{num5}。");
			}
		}
		if (cfgLevelItemJudge == null)
		{
			ReleaseItemSubmitOccupation(player, levelEntity);
			if (cfgLevelItemSubmit.IsFailCostItem)
			{
				LogicItemModule.Instance.CostItem(player.logicPlayer, list, 10006);
			}
			LevelServiceModule.TriggerSystemServices(this, player, levelEntity, cfgLevelItemSubmit.FailServices);
			ListPool<int>.Put(list);
			return true;
		}
		ReleaseItemSubmitOccupation(player, levelEntity);
		if (cfgLevelItemSubmit.IsSuccessCostItem)
		{
			LogicItemModule.Instance.CostItem(player.logicPlayer, list, 10005);
		}
		LevelServiceModule.TriggerSystemServices(this, player, levelEntity, cfgLevelItemJudge.SuccessServices);
		ListPool<int>.Put(list);
		isPass = true;
		return true;
	}

	private void ReleaseItemSubmitOccupation(LevelPlayer player, LevelEntity triggerEntity)
	{
		player.entity.ReleaseOccupation(EntityOccupationStatus.ItemSubmit);
		triggerEntity.ReleaseOccupation(EntityOccupationStatus.ItemSubmit);
	}

	public override IPOD GeneratePOD()
	{
		return new LevelRegionPOD
		{
			cid = CfgRegionInstance.Id,
			unsafe_effectCids = effectIds?.Clone(),
			customBgmCid = customBgmCid,
			unsafe_customWeathers = customWeathers?.Clone(),
			customSceneId = customSceneId
		};
	}

	public List<LevelEntityPOD> CreateToSaveEntityPODs()
	{
		List<LevelEntityPOD> list = new List<LevelEntityPOD>();
		for (int i = 0; i < entities.Count; i++)
		{
			LevelEntity levelEntity = entities.get_Item(i);
			if (!levelEntity.isNonpersistent)
			{
				list.Add(levelEntity.GeneratePOD() as LevelEntityPOD);
			}
		}
		return list;
	}

	public int ChangeManualTrackingEntity(LevelPlayer player, int entityId)
	{
		LevelEntity value = null;
		if (entityId != 0 && !entityMap.TryGetValue(entityId, out value))
		{
			return 5;
		}
		player.manualTrackingEntity = value;
		RefreshPlayerAOIEntities(player, refreshAreaEntity: false);
		return 0;
	}

	public bool EndPushEntity(LevelPlayer player, int entityId, int x, int y, int z)
	{
		if (entityId == 0)
		{
			LogicLog.LogError("entityId == 0。");
			return false;
		}
		LevelEntity value = null;
		if (entityId != 0 && !entityMap.TryGetValue(entityId, out value))
		{
			LogicLog.LogError($"实体 [{entityId}] 不存在。");
			return false;
		}
		if (!value.IsInOccupation(EntityOccupationStatus.BeingPush))
		{
			LogicLog.LogError($"实体 [{entityId}] 不处于被推动的状态。");
			return false;
		}
		if ((int)value.position.x == x && (int)value.position.z == z)
		{
			value.EndOccupationAction(player, EntityOccupationStatus.BeingPush);
			return true;
		}
		if (value.position.y - (float)y > 100f)
		{
			LogicLog.LogError($"实体 [{entityId}] 到目标点 [{x}, {y}, {z}] 的 高度和起始点比差异过大。");
			return false;
		}
		if (!value.MoveInNavMeshAndSync(new Vector3Logic(x, y, z), null, 1f, EntityMoveDirType.KeepRotation))
		{
			LogicLog.LogError($"实体 [{entityId}] 无法到达位置 [{x}, {y}, {z}]。");
			return false;
		}
		value.EndOccupationAction(player, EntityOccupationStatus.BeingPush);
		return true;
	}

	public bool SwitchPhasing(LevelPlayer player, GameScenePhasing phasing, Vector3Logic mainPhasingPos, float rotationY)
	{
		if (phasing == player.gameScenePhasing)
		{
			LogicLog.LogError($"目标位面和当前位面一致，当前位面：{player.gameScenePhasing}");
			return false;
		}
		GameScenePhasing gameScenePhasing = player.gameScenePhasing;
		player.gameScenePhasing = phasing;
		if (phasing == GameScenePhasing.Main && mainPhasingPos != Vector3Logic.zero)
		{
			if (!InnerTeleport(player, mainPhasingPos, default, isNotify: true, LevelMoveReason.TeleportNoEffect))
			{
				player.gameScenePhasing = gameScenePhasing;
				LogicLog.LogError("切换位面后位移失败。");
				return false;
			}
			if (rotationY != 0f)
			{
				player.entity.dirUnnormalized = Vector3Logic.EulerXyToDirection(new Vector3Logic(0f, rotationY, 0f));
			}
		}
		switch (phasing)
		{
		case GameScenePhasing.Main:
			RefreshPlayerAOIEntities(player, !IsPhasingAreaRelated(gameScenePhasing));
			break;
		case GameScenePhasing.NoEntity:
		case GameScenePhasing.OnlyAreaEntity:
			ClearAllAOIEntitiesAndNotify(player, !IsPhasingAreaRelated(phasing));
			break;
		default:
			LogicLog.LogFatal("暂不支持位面类型：" + phasing);
			return false;
		}
		return true;
	}

	private bool IsPhasingAreaRelated(GameScenePhasing phasing)
	{
		return phasing == GameScenePhasing.OnlyAreaEntity;
	}

	public void OnQuestChange(LevelPlayer player)
	{
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		List<LevelEntity> list2 = ListPool<LevelEntity>.Get();
		foreach (LevelEntity entity in entities)
		{
			if (!entity.entityConfig.paramMap.TryGetValue(EntityDynamicParamType.ShowCondition, out var _))
			{
				continue;
			}
			bool isAvailable = entity.isAvailable;
			entity.meetShowCondition = LgLevelEntityUtil.CheckEntityShow(player, entity);
			if (entity.isAvailable != isAvailable)
			{
				entity.RefreshDisplayActive();
				if (entity.isAvailable)
				{
					list.Add(entity);
				}
				else
				{
					list2.Add(entity);
				}
			}
		}
		if (list.Count > 0)
		{
			UpdateEntities(player, list, LevelEntityShowHideAction.None, stopMoveAndSyncPos: false);
		}
		if (list2.Count > 0)
		{
			UpdateRemoveEntities(player, list2, LevelEntityShowHideAction.None);
		}
		ListPool<LevelEntity>.Put(list);
		ListPool<LevelEntity>.Put(list2);
	}

	public void BroadcastCustomTrigger(LevelPlayer player, int key)
	{
		LogicLog.Log($"触发自定义触发，Key：{key}");
		TrigValueTypeParam valueTypeParam = new TrigValueTypeParam
		{
			param1 = key
		};
		foreach (LevelEntity entity in entities)
		{
			entity.TryTriggerService(player, ServiceTriggerType.Custom, null, valueTypeParam);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		isActive = false;
		_aoiUpdateFrame = 0;
		foreach (LevelEntity entity in entities)
		{
			ClassPool.Put(entity);
		}
		entities.Clear();
		entities = null;
		entityMap.Clear();
		entityMap = null;
		players.Clear();
		players = null;
		terrain.Dispose();
		terrain = null;
		_execNavEntityMap.Clear();
		customWeathers?.Clear();
		customWeathers = null;
		_areaEntities.Clear();
		_runningElevators.Clear();
		gameplayConfig = null;
		CfgRegionInstance = null;
		level = null;
		_checkPoints.Clear();
		_bornPointEntity = null;
		_elevatorUpdateFrame = 0;
		effectIds = null;
		uniqueEntityMcidMap = null;
		customBgmCid = 0;
		customSceneId = 0;
		_enterTriggered.Clear();
		_entitiesInBattle.Clear();
		isRestrictedSaveMode = false;
		_execBattleCustomMonsterTGCid.Clear();
	}

	public void RefreshPlayerAOIEntities(LevelPlayer player, bool refreshAreaEntity)
	{
		CalcAOIEntities(player, refreshAreaEntity, out var modifiedList, out var removedList);
		if (modifiedList != null || removedList != null)
		{
			Inner_SC_UpdateEntities(player, modifiedList, removedList, LevelEntityShowHideAction.None);
		}
	}

	public void CalcAOIEntities(LevelPlayer player, bool refreshAreaEntity, out List<LevelEntityPOD> modifiedList, out List<int> removedList)
	{
		if (!player.isInMainPhasing)
		{
			modifiedList = null;
			removedList = null;
			return;
		}
		LevelHeroEntity entity = player.entity;
		Vector3Logic position = entity.position;
		foreach (LevelEntity inAoiRangeEntity in entity.inAoiRangeEntities)
		{
			if ((entity.position - inAoiRangeEntity.position).sqrMagnitude >= 12960000f && !player.isTrackingEntity(inAoiRangeEntity))
			{
				_tempQueryEntities.Add(inAoiRangeEntity);
			}
		}
		for (int i = 0; i < _tempQueryEntities.Count; i++)
		{
			LevelEntity levelEntity = _tempQueryEntities.get_Item(i);
			if (entity.aoiEntities.Contains(levelEntity))
			{
				_tempAOIMoveRemoveEntities.Add(levelEntity);
			}
			entity.RemoveFromAOIRange(levelEntity);
		}
		_tempQueryEntities.Clear();
		float num = 3000f;
		float num2 = num * 2f;
		RectLogic searchArea = new RectLogic(position.x - num, position.z - num, num2, num2);
		terrain.QuadSearchEntity(_tempQueryEntities, searchArea);
		foreach (LevelEntity tempQueryEntity in _tempQueryEntities)
		{
			if (!tempQueryEntity.HasDynamicParam(EntityDynamicParamType.Area) && (entity.position - tempQueryEntity.position).sqrMagnitude < 9000000f)
			{
				entity.AddToAOIRange(tempQueryEntity);
			}
		}
		foreach (LevelEntity item in player.trackQuestTargetsExceptArea)
		{
			entity.AddToAOIRange(item);
		}
		entity.AddToAOIRange(player.manualTrackingEntity);
		foreach (LevelEntity inAoiRangeEntity2 in entity.inAoiRangeEntities)
		{
			if (entity.RefreshAOIEntity(inAoiRangeEntity2, out var isInAOI))
			{
				(isInAOI ? _tempAOIMoveNewEntities : _tempAOIMoveRemoveEntities).Add(inAoiRangeEntity2);
			}
		}
		if (refreshAreaEntity)
		{
			foreach (LevelEntity areaEntity in _areaEntities)
			{
				if (!areaEntity.isTemporarilyHidden)
				{
					_tempAOIMoveNewEntities.Add(areaEntity);
				}
			}
		}
		modifiedList = null;
		removedList = null;
		if (_tempAOIMoveNewEntities.Count > 0 || _tempAOIMoveRemoveEntities.Count > 0)
		{
			modifiedList = EntitiesToPODs(_tempAOIMoveNewEntities);
			removedList = EntitiesToIds(_tempAOIMoveRemoveEntities);
		}
		_tempQueryEntities.Clear();
		_tempAOIMoveNewEntities.Clear();
		_tempAOIMoveRemoveEntities.Clear();
	}

	public List<int> ClearAllAOIEntities(LevelPlayer player, bool removeArea)
	{
		LevelHeroEntity entity = player.entity;
		List<int> list = null;
		foreach (LevelEntity aoiEntity in entity.aoiEntities)
		{
			if (list == null)
			{
				list = new List<int>();
			}
			list.Add(aoiEntity.id);
		}
		entity.ClearAOIEntities();
		if (removeArea)
		{
			foreach (LevelEntity areaEntity in _areaEntities)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(areaEntity.id);
			}
		}
		return list;
	}

	public void ClearAllAOIEntitiesAndNotify(LevelPlayer player, bool removeArea)
	{
		List<int> list = ClearAllAOIEntities(player, removeArea);
		if (list != null)
		{
			Inner_SC_UpdateEntities(player, null, list, LevelEntityShowHideAction.None, stopMoveAndSyncPos: false, isForce: true);
		}
	}

	public void RefreshEntityAOIState(LevelEntity entity, bool isFunctionActived)
	{
		if (entity.HasDynamicParam(EntityDynamicParamType.Area))
		{
			if (isFunctionActived)
			{
				_areaEntities.Add(entity);
			}
			else
			{
				_areaEntities.Remove(entity);
			}
			return;
		}
		foreach (LevelPlayer player in players)
		{
			LevelHeroEntity entity2 = player.entity;
			if (isFunctionActived)
			{
				if ((entity2.position - entity.position).sqrMagnitude < 9000000f || player.isTrackingEntity(entity))
				{
					entity2.AddToAOIRange(entity);
					entity2.RefreshAOIEntity(entity, out var _);
				}
			}
			else
			{
				entity2.RemoveFromAOIRange(entity);
			}
		}
	}

	private List<LevelEntityPOD> EntitiesToPODs(List<LevelEntity> entities)
	{
		if (entities == null || entities.Count == 0)
		{
			return null;
		}
		return entities.ConvertAll(_converterEntitiesToPODs);
	}

	private List<int> EntitiesToIds(List<LevelEntity> entities)
	{
		if (entities == null || entities.Count == 0)
		{
			return null;
		}
		return entities.ConvertAll(_converterEntitiesToIds);
	}

	public void NotifyEnterRegion(LevelPlayer movingPlayer, List<LevelEntityPOD> modifiedList)
	{
		LevelRegionPOD levelRegionPOD = GeneratePOD() as LevelRegionPOD;
		levelRegionPOD.unsafe_entities = modifiedList;
		SLevelLogicModule.NetCore.SC_NotifyEnterRegion(movingPlayer.session, levelRegionPOD);
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer != movingPlayer)
			{
				Inner_SC_UpdateEntities(levelPlayer, new List<LevelEntityPOD> { movingPlayer.GeneratePOD() as LevelEntityPOD }, null, LevelEntityShowHideAction.None);
			}
		}
	}

	public void NotifySyncMove(LevelPlayer player, LevelMoveReason reason, LevelEntityType entityType, BaseEntity entity, Vector3Logic position, Vector3Logic pathPoint1, Vector3Logic? pathPoint2, float speedRatio, EntityMoveDirType dirType)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			bool flag;
			switch (reason)
			{
			case LevelMoveReason.Move:
			case LevelMoveReason.TakeElevator:
				flag = levelPlayer != player;
				break;
			case LevelMoveReason.MoveFail:
				flag = levelPlayer == player;
				break;
			default:
				flag = true;
				break;
			}
			if (((entityType == LevelEntityType.Hero) & flag) || levelPlayer.IsInterested(entity as LevelEntity))
			{
				List<float> list = new List<float> { pathPoint1.x, pathPoint1.y, pathPoint1.z };
				if (pathPoint2.HasValue)
				{
					list.Add(pathPoint2.Value.x);
					list.Add(pathPoint2.Value.y);
					list.Add(pathPoint2.Value.z);
				}
				SLevelLogicModule.NetCore.SC_NotifySyncMove(levelPlayer.session, reason, entity.id, entityType, position.x, position.y, position.z, list, speedRatio, (byte)dirType);
			}
		}
	}

	public void UpdateHeroCarrier(LevelPlayer player, LevelEntity entity, bool forbiddenMove, bool isRemoved)
	{
		List<ISession> list = ListPool<ISession>.Get();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_UpdateHeroCarrier_Broadcast(list, player.entity.id, entity.id, forbiddenMove, isRemoved);
		ListPool<ISession>.Put(list);
	}

	public void UpdateEntity(LevelPlayer player, LevelEntity entity, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
	{
		List<ISession> list = ListPool<ISession>.Get();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.isInMainPhasing && levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		if (list.Count > 0)
		{
			SLevelLogicModule.NetCore.SC_UpdateEntities_Broadcast(list, new List<LevelEntityPOD> { entity.GeneratePOD() as LevelEntityPOD }, null, showHideAction, stopMoveAndSyncPos);
		}
		ListPool<ISession>.Put(list);
	}

	public void UpdateEntities(LevelPlayer player, IReadOnlyList<LevelEntity> entities, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.GetInterestedFromList(entities, _tempSendEntities))
			{
				Inner_SC_UpdateEntities(levelPlayer, _tempSendEntities.ConvertAll(_converterEntitiesToPODs), null, showHideAction, stopMoveAndSyncPos);
				_tempSendEntities.Clear();
			}
		}
	}

	public void UpdateRemoveEntities(LevelPlayer player, IReadOnlyList<LevelEntity> entities, LevelEntityShowHideAction showHideAction = LevelEntityShowHideAction.PlayDieOnRemove)
	{
		List<ISession> list = ListPool<ISession>.Get();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		if (list.Count > 0)
		{
			_tempSendEntities.AddRange(entities);
			SLevelLogicModule.NetCore.SC_UpdateEntities_Broadcast(list, null, _tempSendEntities.ConvertAll(_converterEntitiesToIds), showHideAction, stopMoveAndSyncPos: true);
			_tempSendEntities.Clear();
		}
		ListPool<ISession>.Put(list);
	}

	private void Inner_SC_UpdateEntities(LevelPlayer player, List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos = true, bool isForce = false)
	{
		if (isForce || player.isInMainPhasing)
		{
			SLevelLogicModule.NetCore.SC_UpdateEntities(player.session, modifiedList, removedList, showHideAction, stopMoveAndSyncPos);
		}
	}

	public void NotifyShowSpeechBubble(LevelPlayer player, List<LevelEntity> entities, int bubbleGroupId, List<int> validBubbleIds)
	{
		List<ISession> list = ListPool<ISession>.Get();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (entities == null || entities.Count == 0 || levelPlayer.InterestedEntityIn(entities))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyShowSpeechBubble_Broadcast(list, EntitiesToIds(entities), bubbleGroupId, validBubbleIds);
		ListPool<ISession>.Put(list);
	}

	[Obsolete]
	public void UpdateEntityActivation(LevelPlayer player, IReadOnlyList<LevelEntity> entities, bool isActive, int animActionId, bool isSetRotation, int rotationY)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.GetInterestedFromList(entities, _tempSendEntities, includeInactive: true))
			{
				SLevelLogicModule.NetCore.SC_UpdateEntityActivation(levelPlayer.session, _tempSendEntities.ConvertAll(_converterEntitiesToIds), isActive, animActionId, isSetRotation, rotationY);
				_tempSendEntities.Clear();
			}
		}
	}

	public void NotifyActivateElevator(LevelPlayer player, LevelEntity elevator, int targetFloor, bool isRidingMode, bool isMoveState)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.IsInterested(elevator))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyActivateElevator_Broadcast(list, elevator.id, targetFloor, isRidingMode, isMoveState);
	}

	public void NotifyStartCameraMotion(LevelPlayer player, int levelScreenSwitchCid)
	{
		SLevelLogicModule.NetCore.SC_NotifyStartCameraMotion(player.session, levelScreenSwitchCid);
	}

	public void NotifyEntityObstacleChange(LevelPlayer player, IReadOnlyList<LevelEntity> entities, bool isObstacleActive)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.GetInterestedFromList(entities, _tempSendEntities))
			{
				SLevelLogicModule.NetCore.SC_NotifyEntityObstacleChange(levelPlayer.session, _tempSendEntities.ConvertAll(_converterEntitiesToIds), isObstacleActive);
				_tempSendEntities.Clear();
			}
		}
	}

	public void NotifyPlayEntityAnimAction(LevelPlayer player, List<LevelEntity> entityList, int actionId, bool isOneTime)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			foreach (LevelEntity entity in entityList)
			{
				if (levelPlayer.IsInterested(entity))
				{
					list.Add(entity.id);
				}
			}
			if (list.Count > 0)
			{
				SLevelLogicModule.NetCore.SC_NotifyPlayEntityAnimAction(levelPlayer.session, list, actionId, isOneTime);
				list.Clear();
			}
		}
	}

	public void NotifyPlayEntityAnimAction(LevelPlayer player, LevelEntity entity, int actionId, bool isOneTime)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.IsInterested(entity))
			{
				list.Add(entity.id);
			}
			if (list.Count > 0)
			{
				SLevelLogicModule.NetCore.SC_NotifyPlayEntityAnimAction(levelPlayer.session, list, actionId, isOneTime);
				list.Clear();
			}
		}
	}

	public void NotifyLevelTimeShowChange(LevelPlayer player, int timeHour)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		SLevelLogicModule.NetCore.SC_NotifyLevelTimeShowChange_Broadcast(list, timeHour);
	}

	public void NotifyChangeSceneEffect(LevelPlayer player, LevelEntity entity, int sceneEffectId, bool isAdd)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (entity == null || levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyChangeSceneEffect_Broadcast(list, entity?.id ?? 0, sceneEffectId, isAdd);
	}

	public void UpdateEntityRotationY(LevelPlayer player, BaseEntity entity, LevelEntityType entityType, int rotationY, bool isInstantly)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (entity is LevelHeroEntity || levelPlayer.IsInterested(entity as LevelEntity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_UpdateEntityRotationY_Broadcast(list, entity.id, entityType, rotationY, isInstantly);
	}

	public void NotifyActiveCheckPoint(LevelPlayer player, LevelEntity entity, bool isActive)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyActiveCheckPoint_Broadcast(list, entity.id, isActive);
	}

	public void NotifyBuffChange(IReadOnlyList<LevelBuffChangeParam> changes)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			for (int j = 0; j < changes.Count; j++)
			{
				LevelBuffChangeParam item = changes.get_Item(j);
				switch (item.hostType)
				{
				case LevelBuffHostType.Player:
					_tempBuffChanges.Add(item);
					_tempBuffHostIds.Add((item.host as LevelPlayer).id);
					break;
				case LevelBuffHostType.AllHeroes:
				case LevelBuffHostType.SingleHero:
					if ((item.host as LevelHero).player == levelPlayer)
					{
						_tempBuffChanges.Add(item);
						_tempBuffHostIds.Add((item.host as LevelHero).id);
					}
					break;
				case LevelBuffHostType.Entity:
				{
					LevelEntity levelEntity = item.host as LevelEntity;
					if (levelPlayer.IsInterested(levelEntity))
					{
						_tempBuffChanges.Add(item);
						_tempBuffHostIds.Add(levelEntity.id);
					}
					break;
				}
				}
			}
			if (_tempBuffHostIds.Count > 0)
			{
				List<LevelBuffChangePOD> list = new List<LevelBuffChangePOD>();
				for (int k = 0; k < _tempBuffChanges.Count; k++)
				{
					LevelBuffChangePOD levelBuffChangePOD = _tempBuffChanges.get_Item(k).GeneratePODWithoutHostId();
					levelBuffChangePOD.hostId = _tempBuffHostIds.get_Item(k);
					list.Add(levelBuffChangePOD);
				}
				_tempBuffChanges.Clear();
				_tempBuffHostIds.Clear();
				SLevelLogicModule.NetCore.SC_NotifyBuffChange(levelPlayer.session, list);
			}
		}
	}

	public void NotifyCustomBgmChange(LevelRegion targetRegion, int bgmAudioCid)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.region == targetRegion)
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyCustomBgmChange_Broadcast(list, bgmAudioCid);
	}

	public void NotifyStartStoryDialog(LevelPlayer triggerServicePlayer, bool isGlobal, int dialogCid, int jumpCid, LevelEntity interactingEntity)
	{
		int entityId = interactingEntity?.id ?? 0;
		if (!isGlobal)
		{
			SLevelLogicModule.NetCore.SC_NotifyStartStoryDialog(triggerServicePlayer.session, dialogCid, jumpCid, entityId);
			return;
		}
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		SLevelLogicModule.NetCore.SC_NotifyStartStoryDialog_Broadcast(list, dialogCid, jumpCid, entityId);
	}

	public void NotifyChangeCamera(LevelPlayer player, int cameraCid)
	{
		SLevelLogicModule.NetCore.SC_NotifyChangePlayerCamera(player.session, cameraCid);
	}

	public void NotifyChangeWeather(int id, int type)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		SLevelLogicModule.NetCore.SC_NotifyChangeWeather_Broadcast(list, id, type);
	}

	public void UpdateEntityAlert(LevelEntity entity, BaseEntity target, int alertValue)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_UpdateEntityAlert_Broadcast(list, entity.id, target.id, alertValue);
	}

	public void NotifyLeaderHeroChanged(LevelPlayer player)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		int dirEuler = Vector3Int.ToIntEuler(Vector3Logic.DirectionToEulerXy(player.entity.dir));
		SLevelLogicModule.NetCore.SC_NotifyLeaderHeroChanged_Broadcast(list, player.entity.id, (LevelHeroPOD)player.leaderHero.GeneratePOD(), dirEuler);
	}

	public void NotifyStartItemSubmit(LevelPlayer player, int itemSubmitCid)
	{
		SLevelLogicModule.NetCore.SC_NotifyStartItemSubmit(player.session, itemSubmitCid);
	}

	public void NotifyDrop(LevelPlayer player, LevelEntity entity, List<RawItemData> droppedItems)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (entity == null || levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		List<ItemShowPOD> list2 = new List<ItemShowPOD>();
		foreach (RawItemData droppedItem in droppedItems)
		{
			list2.Add(new ItemShowPOD
			{
				cid = droppedItem.cid,
				num = droppedItem.num,
				tag = ItemTag.NEW
			});
		}
		SLevelLogicModule.NetCore.SC_NotifyDrop_Broadcast(list, entity?.id ?? 0, list2);
	}

	public void NotifyClearHeroBuff(LevelPlayer player, long heroId, bool isForceClearAll)
	{
		List<ISession> list = new List<ISession>();
		foreach (LevelPlayer player2 in players)
		{
			list.Add(player2.session);
		}
		SLevelLogicModule.NetCore.SC_NotifyClearHeroBuff_Broadcast(list, player.id, heroId, isForceClearAll);
	}

	public void NotifyTeamWipe(LevelPlayer player)
	{
		List<ISession> list = new List<ISession>();
		foreach (LevelPlayer player2 in players)
		{
			list.Add(player2.session);
		}
		SLevelLogicModule.NetCore.SC_NotifyTeamWipe_Broadcast(list, player.id, player.leaderHero.id);
	}

	public void NotifyPlayOrStopEntityEffect(LevelPlayer player, List<LevelEntity> entities, int resId, int bindPoint, bool isAdd)
	{
		if (entities.Count == 0)
		{
			return;
		}
		if (entities.Count == 1)
		{
			LevelEntity levelEntity = entities.get_Item(0);
			List<ISession> list = new List<ISession>();
			for (int i = 0; i < players.Count; i++)
			{
				LevelPlayer levelPlayer = players.get_Item(i);
				if (levelPlayer.IsInterested(levelEntity))
				{
					list.Add(levelPlayer.session);
				}
			}
			SLevelLogicModule.NetCore.SC_NotifyPlayOrStopEntityEffect_Broadcast(list, levelEntity.id, null, resId, bindPoint, isAdd);
			return;
		}
		foreach (LevelPlayer player2 in players)
		{
			if (player2.GetInterestedFromList(entities, _tempSendEntities))
			{
				SLevelLogicModule.NetCore.SC_NotifyPlayOrStopEntityEffect(player2.session, 0, _tempSendEntities.ConvertAll(_converterEntitiesToIds), resId, bindPoint, isAdd);
				_tempSendEntities.Clear();
			}
		}
	}

	public void NotifyHeroesAttr(LevelPlayer player, List<LevelHero> heroes, AttrChangeReason reason)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			list.Add(players.get_Item(i).session);
		}
		List<LevelHeroAttrSyncPOD> list2 = new List<LevelHeroAttrSyncPOD>();
		foreach (LevelHero hero in heroes)
		{
			list2.Add(new LevelHeroAttrSyncPOD
			{
				id = hero.id,
				hp = hero.hp,
				sp = hero.sp
			});
		}
		SLevelLogicModule.NetCore.SC_NotifyHeroesAttr_Broadcast(list, player.id, list2, reason);
	}

	public void NotifyRevive(LevelPlayer player)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			list.Add(players.get_Item(i).session);
		}
		SLevelLogicModule.NetCore.SC_NotifyRevive_Broadcast(list, player.id);
	}

	public void NotifyPushEntity(LevelPlayer player, LevelEntity entity, int maxDistance)
	{
		SLevelLogicModule.NetCore.SC_NotifyPushEntity(player.session, entity.id, maxDistance);
	}

	public void NotifyStartMiniGame(LevelPlayer player, MiniGameType type, int cid)
	{
		SLevelLogicModule.NetCore.SC_NotifyStartMiniGame(player.session, type, cid);
	}

	public void NotifyChangeEntityAudio(LevelPlayer player, List<LevelEntity> entities, int loopAudioCid, int shortLivedAudioCid)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.InterestedEntityIn(entities))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyChangeEntityAudio_Broadcast(list, EntitiesToIds(entities), loopAudioCid, shortLivedAudioCid);
	}

	public void UpdateFormationHeroes(LevelPlayer player, List<LevelHero> formationHeros, bool isFormationChange)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			list.Add(players.get_Item(i).session);
		}
		List<LevelHeroPOD> list2 = new List<LevelHeroPOD>();
		foreach (LevelHero formationHero in formationHeros)
		{
			list2.Add((LevelHeroPOD)formationHero.GeneratePOD());
		}
		SLevelLogicModule.NetCore.SC_NotifyFormationChange_Broadcast(list, player.id, list2, player.leaderHero.id, isFormationChange);
	}

	public void UpdateCustomEntityCid(LevelPlayer player, List<LevelEntity> entities, int entityCid)
	{
		if (entities.Count == 0)
		{
			return;
		}
		if (entities.Count == 1)
		{
			LevelEntity levelEntity = entities.get_Item(0);
			List<ISession> list = new List<ISession>();
			for (int i = 0; i < players.Count; i++)
			{
				LevelPlayer levelPlayer = players.get_Item(i);
				if (levelPlayer.IsInterested(levelEntity))
				{
					list.Add(levelPlayer.session);
				}
			}
			SLevelLogicModule.NetCore.SC_NotifyChangeCustomEntityCid_Broadcast(list, new List<int> { levelEntity.id }, entityCid);
			return;
		}
		_tempSendEntities.Clear();
		foreach (LevelPlayer player2 in players)
		{
			if (player2.GetInterestedFromList(entities, _tempSendEntities))
			{
				SLevelLogicModule.NetCore.SC_NotifyChangeCustomEntityCid(player2.session, _tempSendEntities.ConvertAll(_converterEntitiesToIds), entityCid);
				_tempSendEntities.Clear();
			}
		}
	}

	public void NotifyChangeSceneAsset(LevelPlayer player)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		SLevelLogicModule.NetCore.SC_NotifyChangeSceneAsset_Broadcast(list, CfgRegionInstance.Id, customSceneId);
	}

	public void NotifyMonsterAttack(LevelPlayer player, LevelEntity entity)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyMonsterAttack_Broadcast(list, player.id, entity.id);
	}

	public void NotifyRefreshPushEntityGrid(LevelPlayer player)
	{
		SLevelLogicModule.NetCore.SC_NotifyRefreshPushEntityGrid(player.session);
	}

	public void NotifyMonsterChasing(LevelEntity entity, LevelHeroEntity lockingEntity, bool isChasing)
	{
		long targetPid = 0L;
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			if (levelPlayer.entity == lockingEntity)
			{
				targetPid = levelPlayer.id;
			}
			if (levelPlayer.IsInterested(entity))
			{
				list.Add(levelPlayer.session);
			}
		}
		SLevelLogicModule.NetCore.SC_NotifyMonsterChasingState_Broadcast(list, entity.id, targetPid, isChasing);
	}

	public void NotifyPlaySmallTheatre(LevelPlayer player, int cid)
	{
		SLevelLogicModule.NetCore.SC_NotifyPlaySmallTheatre(player.session, cid);
	}

	public void NotifyCameraShake(LevelPlayer player, int index, int duration)
	{
		SLevelLogicModule.NetCore.SC_NotifyCameraShake(player.session, index, duration);
	}

	public void NotifyShowEntityDescriptionUI(LevelPlayer player, int cid)
	{
		SLevelLogicModule.NetCore.SC_NotifyShowEntityDescriptionUI(player.session, cid);
	}

	public void NotifyMapUIEntityIconChange(LevelPlayer player, List<LevelEntity> entities, int mapUIEntityCid)
	{
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			List<int> list = null;
			foreach (LevelEntity entity in entities)
			{
				if (levelPlayer.IsInterested(entity))
				{
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add(entity.id);
				}
			}
			if (list != null && list.Count > 0)
			{
				SLevelLogicModule.NetCore.SC_NotifyMapUIEntityIconChange(levelPlayer.session, list, mapUIEntityCid);
			}
		}
	}

	public void UpdatePlayerOccupation(LevelPlayer player, long status)
	{
		List<ISession> list = new List<ISession>();
		for (int i = 0; i < players.Count; i++)
		{
			LevelPlayer levelPlayer = players.get_Item(i);
			list.Add(levelPlayer.session);
		}
		SLevelLogicModule.NetCore.SC_UpdatePlayerOccupation_Broadcast(list, player.id, status);
	}

	public void NotifySystemMessage(LevelPlayer player, LogicSimulateSysMsgType type)
	{
		SLevelLogicModule.NetCore.SC_NotifySystemMessage(player.session, type, 0, 0);
	}

	public void NotifySystemMessage(LevelPlayer player, LogicSimulateSysMsgType type, int dynParam1)
	{
		SLevelLogicModule.NetCore.SC_NotifySystemMessage(player.session, type, 1, dynParam1);
	}

	public void RefreshEntityAOIVisibility(LevelEntity entity)
	{
		if (entity.HasDynamicParam(EntityDynamicParamType.Area))
		{
			if (entity.isTemporarilyHidden)
			{
				UpdateRemoveEntities(null, new List<LevelEntity> { entity }, LevelEntityShowHideAction.None);
			}
			else
			{
				UpdateEntity(null, entity, LevelEntityShowHideAction.None, stopMoveAndSyncPos: true);
			}
			return;
		}
		foreach (LevelPlayer player in players)
		{
			if (player.entity.RefreshAOIEntity(entity, out var isInAOI))
			{
				Inner_SC_UpdateEntities(player, isInAOI ? new List<LevelEntityPOD> { entity.GeneratePOD() as LevelEntityPOD } : null, isInAOI ? null : new List<int> { entity.id }, LevelEntityShowHideAction.None);
			}
		}
	}
}
