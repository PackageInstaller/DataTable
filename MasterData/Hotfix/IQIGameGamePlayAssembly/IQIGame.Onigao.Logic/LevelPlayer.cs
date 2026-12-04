using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelPlayer : BaseLevelFunctionHost, IConditionPlayerPropFetcher
{
	private LevelEntity _entityFollowingMe;

	public HashSet<LevelEntity> trackQuestTargetsExceptArea = new HashSet<LevelEntity>();

	private List<LevelBuffPOD> _waitForInitBuffs;

	private LevelRegion _region;

	private int _invincibleEndFrame;

	public ExecParamLeaveLevel leaveLevelFlag;

	public long id { get; private set; }

	public ISession session { get; set; }

	public Level level { get; set; }

	public override LevelRegion region => _region;

	public LogicPlayer logicPlayer { get; set; }

	public List<LevelHero> formationHeroes { get; private set; }

	public LevelHero leaderHero { get; private set; }

	public LevelHeroEntity entity { get; private set; }

	public Dictionary<int, int> checkPointIds { get; private set; }

	public int storyDialogCid { get; set; }

	public bool isReadyToStart { get; set; }

	public LevelEntity entityFollowingMe
	{
		get
		{
			return _entityFollowingMe;
		}
		set
		{
			if (_entityFollowingMe != value)
			{
				_entityFollowingMe = value;
				if (isReadyToStart && session != null)
				{
					SLevelLogicModule.NetCore.SC_NotifyHeroFollowerChange(session, value?.id ?? 0);
				}
			}
		}
	}

	public long battleId { get; set; }

	public bool isTeamWipe { get; private set; }

	public bool isTakenOverBySystem => entity.IsInOccupation(EntityOccupationStatus.CameraMotion);

	public bool isQuickBarDisabled { get; internal set; }

	public bool isUndetectable
	{
		get
		{
			if (!isTeamWipe && !isTakenOverBySystem && isInMainPhasing)
			{
				return storyDialogCid != 0;
			}
			return true;
		}
	}

	public bool isInvincible
	{
		get
		{
			if (_invincibleEndFrame < level.levelFrame)
			{
				return !isInMainPhasing;
			}
			return true;
		}
	}

	public LevelEntity manualTrackingEntity { get; set; }

	public GameScenePhasing gameScenePhasing { get; set; }

	public bool isInMainPhasing => gameScenePhasing == GameScenePhasing.Main;

	public Dictionary<long, int> heroHpMap { get; private set; } = new Dictionary<long, int>();

	public Dictionary<long, int> heroSpMap { get; private set; } = new Dictionary<long, int>();

	public Dictionary<int, LevelEntity> latestCheckPoints { get; internal set; } = new Dictionary<int, LevelEntity>();

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionCurPlayerPropType type, IReadOnlyList<int> curValueParams)
	{
		switch (type)
		{
		case ConditionCurPlayerPropType.IsEntityFollowHero:
		{
			int num2 = curValueParams.get_Item(0);
			if (num2 <= 0)
			{
				if (entityFollowingMe == null)
				{
					return 0;
				}
				return 1;
			}
			if (entityFollowingMe == null || entityFollowingMe.entityConfig.id != num2)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.IsPosBeforePlayerExistMeshAndNoEntity:
		{
			int num12 = curValueParams.get_Item(0);
			int num13 = curValueParams.get_Item(1);
			Vector3Logic startPos = entity.position + entity.dir * num12;
			if (!region.terrain.FindNearestPoint(startPos, out var realEndPos, 50))
			{
				return 0;
			}
			bool flag = false;
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			float num14 = 100f;
			float x = realEndPos.x - num14;
			float y = realEndPos.z - num14;
			float num15 = num14 * 2f;
			RectLogic searchArea = new RectLogic(x, y, num15, num15);
			region.terrain.QuadSearchEntity(list, searchArea);
			foreach (LevelEntity item in list)
			{
				if ((item.position - realEndPos).sqrMagnitude <= (float)(num13 * num13))
				{
					flag = true;
					break;
				}
			}
			ListPool<LevelEntity>.Put(list);
			if (!flag)
			{
				return 1;
			}
			return 0;
		}
		case ConditionCurPlayerPropType.HaveBuff:
		{
			int buffCid = curValueParams.get_Item(0);
			LevelBuffManager levelBuffManager = buffManager;
			if (levelBuffManager == null || !levelBuffManager.ContainsBuff(buffCid))
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.Level:
			return logicPlayer.level;
		case ConditionCurPlayerPropType.Energy:
			return LogicItemModule.Instance.GetItemCount(logicPlayer, 4);
		case ConditionCurPlayerPropType.RegistrationTime:
			return logicPlayer.registerTime;
		case ConditionCurPlayerPropType.FunctionOpen:
			if (!logicPlayer.functionTypeList.Contains(curValueParams.get_Item(0)))
			{
				return 0;
			}
			return 1;
		case ConditionCurPlayerPropType.ItemCountByCid:
			return LogicItemModule.Instance.GetItemCount(logicPlayer, curValueParams.get_Item(0));
		case ConditionCurPlayerPropType.ItemCountByType:
		{
			int type2 = curValueParams.get_Item(0);
			int subType = curValueParams.get_Item(1);
			int quality = curValueParams.get_Item(2);
			int star = curValueParams.get_Item(3);
			return LogicItemModule.Instance.CountItemByType(logicPlayer, type2, subType, quality, star);
		}
		case ConditionCurPlayerPropType.QuestHasCommitted:
		{
			int cid3 = curValueParams.get_Item(0);
			if (logicPlayer.GetQuestStatus(cid3) != QuestStatusAll.Committed)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.QuestHasAccepted:
		{
			int cid4 = curValueParams.get_Item(0);
			if (logicPlayer.GetQuestStatus(cid4) != QuestStatusAll.Accepted)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.QuestHasFinished:
		{
			int cid = curValueParams.get_Item(0);
			if (logicPlayer.GetQuestStatus(cid) != QuestStatusAll.Finished)
			{
				return 0;
			}
			return 1;
		}
		case ConditionCurPlayerPropType.QuestStatus:
		{
			int cid2 = curValueParams.get_Item(0);
			return (int)logicPlayer.GetQuestStatus(cid2);
		}
		case ConditionCurPlayerPropType.HeroCountByCid:
		{
			int key = curValueParams.get_Item(0);
			if (logicPlayer.heroes.TryGetValue(key, out var value))
			{
				if (curValueParams.Count > 1)
				{
					int num8 = curValueParams.get_Item(1);
					int num9 = curValueParams.get_Item(2);
					int num10 = curValueParams.get_Item(3);
					int num11 = curValueParams.get_Item(4);
					if ((num8 != -1 && value.awakenLevel < num8) || (num9 != -1 && value.level < num9) || (num10 != -1 && value.star < num10) || (num11 != -1 && value.fateTrajectory < num11))
					{
						return 0;
					}
					return 1;
				}
				return 1;
			}
			return 0;
		}
		case ConditionCurPlayerPropType.HeroCountByType:
		{
			int num3 = curValueParams.get_Item(0);
			int num4 = curValueParams.get_Item(1);
			int num5 = curValueParams.get_Item(2);
			int num6 = curValueParams.get_Item(3);
			int num7 = 0;
			{
				foreach (LogicHeroData value2 in logicPlayer.heroes.Values)
				{
					if ((num3 == -1 || value2.awakenLevel >= num3) && (num4 == -1 || value2.level >= num4) && (num5 == -1 || value2.star >= num5) && (num6 == -1 || value2.fateTrajectory >= num6))
					{
						num7++;
					}
				}
				return num7;
			}
		}
		case ConditionCurPlayerPropType.PLAYER_PARAMS:
		{
			int num = 0;
			for (int i = 0; i < curValueParams.Count; i++)
			{
				num += logicPlayer.GetPlayerParams(curValueParams.get_Item(i));
			}
			return num;
		}
		default:
			throw new Exception($"关卡逻辑层不支持的条件类型：2 - {type}");
		}
	}

	public void InitId(long playerId, Level level)
	{
		id = playerId;
		this.level = level;
	}

	public void InitByPOD(LogicPlayer logicPlayer, LevelPlayerSavePOD playerSavePOD)
	{
		this.logicPlayer = logicPlayer;
		logicPlayer.levelPlayer = this;
		if (playerSavePOD != null)
		{
			checkPointIds = playerSavePOD.checkPointIds;
			_waitForInitBuffs = ((playerSavePOD.buffs.Count > 0) ? playerSavePOD.buffs : null);
			isQuickBarDisabled = playerSavePOD.isQuickBarDisabled;
			heroHpMap = playerSavePOD.heroHpMap.Clone();
			heroSpMap = playerSavePOD.heroSpMap.Clone();
		}
		else
		{
			checkPointIds = null;
			_waitForInitBuffs = null;
		}
		formationHeroes = new List<LevelHero>();
		UpdateFormationHeroes(logicPlayer.formation, isSync: false);
		LevelEntityPOD levelEntityPOD = playerSavePOD?.heroEntity;
		if (levelEntityPOD != null)
		{
			entity = LevelHeroEntity.CreateFromPool(levelEntityPOD);
		}
		else
		{
			entity = LevelHeroEntity.CreateFromPool(level.AllocateId());
		}
		entity.Init(this, leaderHero.heroData.skinCid);
		isReadyToStart = false;
	}

	public void UpdateFormationHeroes(LogicFormationData formation, bool isSync)
	{
		Dictionary<long, LevelHero> dictionary = DictionaryPool<long, LevelHero>.Get();
		foreach (LevelHero formationHero in formationHeroes)
		{
			dictionary.Add(formationHero.id, formationHero);
		}
		formationHeroes.Clear();
		leaderHero = null;
		foreach (LevelFormationHeroData value4 in formation.heroes.Values)
		{
			if (value4.heroData != null)
			{
				if (dictionary.TryGetValue(value4.id, out var value))
				{
					value.UpdateData(value4.heroData, value4.isBench);
					dictionary.Remove(value4.id);
				}
				else
				{
					value = ClassPool<LevelHero>.Get();
					value.Init(this, value4.heroData, value4.isBench);
				}
				value.SetHP(heroHpMap.TryGetValue(value.id, out var value2) ? value2 : (-1));
				value.SetSP(heroSpMap.TryGetValue(value.id, out var value3) ? value3 : (-1));
				formationHeroes.Add(value);
				if (value.id == formation.leaderHeroId)
				{
					leaderHero = value;
				}
			}
		}
		if (leaderHero == null)
		{
			leaderHero = ((formationHeroes.Count > 0) ? formationHeroes.get_Item(0) : null);
			List<long> list = new List<long>();
			foreach (LevelFormationHeroData value5 in formation.heroes.Values)
			{
				list.Add(value5.heroData.id);
			}
			LogicLog.LogFatal($"游戏服同步逻辑服阵型失败，找不到队长。当前阵型id列表：[{string.Join(',', list)}], 缓存的leaderHeroId:{formation.leaderHeroId}");
		}
		foreach (LevelHero value6 in dictionary.Values)
		{
			ClassPool<LevelHero>.Put(value6);
		}
		DictionaryPool<long, LevelHero>.Put(dictionary);
		if (isSync)
		{
			region.UpdateFormationHeroes(this, formationHeroes, isFormationChange: true);
		}
	}

	public void OnHeroDataUpdate(List<HeroPOD> heroes, List<LogicHeroData> upgradeHeroes)
	{
		List<LevelHero> list = ListPool<LevelHero>.Get();
		foreach (HeroPOD hero in heroes)
		{
			foreach (LevelHero formationHero in formationHeroes)
			{
				if (formationHero.heroData.id == hero.id)
				{
					list.Add(formationHero);
					break;
				}
			}
		}
		foreach (LogicHeroData upgradeHero in upgradeHeroes)
		{
			if (heroHpMap.ContainsKey(upgradeHero.id))
			{
				heroHpMap.set_Item(upgradeHero.id, upgradeHero.attrs[2]);
			}
		}
		foreach (LevelHero item in list)
		{
			if (heroHpMap.TryGetValue(item.id, out var value))
			{
				value = Math.Min(value, item.heroData.attrs[2]);
				heroHpMap.set_Item(item.id, value);
			}
		}
		region.UpdateFormationHeroes(this, list, isFormationChange: false);
		ListPool<LevelHero>.Put(list);
	}

	public void ChangeLeaderHero(long id, bool isPassive = false)
	{
		foreach (LevelHero formationHero in formationHeroes)
		{
			if (formationHero.heroData.id == id)
			{
				ChangeLeaderHero(formationHero, isPassive);
				break;
			}
		}
	}

	public void ChangeLeaderHero(LevelHero hero, bool isPassive = false)
	{
		if (hero?.heroData == null)
		{
			LogicLog.LogFatal("切换队长时找不到heroData.");
			return;
		}
		leaderHero = hero;
		entity.UpdateSkin(hero.heroData.skinCid);
		if (isPassive)
		{
			InvincibleForSec(1f);
		}
		region.NotifyLeaderHeroChanged(this);
	}

	public LevelHero GetFormationHero(int cid)
	{
		foreach (LevelHero formationHero in formationHeroes)
		{
			if (formationHero.heroData.cid == cid)
			{
				return formationHero;
			}
		}
		return null;
	}

	public void SetEntity(LevelHeroEntity entity)
	{
		this.entity = entity;
	}

	public void OnEnterRegion(LevelRegion region)
	{
		_region = region;
		entity.SetRegion(region);
		if (_waitForInitBuffs != null)
		{
			InitBuffs(_waitForInitBuffs);
			_waitForInitBuffs = null;
		}
		RefreshTrackQuestTargetEntity();
		manualTrackingEntity = null;
		gameScenePhasing = GameScenePhasing.Main;
	}

	public void OnLeaveRegion()
	{
		trackQuestTargetsExceptArea.Clear();
		manualTrackingEntity = null;
		_region = null;
	}

	public void LogicOnUpdate()
	{
		if (entity != null)
		{
			entity.LogicOnUpdate();
		}
		_buffManager?.LogicOnUpdate();
	}

	public bool ClientMoveHero(Vector3Logic position)
	{
		return entity.ClientMove(position);
	}

	public void OnLeaveLevel()
	{
		_buffManager?.Dispose();
		entity.ClearOccupation(mutually: true);
		region.RemovePlayer(this);
		level = null;
	}

	public LevelEntity GetValidLatestCheckPoint(int regionCid = 0)
	{
		if (region == null || region.CfgRegionInstance == null)
		{
			return null;
		}
		if (regionCid == 0)
		{
			regionCid = region.CfgRegionInstance.Id;
		}
		if (latestCheckPoints.TryGetValue(regionCid, out var value) && value.isAvailable && value.isCheckPointActive)
		{
			return value;
		}
		return null;
	}

	public void SaveCheckPoint()
	{
		LevelEntity levelEntity = null;
		LevelEntity validLatestCheckPoint = GetValidLatestCheckPoint();
		if (validLatestCheckPoint != null)
		{
			levelEntity = validLatestCheckPoint;
		}
		else
		{
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			region.GetEntitiesByTagOrMcid(65534, list);
			float num = float.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				LevelEntity levelEntity2 = list.get_Item(i);
				if (levelEntity2.isCheckPointActive)
				{
					Vector3Logic vector3Logic = levelEntity2.position - entity.position;
					if (vector3Logic.sqrMagnitude < num)
					{
						num = vector3Logic.sqrMagnitude;
						levelEntity = levelEntity2;
					}
				}
			}
			ListPool<LevelEntity>.Put(list);
		}
		if (checkPointIds == null)
		{
			Dictionary<int, int> dictionary = (checkPointIds = new Dictionary<int, int>());
		}
		if (levelEntity != null)
		{
			checkPointIds.set_Item(region.CfgRegionInstance.Id, levelEntity.entityConfig.id);
		}
		else
		{
			checkPointIds.Remove(region.CfgRegionInstance.Id);
		}
	}

	public bool IsInterested(LevelEntity entity, bool includeInactive = false, bool includeRemoved = false)
	{
		if (entity == null)
		{
			return false;
		}
		if ((includeInactive || entity.isActive) && (includeRemoved || !entity.isRemoved))
		{
			if (entity.HasDynamicParam(EntityDynamicParamType.Area))
			{
				return !entity.isTemporarilyHidden;
			}
			return this.entity.aoiEntities.Contains(entity);
		}
		return false;
	}

	public bool InterestedEntityIn(List<LevelEntity> entities, bool includeInactive = false, bool includeRemoved = false)
	{
		foreach (LevelEntity entity in entities)
		{
			if (IsInterested(entity, includeInactive, includeRemoved))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetInterestedFromList(IReadOnlyList<LevelEntity> entities, List<LevelEntity> interestedEntities, bool includeInactive = false, bool includeRemoved = false)
	{
		for (int i = 0; i < entities.Count; i++)
		{
			LevelEntity item = entities.get_Item(i);
			if (IsInterested(item, includeInactive, includeRemoved))
			{
				interestedEntities.Add(item);
			}
		}
		return interestedEntities.Count > 0;
	}

	public override bool TriggerBuffService(ServiceTriggerType triggerType, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		if (!LevelServiceModule.CanTriggerBuff(triggerType))
		{
			return false;
		}
		bool result = base.TriggerBuffService(triggerType, objectParam, valueTypeParam);
		for (int i = 0; i < formationHeroes.Count; i++)
		{
			if (formationHeroes.get_Item(i).TriggerBuffService(triggerType, objectParam, valueTypeParam))
			{
				result = true;
			}
		}
		return result;
	}

	public bool RefreshTrackQuestTargetEntity()
	{
		HashSet<LevelEntity> hashSet = HashSetPool<LevelEntity>.Get();
		hashSet.EnsureCapacity(trackQuestTargetsExceptArea.Count);
		hashSet.AddRange(trackQuestTargetsExceptArea);
		trackQuestTargetsExceptArea.Clear();
		if (logicPlayer.trackQuestCids.Count == 0)
		{
			int count = hashSet.Count;
			HashSetPool<LevelEntity>.Put(hashSet);
			return count > 0;
		}
		List<(int, CfgQuest)> list = ListPool<(int, CfgQuest)>.Get();
		logicPlayer.GetProcessingQuestInChildren(list);
		List<CfgQuest> list2 = ListPool<CfgQuest>.Get();
		foreach (var item2 in list)
		{
			CfgQuest item = item2.Item2;
			if (item.TargetRegion == region.CfgRegionInstance.Id)
			{
				list2.Add(item);
			}
		}
		ListPool<(int, CfgQuest)>.Put(list);
		if (list2.Count == 0)
		{
			ListPool<CfgQuest>.Put(list2);
			int count2 = hashSet.Count;
			HashSetPool<LevelEntity>.Put(hashSet);
			return count2 > 0;
		}
		foreach (CfgQuest item3 in list2)
		{
			foreach (int item4 in item3.TargetShowEntity)
			{
				LevelEntity entityByTagOrMcid = region.GetEntityByTagOrMcid(item4);
				if (entityByTagOrMcid != null && !entityByTagOrMcid.HasDynamicParam(EntityDynamicParamType.Area))
				{
					trackQuestTargetsExceptArea.Add(entityByTagOrMcid);
				}
			}
		}
		bool result = !hashSet.SetEquals(trackQuestTargetsExceptArea);
		ListPool<CfgQuest>.Put(list2);
		HashSetPool<LevelEntity>.Put(hashSet);
		return result;
	}

	public void RefreshTrackQuestEntityAndForceRefreshAOI()
	{
		if (RefreshTrackQuestTargetEntity())
		{
			region?.RefreshPlayerAOIEntities(this, refreshAreaEntity: false);
		}
	}

	private void InvincibleForSec(float second)
	{
		_invincibleEndFrame = level.levelFrame + (int)(second * 30f);
	}

	public void CheckTeamHP()
	{
		if (isTeamWipe)
		{
			return;
		}
		isTeamWipe = true;
		bool isDead = leaderHero.isDead;
		LevelHero levelHero = null;
		foreach (LevelHero formationHero in formationHeroes)
		{
			if (!formationHero.isDead)
			{
				isTeamWipe = false;
				if (levelHero == null)
				{
					levelHero = formationHero;
				}
			}
			else
			{
				formationHero.OnDead();
			}
		}
		if (isDead && levelHero != null)
		{
			ChangeLeaderHero(levelHero, isPassive: true);
		}
		else if (isTeamWipe)
		{
			bool num = _buffManager != null && _buffManager.HasBuff();
			_buffManager?.RemoveAll(cleanBuffEvenIsSave: false);
			if (num)
			{
				region.NotifyClearHeroBuff(this, 0L, isForceClearAll: false);
			}
			region.NotifyTeamWipe(this);
		}
	}

	public void Revive()
	{
		foreach (LevelHero formationHero in formationHeroes)
		{
			formationHero.ResetLevelAttr();
		}
		isTeamWipe = false;
		LevelEntity levelEntity = GetValidLatestCheckPoint();
		if (levelEntity == null)
		{
			levelEntity = region.GetNearestPortal(this);
		}
		Vector3Logic position;
		if (levelEntity == null)
		{
			LogicLog.LogError("复活传送失败，找不到任何存档点，也找不到出生点");
		}
		else if (LgLevelEntityUtil.GetTeleportPos(levelEntity, out position))
		{
			region.InnerTeleport(this, position, levelEntity.dirUnnormalized, isNotify: true);
		}
		region.NotifyHeroesAttr(this, formationHeroes, AttrChangeReason.Revive);
		region.NotifyRevive(this);
	}

	public bool isTrackingEntity(LevelEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (!trackQuestTargetsExceptArea.Contains(entity))
		{
			return manualTrackingEntity == entity;
		}
		return true;
	}

	public bool CanManuallyLeaveLevel()
	{
		if (entity.IsInOccupation(EntityOccupationStatus.Battle) || entity.IsInOccupation(EntityOccupationStatus.Dialog))
		{
			return false;
		}
		return true;
	}

	public override IPOD GeneratePOD()
	{
		return new LevelPlayerPOD
		{
			id = logicPlayer.id,
			name = logicPlayer.name,
			level = logicPlayer.level,
			exp = logicPlayer.exp,
			avatar = logicPlayer.avatar,
			avatarFrame = logicPlayer.avatarFrame,
			unsafe_formationHeroes = formationHeroes?.ConvertAll((LevelHero hero) => hero.GeneratePOD() as LevelHeroPOD),
			leaderHeroId = logicPlayer.leaderHeroId,
			unsafe_buffs = buffManager?.GenerateBuffPODs(),
			followerId = ((entityFollowingMe != null) ? entityFollowingMe.id : 0),
			isQuickBarDisabled = isQuickBarDisabled
		};
	}

	public LevelOtherPlayerPOD GenOtherPlayerPOD()
	{
		return new LevelOtherPlayerPOD
		{
			id = logicPlayer.id,
			name = logicPlayer.name,
			level = logicPlayer.level,
			exp = logicPlayer.exp,
			avatar = logicPlayer.avatar,
			avatarFrame = logicPlayer.avatarFrame,
			unsafe_formationHeroes = formationHeroes?.ConvertAll((LevelHero hero) => hero.GeneratePOD() as LevelHeroPOD),
			leaderHeroId = logicPlayer.leaderHeroId
		};
	}

	public LevelPlayerSavePOD GenerateSavePOD()
	{
		return new LevelPlayerSavePOD
		{
			unsafe_checkPointIds = checkPointIds?.Clone(),
			heroEntity = (entity.GeneratePOD() as LevelEntityPOD),
			isQuickBarDisabled = isQuickBarDisabled,
			regionCid = region.CfgRegionInstance.Id,
			followerId = (LgLevelEntityUtil.NeedSaveFollowRelation(entityFollowingMe) ? entityFollowingMe.id : 0),
			unsafe_buffs = _buffManager?.GenerateBuffPODs()
		};
	}

	public override void OnReset()
	{
		base.OnReset();
		id = 0L;
		session = null;
		if (logicPlayer != null)
		{
			logicPlayer.levelPlayer = null;
		}
		logicPlayer = null;
		level = null;
		if (formationHeroes != null)
		{
			foreach (LevelHero formationHero in formationHeroes)
			{
				ClassPool<LevelHero>.Put(formationHero);
			}
			formationHeroes.Clear();
			formationHeroes = null;
		}
		leaderHero = null;
		if (entity != null)
		{
			ClassPool.Put(entity);
			entity = null;
		}
		checkPointIds = null;
		_waitForInitBuffs = null;
		storyDialogCid = 0;
		isReadyToStart = false;
		entityFollowingMe = null;
		_region = null;
		gameScenePhasing = GameScenePhasing.Main;
		trackQuestTargetsExceptArea.Clear();
		manualTrackingEntity = null;
		heroHpMap.Clear();
		heroSpMap.Clear();
		leaveLevelFlag = null;
		isTeamWipe = false;
		battleId = 0L;
		isQuickBarDisabled = false;
		_invincibleEndFrame = 0;
		latestCheckPoints.Clear();
	}
}
