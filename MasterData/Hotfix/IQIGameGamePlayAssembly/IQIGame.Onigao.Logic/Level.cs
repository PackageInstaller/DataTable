using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class Level : BaseLevelEO
{
	private int _IdGenerator;

	private List<LevelPlayer> m_Players;

	private Queue<LevelPlayer> _tempUpdatePlayerQueue = new Queue<LevelPlayer>();

	private List<LevelRegion> m_Regions;

	private long _hostPlayerId;

	private bool _allPlayerEntered;

	private bool? _oldIsInTimePauseMode;

	private bool _isSaveDirty;

	private LevelSaveReason _saveReason;

	private readonly Queue<DataSyncEventPOD> _pendingDataSyncEvents = new Queue<DataSyncEventPOD>();

	private HashSet<int> _droppedEntities = new HashSet<int>();

	private int _drivingSaveFrame;

	public long createTime;

	private int _saveVersion;

	private LevelSavePOD _upgradedSave;

	private bool _activationCompleted;

	public new uint MaxStore => 1u;

	public List<ISession> AllSessions { get; private set; }

	public long id { get; private set; }

	public bool isLocal { get; private set; }

	public CfgLevel cfgLevel { get; private set; }

	public Dictionary<int, int> levelParams { get; private set; }

	public int levelFrame { get; private set; }

	public FixedRandom random { get; private set; }

	public LevelPlayer leaderPlayer => GetHostPlayer();

	public List<LevelPlayer> players => m_Players;

	public bool isStart { get; private set; }

	public bool isActive { get; private set; }

	public ServiceDelayManager delayServiceMgr { get; private set; }

	public LgLevelDelayActionManager delayActionMgr { get; private set; }

	public List<LevelRegion> regions => m_Regions;

	public int customTimeHour { get; private set; } = -1;

	public int curTimeHour => GetCurTimeHour();

	private LevelSavePOD savePod4Init { get; set; }

	internal bool ActivationFailed { get; private set; }

	public bool isClientPause { get; private set; }

	public void Init(CreateLevelPOD levelPOD, LevelSavePOD levelSavePOD, bool saveUpgraded = false, int latestSaveVersion = 0)
	{
		_activationCompleted = false;
		ActivationFailed = false;
		_saveVersion = levelSavePOD?.saveVersion ?? latestSaveVersion;
		_upgradedSave = (saveUpgraded ? levelSavePOD.Clone() : null);
		if (levelSavePOD != null && levelSavePOD.idGenerator != 0)
		{
			savePod4Init = levelSavePOD;
		}
		id = levelPOD.id;
		long seed = ((savePod4Init == null) ? levelPOD.randomSeed : savePod4Init.randomSeed);
		random = new FixedRandom(seed);
		isLocal = levelPOD.isLocal;
		_hostPlayerId = levelPOD.hostPlayerId;
		cfgLevel = TableCenter.level.Get(levelPOD.cid);
		levelParams = new Dictionary<int, int>();
		m_Regions = new List<LevelRegion>();
		delayServiceMgr = new ServiceDelayManager();
		delayActionMgr = new LgLevelDelayActionManager();
		_droppedEntities.Clear();
		_droppedEntities.AddRange(levelPOD.droppedEntityMCid);
		m_Players = new List<LevelPlayer>();
		AllSessions = new List<ISession>();
		LevelPlayer levelPlayer = ClassPool.Get<LevelPlayer>();
		levelPlayer.InitId(_hostPlayerId, this);
		m_Players.Add(levelPlayer);
		foreach (long allPlayer in levelPOD.allPlayers)
		{
			if (allPlayer != _hostPlayerId && allPlayer != 0L)
			{
				levelPlayer = ClassPool.Get<LevelPlayer>();
				levelPlayer.InitId(allPlayer, this);
				m_Players.Add(levelPlayer);
			}
		}
	}

	private void Build()
	{
		if (savePod4Init != null)
		{
			_IdGenerator = savePod4Init.idGenerator;
			levelFrame = savePod4Init.levelFrame;
			customTimeHour = savePod4Init.timeHour;
			foreach (KeyValuePair<int, int> levelParam in savePod4Init.levelParams)
			{
				levelParams.set_Item(levelParam.Key, levelParam.Value);
			}
		}
		for (int i = 0; i < cfgLevel.Regions.Count; i++)
		{
			int num = cfgLevel.Regions.get_Item(i);
			LevelRegionSavePOD value = null;
			savePod4Init?.regionSaves?.TryGetValue(num, out value);
			LevelRegion levelRegion = ClassPool.Get<LevelRegion>();
			levelRegion.Init(num, value, this, leaderPlayer);
			m_Regions.Add(levelRegion);
		}
		_ = savePod4Init;
		foreach (CfgLevelParam data in TableCenter.levelParam.DataList)
		{
			if ((savePod4Init == null || data.RecordMode == PlayEventParamRecordMode.ResetOnLeaveLevel) && data.DefaultValue != 0)
			{
				levelParams.TryAdd(data.Id, data.DefaultValue);
			}
		}
	}

	public LevelPlayer InitPlayer(LogicPlayer logicPlayer)
	{
		long key = logicPlayer.id;
		LevelPlayer player = GetPlayer(key);
		if (player == null)
		{
			return null;
		}
		LevelPlayerSavePOD value = null;
		savePod4Init?.playerSaves.TryGetValue(key, out value);
		player.InitByPOD(logicPlayer, value);
		if (player.id == _hostPlayerId)
		{
			Build();
			isStart = true;
		}
		return player;
	}

	public bool EnterLevel(LevelPlayer player, ISession session)
	{
		if (player.logicPlayer.id == _hostPlayerId)
		{
			foreach (LevelRegion region in regions)
			{
				region.Enable();
			}
		}
		player.session = session;
		AllSessions.Add(session);
		int num = cfgLevel.Regions.get_Item(0);
		int regionCid = player.logicPlayer.playData.regionCid;
		if (regionCid != 0)
		{
			num = regionCid;
		}
		if (!ValidateRegion(num))
		{
			return false;
		}
		int portalTagOrMcid = 65535;
		int portalId = player.logicPlayer.playData.portalId;
		int value;
		if (portalId != 0)
		{
			portalTagOrMcid = portalId;
		}
		else if (player.checkPointIds != null && player.checkPointIds.TryGetValue(num, out value))
		{
			portalTagOrMcid = value;
		}
		int num2 = EnterRegionAndTeleport(player, num, portalTagOrMcid, isEnterLevel: true);
		if (num2 != 0)
		{
			LogicLog.LogFatal("进入关卡失败，传送失败。错误原因 " + ErrorCode.ToDebugName(num2));
			return false;
		}
		RestorePlayerFollower(player);
		TryBroadcastEnterLevel();
		return true;
	}

	private void RestorePlayerFollower(LevelPlayer player)
	{
		if (savePod4Init != null && savePod4Init.playerSaves.TryGetValue(player.id, out var value) && value.followerId != 0 && player.entityFollowingMe == null)
		{
			LevelEntity entityById = player.region.GetEntityById(value.followerId);
			if (entityById == null)
			{
				LogGame.LogError($"还原NPC跟随失败，当前地区不存在可用的存档实体。玩家:{player.id}，实体:{value.followerId}");
			}
			else if (entityById.CanFollowHero(player))
			{
				entityById.FollowHero(player);
			}
		}
	}

	public void TryBroadcastEnterLevel()
	{
		if (_allPlayerEntered)
		{
			return;
		}
		bool flag = true;
		foreach (LevelPlayer player in m_Players)
		{
			if (player.session == null)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (LevelPlayer player2 in m_Players)
		{
			List<LevelEntityPOD> entityPODsAfterEnterRegion = GetEntityPODsAfterEnterRegion(player2);
			EnterLevelPOD level = GenEnterLevelPOD(player2.id, entityPODsAfterEnterRegion);
			SLevelLogicModule.NetCore.SC_NotifyEnter(player2.session, level);
		}
		_allPlayerEntered = true;
	}

	private List<LevelEntityPOD> GetEntityPODsAfterEnterRegion(LevelPlayer p)
	{
		p.region.CalcAOIEntities(p, refreshAreaEntity: true, out var modifiedList, out var _);
		modifiedList = modifiedList ?? new List<LevelEntityPOD>();
		foreach (LevelPlayer player in p.region.players)
		{
			modifiedList.Add(player.entity.GeneratePOD() as LevelEntityPOD);
		}
		return modifiedList;
	}

	public LevelPlayer GetHostPlayer()
	{
		foreach (LevelPlayer player in m_Players)
		{
			if (player.logicPlayer.id == _hostPlayerId)
			{
				return player;
			}
		}
		return null;
	}

	public bool Save(LevelSaveReason reason, bool now = false)
	{
		if (now)
		{
			return SaveAndSendPendingDataSyncEvents(reason);
		}
		_isSaveDirty = true;
		_saveReason = reason;
		return true;
	}

	public void CheckSaveInstantly()
	{
		if (_isSaveDirty || (_pendingDataSyncEvents.Count > 0 && CanSaveLevel(logFailure: false)))
		{
			SaveAndSendPendingDataSyncEvents(_isSaveDirty ? _saveReason : LevelSaveReason.DataSync);
		}
	}

	public void EnqueueDataSyncEvent(DataSyncEventPOD update)
	{
		_pendingDataSyncEvents.Enqueue(update.Clone());
	}

	private bool SaveAndSendPendingDataSyncEvents(LevelSaveReason reason)
	{
		int count = _pendingDataSyncEvents.Count;
		if (!DoSave(reason))
		{
			return false;
		}
		try
		{
			for (int i = 0; i < count; i++)
			{
				DataSyncEventPOD update = _pendingDataSyncEvents.Peek();
				LogicDataSyncModule.Instance.SendToGame(update);
				_pendingDataSyncEvents.Dequeue();
			}
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
			return false;
		}
	}

	private bool DoSave(LevelSaveReason reason)
	{
		try
		{
			if (LogicHelper.SaveLevel == null || !LogicDataSyncModule.Instance.HasGameRoute)
			{
				return false;
			}
			if (cfgLevel.ResetOnLeave)
			{
				_isSaveDirty = false;
				_saveReason = LevelSaveReason.None;
				return true;
			}
			if (!CanSaveLevel())
			{
				return false;
			}
			foreach (LevelPlayer player in players)
			{
				player.SaveCheckPoint();
			}
			LogicHelper.SaveLevel(leaderPlayer.id, id, GenerateSavePOD());
			LogicLog.LogWarning($"关卡存档成功 类型：{reason}");
			_isSaveDirty = false;
			_saveReason = LevelSaveReason.None;
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
			return false;
		}
	}

	public bool CanSaveLevel(bool logFailure = true)
	{
		if (!_activationCompleted)
		{
			return false;
		}
		if (delayServiceMgr.KeyDelayExisted())
		{
			if (logFailure)
			{
				LogicLog.LogImportantWarning("无法存档，当前有关键延时服务未执行。");
			}
			return false;
		}
		for (int i = 0; i < m_Regions.Count; i++)
		{
			if (!m_Regions.get_Item(i).CanSave(logFailure))
			{
				return false;
			}
		}
		return true;
	}

	public void LogicOnUpdate()
	{
		if (!_allPlayerEntered || !_activationCompleted)
		{
			return;
		}
		_drivingSaveFrame++;
		bool flag = _pendingDataSyncEvents.Count > 0;
		bool flag2 = _isSaveDirty && _drivingSaveFrame % 30 == 0;
		if ((flag | flag2) && CanSaveLevel(logFailure: false))
		{
			SaveAndSendPendingDataSyncEvents(flag ? LevelSaveReason.DataSync : _saveReason);
		}
		if (!isActive || isClientPause)
		{
			return;
		}
		bool flag3 = IsInTimePauseMode();
		if (!_oldIsInTimePauseMode.HasValue || flag3 != _oldIsInTimePauseMode)
		{
			SwitchEntityBehaviour(flag3);
			_oldIsInTimePauseMode = flag3;
		}
		if (flag3)
		{
			return;
		}
		try
		{
			levelFrame++;
			for (int i = 0; i < m_Players.Count; i++)
			{
				m_Players.get_Item(i).LogicOnUpdate();
			}
			for (int j = 0; j < m_Regions.Count; j++)
			{
				m_Regions.get_Item(j).LogicOnUpdate();
			}
			delayServiceMgr.LogicOnUpdate();
			delayActionMgr.LogicOnUpdate();
			for (int k = 0; k < m_Players.Count; k++)
			{
				LevelPlayer levelPlayer = m_Players.get_Item(k);
				if (levelPlayer.leaveLevelFlag != null && Save(LevelSaveReason.ExecLeaveLevel, now: true))
				{
					_tempUpdatePlayerQueue.Enqueue(levelPlayer);
				}
			}
			while (_tempUpdatePlayerQueue.Count > 0)
			{
				LevelPlayer levelPlayer2 = _tempUpdatePlayerQueue.Dequeue();
				ExecParamLeaveLevel leaveLevelFlag = levelPlayer2.leaveLevelFlag;
				Singleton<SLevelLogicModule>.Instance.LeaveLevel(levelPlayer2, leaveLevelFlag.outRegionCid, leaveLevelFlag.outPortalMcid, 0);
			}
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
	}

	private void SwitchEntityBehaviour(bool isPause)
	{
		foreach (LevelRegion region in regions)
		{
			region.SwitchEntityBehaviour(isPause);
		}
	}

	public LevelRegion GetRegion(int regionCid)
	{
		for (int i = 0; i < m_Regions.Count; i++)
		{
			LevelRegion levelRegion = m_Regions.get_Item(i);
			if (levelRegion.CfgRegionInstance.Id == regionCid)
			{
				return levelRegion;
			}
		}
		return null;
	}

	public LevelPlayer GetPlayer(long id)
	{
		for (int i = 0; i < m_Players.Count; i++)
		{
			LevelPlayer levelPlayer = m_Players.get_Item(i);
			if (levelPlayer.id == id)
			{
				return levelPlayer;
			}
		}
		return null;
	}

	public bool HasPlayers()
	{
		return m_Players.Count > 0;
	}

	public int AllocateId()
	{
		return ++_IdGenerator;
	}

	private bool ValidateRegion(int regionCid)
	{
		if (TableCenter.regionInstance.Get(regionCid) == null)
		{
			return false;
		}
		return cfgLevel.Regions.IndexOf(regionCid) != -1;
	}

	public LevelEntity GetEntityById(int regionCid, int entityId)
	{
		return GetRegion(regionCid)?.GetEntityById(entityId);
	}

	public LevelEntity GetEntityByTagOrMcid(int regionCid, int tagOrMcid)
	{
		return GetRegion(regionCid)?.GetEntityByTagOrMcid(tagOrMcid);
	}

	public void GetEntitiesByTagOrMcid(int regionCid, int tagOrMcid, List<LevelEntity> results)
	{
		GetRegion(regionCid)?.GetEntitiesByTagOrMcid(tagOrMcid, results);
	}

	public int EnterRegionAndTeleport(LevelPlayer player, int regionCid, int portalTagOrMcid, bool isEnterLevel)
	{
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		GetEntitiesByTagOrMcid(regionCid, portalTagOrMcid, list);
		if (list.Count == 0)
		{
			LogicLog.LogError($"传送失败，根据portalTagOrMcid {portalTagOrMcid} 找不到实体。");
			portalTagOrMcid = 65535;
			GetEntitiesByTagOrMcid(regionCid, portalTagOrMcid, list);
		}
		if (list.Count == 0)
		{
			LogicLog.LogError($"传送失败，根据portalTagOrMcid {portalTagOrMcid} 找不到实体。");
			ListPool<LevelEntity>.Put(list);
			return 7;
		}
		LevelEntity levelEntity = null;
		foreach (LevelEntity item in list)
		{
			if (item.isCheckPoint && item.isCheckPointActive)
			{
				levelEntity = item;
				break;
			}
		}
		ListPool<LevelEntity>.Put(list);
		if (levelEntity == null)
		{
			LogicLog.LogError($"传送失败，目标实体 {portalTagOrMcid} 不是传送点或未激活。");
			return 14;
		}
		if (!LgLevelEntityUtil.GetTeleportPos(levelEntity, out var position))
		{
			return 9;
		}
		InnerEnterRegionAndTeleport(player, regionCid, position, levelEntity.dirUnnormalized, isEnterLevel, levelEntity);
		LogicQuestModule.Instance.SetAllFailed(player.logicPlayer);
		return 0;
	}

	internal void InnerEnterRegionAndTeleport(LevelPlayer player, int regionCid, Vector3Logic position, Vector3Logic dirUnnormalized, bool isEnterLevel, LevelEntity portal, bool noEffectDisplay = false)
	{
		if (player.region == null || player.region.CfgRegionInstance.Id != regionCid)
		{
			player.latestCheckPoints.Clear();
			if (portal != null && portal.isCheckPoint && portal.isCheckPointActive)
			{
				player.latestCheckPoints.set_Item(regionCid, portal);
			}
			LevelRegion region = GetRegion(regionCid);
			if (player.entityFollowingMe != null)
			{
				player.entityFollowingMe.StopFollow(player);
			}
			player.region?.ClearAllAOIEntities(player, removeArea: true);
			player.region?.RemovePlayer(player);
			if (m_Players.Count == 1)
			{
				isActive = false;
			}
			region.AddPlayer(player, position, dirUnnormalized);
			List<int> list = ListPool<int>.Get();
			list.Add(region.CfgRegionInstance.Id);
			LogicQuestModule.Instance.TargetListen(player.logicPlayer, QuestTargetType.ENTER_REGION, list);
			ListPool<int>.Put(list);
			if (!isEnterLevel)
			{
				List<LevelEntityPOD> entityPODsAfterEnterRegion = GetEntityPODsAfterEnterRegion(player);
				region.NotifyEnterRegion(player, entityPODsAfterEnterRegion);
				if (isActive)
				{
					region.OnEnterRegionAfterActiveAll(player);
				}
			}
			return;
		}
		LevelEntity validLatestCheckPoint = player.GetValidLatestCheckPoint();
		if (portal != null && portal.isCheckPoint && portal.isCheckPointActive)
		{
			player.latestCheckPoints.set_Item(regionCid, portal);
		}
		if (!player.region.InnerTeleport(player, position, dirUnnormalized, !isEnterLevel, noEffectDisplay ? LevelMoveReason.TeleportNoEffect : LevelMoveReason.Teleport))
		{
			if (validLatestCheckPoint != null)
			{
				player.latestCheckPoints.set_Item(regionCid, validLatestCheckPoint);
			}
			else
			{
				player.latestCheckPoints.Remove(regionCid);
			}
		}
	}

	public bool IsAllPlayersReady()
	{
		bool result = true;
		for (int i = 0; i < m_Players.Count; i++)
		{
			if (!m_Players.get_Item(i).isReadyToStart)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void FinishActivation()
	{
		if (!ActivationFailed && !isActive && IsAllPlayersReady())
		{
			try
			{
				Active();
				SLevelLogicModule.NetCore.SC_NotifyStart_Broadcast(AllSessions);
				OnEnterRegionAfterActiveAll();
			}
			catch
			{
				ActivationFailed = true;
				throw;
			}
			_activationCompleted = true;
			LevelSavePOD levelSavePOD = TakeUpgradedSave(_hostPlayerId);
			if (levelSavePOD != null)
			{
				LogicHelper.SaveLevel?.Invoke(levelSavePOD.hostPlayerId, levelSavePOD.id, levelSavePOD);
				LogicLog.LogWarning($"关卡升级存档已调用保存通知: pid={levelSavePOD.hostPlayerId}, levelId={levelSavePOD.id}, levelCid={levelSavePOD.cid}, version={levelSavePOD.saveVersion}");
			}
			savePod4Init = null;
		}
	}

	public void Active()
	{
		if (isActive)
		{
			return;
		}
		isActive = true;
		foreach (LevelRegion region in regions)
		{
			if (!region.isActive)
			{
				region.isActive = true;
				region.StartEntityAI();
				region.TriggerEntitiesBorn();
			}
		}
	}

	public void OnEnterRegionAfterActiveAll()
	{
		foreach (LevelPlayer player in players)
		{
			player.region.OnEnterRegionAfterActiveAll(player);
		}
	}

	public int OnRequestEnterRegion(LevelPlayer player, int regionCid, int portalMcid)
	{
		if (player.entity.isOccupied)
		{
			LogicLog.LogImportantWarning("传送失败，玩家被占用。");
			return 10;
		}
		if (!player.isInMainPhasing)
		{
			LogicLog.LogImportantWarning($"OnRequestEnterRegion level = {player.level.cfgLevel.Id}, regionCid = {regionCid}, 传送失败，该玩家不在主位面");
			return 10;
		}
		if (!ValidateRegion(regionCid))
		{
			return 4;
		}
		int result = EnterRegionAndTeleport(player, regionCid, portalMcid, isEnterLevel: false);
		Save(LevelSaveReason.EnterRegion);
		return result;
	}

	public bool OnGmTeleport(LevelPlayer player, int regionCid, Vector3Logic position)
	{
		if (!isLocal)
		{
			LogicLog.LogError("仅本地关卡支持GM传送");
			return false;
		}
		LevelRegion region;
		if (regionCid <= 0)
		{
			region = player.region;
			regionCid = region.CfgRegionInstance.Id;
		}
		else
		{
			if (!ValidateRegion(regionCid))
			{
				LogicLog.LogError($"regionCid找不到，或不属于本关卡。regionCid：{regionCid}");
				return false;
			}
			region = GetRegion(regionCid);
		}
		if (region.terrain.FindNearestPoint(position, out var realEndPos))
		{
			InnerEnterRegionAndTeleport(player, regionCid, realEndPos, player.entity.dirUnnormalized, isEnterLevel: false, null);
			return true;
		}
		LogicLog.LogError($"指定位置{position}附近找不到合法网格点");
		return false;
	}

	public void Move(LevelPlayer player, Vector3Logic position)
	{
		if (isActive)
		{
			player.region.Move(player, position);
		}
	}

	public void SetLevelParam(int key, int value, ExecChangeValueType type)
	{
		int value2;
		if (key <= 0 || TableCenter.levelParam.Get(key) == null)
		{
			LogicLog.LogFatal($"关卡参数id不合法：{key}");
		}
		else if (type == ExecChangeValueType.Full)
		{
			levelParams.set_Item(key, value);
		}
		else if (levelParams.TryGetValue(key, out value2))
		{
			levelParams.set_Item(key, value2 + value);
		}
		else
		{
			levelParams.set_Item(key, value);
		}
	}

	public int GetLevelParam(int key)
	{
		if (levelParams.TryGetValue(key, out var value))
		{
			return value;
		}
		return 0;
	}

	public void OnPlayerLeave(LevelPlayer player)
	{
		try
		{
			player.OnLeaveLevel();
		}
		finally
		{
			if (m_Players.Remove(player) && player.session != null)
			{
				AllSessions.Remove(player.session);
			}
		}
	}

	public int HeroJump(LevelPlayer player, int entityId, float dirX, float dirZ)
	{
		Vector3Logic position = player.entity.position;
		int num = player.region.HeroJump(player, entityId, dirX, dirZ);
		if (num != 0)
		{
			player.region.NotifySyncMove(player, LevelMoveReason.JumpFail, LevelEntityType.Hero, player.entity, position, position, null, 1f, EntityMoveDirType.KeepVertical);
		}
		return num;
	}

	public int SwitchPhysicNavMode(LevelPlayer player, bool isPhysical, float x, float y, float z)
	{
		int num = player.region.SwitchPhysicNavMode(player, isPhysical, new Vector3Logic(x, y, z));
		if (num != 0)
		{
			LogicLog.LogError("切换寻路模式失败。ErrorCode：" + num);
		}
		return num;
	}

	public int OnTriggerInEntityState(LevelPlayer player, int entityId, int state)
	{
		return player.region.TriggerEntityState(player, entityId, state);
	}

	public void ChangeTime(int hour24)
	{
		customTimeHour = hour24;
	}

	public int OnRepoStoryDialogEnd(LevelPlayer player, List<int> selectionIndexes)
	{
		if (player.storyDialogCid == 0)
		{
			return 10;
		}
		int storyDialogCid = player.storyDialogCid;
		player.storyDialogCid = 0;
		LevelHeroEntity entity = player.entity;
		if (!entity.IsInOccupation(EntityOccupationStatus.Dialog))
		{
			return 0;
		}
		CfgStoryDialog cfgStoryDialog = TableCenter.storyDialog.Get(storyDialogCid);
		List<int> list = ListPool<int>.Get();
		list.Add(cfgStoryDialog.Id);
		LogicQuestModule.Instance.TargetListen(player.logicPlayer, QuestTargetType.CompleteStory, list);
		ListPool<int>.Put(list);
		LevelEntity levelEntity = entity.GetInteractingEntity(EntityOccupationStatus.Dialog) as LevelEntity;
		entity.ReleaseOccupation(EntityOccupationStatus.Dialog);
		levelEntity?.ReleaseOccupation(EntityOccupationStatus.Dialog);
		StoryConfig storyConfig = LogicHelper.GetTbCfgStory(cfgStoryDialog.Res);
		if (storyConfig.hasService)
		{
			List<int> list2 = ListPool<int>.Get();
			StoryNodeConfig storyNodeConfig = storyConfig.nodes.get_Item(0);
			int num = 0;
			int num2 = 0;
			while (!storyNodeConfig.customConfig.ContainsKey(EStoryNodeType.End))
			{
				int num3 = -1;
				if (storyNodeConfig.customConfig.TryGetValue(EStoryNodeType.Option, out var value))
				{
					List<StoryChooseConfig> choose = (value as StoryNode_Option).choose;
					int storyClientSelectElement = GetStoryClientSelectElement(selectionIndexes, num, choose, player, storyDialogCid);
					StoryChooseConfig storyChooseConfig = choose.get_Item(storyClientSelectElement);
					list2.AddRange(storyChooseConfig.service);
					num3 = storyChooseConfig.jumpID;
					num++;
				}
				else
				{
					num3 = storyNodeConfig.directJumpID;
				}
				storyNodeConfig = storyConfig.GetNode(num3);
				if (storyNodeConfig == null)
				{
					LogicLog.LogFatal($"根据jumpId {num3} 找不到下一个节点。（注意此时还没有到达剧情结束点。）");
					ListPool<int>.Put(list2);
					return 1;
				}
				num2++;
				if (num2 > 10000)
				{
					LogicLog.LogFatal($"dialog: {storyDialogCid} 堆栈溢出，疑似无限循环。");
					ListPool<int>.Put(list2);
					return 1;
				}
			}
			if (storyNodeConfig.customConfig.TryGetValue(EStoryNodeType.End, out var value2))
			{
				list2.AddRange((value2 as StoryNode_End).service);
			}
			if (list2.Count > 0)
			{
				LevelServiceModule.TriggerSystemServices(player.region, player, levelEntity, list2);
			}
			ListPool<int>.Put(list2);
		}
		if (cfgStoryDialog.LevelServices.Count > 0)
		{
			LevelServiceModule.TriggerSystemServices(player.region, player, levelEntity, cfgStoryDialog.LevelServices);
		}
		return 0;
	}

	private int GetStoryClientSelectElement(List<int> selectionIndexes, int optionNodeIndexOfCfg, List<StoryChooseConfig> optionsOfCfg, LevelPlayer player, int dialogCid)
	{
		if (selectionIndexes == null && selectionIndexes.Count == 0)
		{
			return 0;
		}
		if (optionNodeIndexOfCfg >= selectionIndexes.Count)
		{
			return 0;
		}
		int num = selectionIndexes.get_Item(optionNodeIndexOfCfg);
		if (num >= optionsOfCfg.Count)
		{
			return 0;
		}
		return num;
	}

	public bool IsInTimePauseMode()
	{
		if (m_Players.Count == 0)
		{
			return true;
		}
		if (m_Players.Count > 1)
		{
			return false;
		}
		LevelPlayer levelPlayer = leaderPlayer;
		if (levelPlayer.entity.IsInOccupation(EntityOccupationStatus.Dialog))
		{
			return true;
		}
		if (levelPlayer.entity.IsInOccupation(EntityOccupationStatus.Battle))
		{
			return true;
		}
		return false;
	}

	public List<LevelEntityMapPOD> GetMapEntities(LevelPlayer player, int regionCid, List<int> extraMcids)
	{
		List<LevelEntityMapPOD> list = new List<LevelEntityMapPOD>();
		LevelRegion region = GetRegion(regionCid);
		if (region == null)
		{
			LogicLog.LogError($"找不到region cid：{regionCid}");
			return null;
		}
		foreach (LevelEntity entity in region.entities)
		{
			if (!entity.isAvailable)
			{
				continue;
			}
			List<int> list2 = null;
			if (entity.GetDynamicParam(EntityDynamicParamType.QuestList) is EntityParamQuest entityParamQuest)
			{
				foreach (int offerQuest in entityParamQuest.offerQuests)
				{
					if (LogicQuestModule.Instance.IsAcceptable(player.logicPlayer, offerQuest, entity))
					{
						if (list2 == null)
						{
							list2 = new List<int>();
						}
						list2.Add(offerQuest);
					}
				}
			}
			if (entity.mapUIEntityCid != 0 || list2 != null || extraMcids.Contains(entity.entityConfig.id))
			{
				list.Add(entity.GenerateMapPOD(player, list2));
			}
		}
		return list;
	}

	public void OnBattleEnd(LevelPlayer player, BattleResultType battleResult, BattleEndData data)
	{
		player.region.EndBattle(player, battleResult, data);
	}

	public void OnLeaderChanged(long pid, long oldId, long leaderHeroId)
	{
		for (int i = 0; i < m_Regions.Count; i++)
		{
			LevelPlayer player = m_Regions.get_Item(i).GetPlayer(pid);
			if (player != null)
			{
				player.ChangeLeaderHero(leaderHeroId);
				break;
			}
		}
	}

	public bool OnConfirmItemSubmit(LevelPlayer player, List<long> itemIdList, out bool isPass)
	{
		return player.region.ConfirmItemSubmit(player, itemIdList, out isPass);
	}

	private int GetCurTimeHour()
	{
		if (customTimeHour != -1)
		{
			return customTimeHour;
		}
		CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(cfgLevel.Regions.get_Item(0));
		CfgScene cfgScene = TableCenter.scene.Get(cfgRegionInstance.SceneId);
		if (cfgScene.DefaultTime != -1)
		{
			return cfgScene.DefaultTime;
		}
		return leaderPlayer?.logicPlayer?.mainCityHour ?? (-1);
	}

	public bool CheckIsNight()
	{
		int num = curTimeHour;
		if (num >= 6)
		{
			return num > 18;
		}
		return true;
	}

	public void SyncDroppedEntity(LevelPlayer player, int mcid)
	{
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.AddDroppedEntityMCid
		};
		dataSyncEventPOD.intParams.Add(cfgLevel.Id);
		dataSyncEventPOD.intParams.Add(mcid);
		LogicDataSyncModule.Instance.Push(player.logicPlayer, dataSyncEventPOD);
		_droppedEntities.Add(mcid);
	}

	public bool IsDroppedEntity(int mcid)
	{
		return _droppedEntities.Contains(mcid);
	}

	public void Revive(LevelPlayer player)
	{
		if (player.isTeamWipe)
		{
			player.region.HandleEntityByPlayerRevive(player);
			player.Revive();
		}
	}

	public void TryPauseByClient(bool isPause)
	{
		if (m_Players.Count <= 1)
		{
			isClientPause = isPause;
		}
	}

	public override IPOD GeneratePOD()
	{
		return null;
	}

	public LevelSavePOD TakeUpgradedSave(long playerId)
	{
		if (!_activationCompleted || playerId != _hostPlayerId)
		{
			return null;
		}
		LevelSavePOD upgradedSave = _upgradedSave;
		_upgradedSave = null;
		return upgradedSave;
	}

	public LevelSavePOD GenerateSavePOD()
	{
		LevelSavePOD levelSavePOD = new LevelSavePOD();
		levelSavePOD.saveVersion = _saveVersion;
		levelSavePOD.idGenerator = _IdGenerator;
		levelSavePOD.randomSeed = random.seed;
		levelSavePOD.levelFrame = levelFrame;
		levelSavePOD.id = id;
		levelSavePOD.cid = cfgLevel.Id;
		levelSavePOD.hostPlayerId = _hostPlayerId;
		if (levelParams != null && levelParams.Count > 0)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> levelParam in levelParams)
			{
				if (TableCenter.levelParam.Get(levelParam.Key).RecordMode != PlayEventParamRecordMode.ResetOnLeaveLevel)
				{
					dictionary.set_Item(levelParam.Key, levelParam.Value);
				}
			}
			levelSavePOD.unsafe_levelParams = dictionary;
		}
		foreach (LevelPlayer player in m_Players)
		{
			levelSavePOD.playerSaves.set_Item(player.logicPlayer.id, player.GenerateSavePOD());
		}
		for (int i = 0; i < m_Regions.Count; i++)
		{
			LevelRegion levelRegion = m_Regions.get_Item(i);
			LevelRegionSavePOD levelRegionSavePOD = new LevelRegionSavePOD();
			levelRegionSavePOD.unsafe_modifiedEntities = new List<LevelEntityPOD>(levelRegion.CreateToSaveEntityPODs());
			levelRegionSavePOD.unsafe_effectCids = levelRegion.effectIds?.Clone();
			levelRegionSavePOD.customBgmCid = levelRegion.customBgmCid;
			levelRegionSavePOD.unsafe_customWeathers = levelRegion.customWeathers?.Clone();
			levelRegionSavePOD.customSceneId = levelRegion.customSceneId;
			levelSavePOD.regionSaves.set_Item(levelRegion.CfgRegionInstance.Id, levelRegionSavePOD);
		}
		levelSavePOD.timeHour = customTimeHour;
		return levelSavePOD;
	}

	public EnterLevelPOD GenEnterLevelPOD(long playerId, List<LevelEntityPOD> aoiEntityPODs)
	{
		EnterLevelPOD enterLevelPOD = new EnterLevelPOD();
		LevelPlayer player = GetPlayer(playerId);
		enterLevelPOD.id = id;
		enterLevelPOD.cid = cfgLevel.Id;
		enterLevelPOD.player = player.GeneratePOD() as LevelPlayerPOD;
		foreach (LevelPlayer player2 in player.region.players)
		{
			if (player2 != player)
			{
				enterLevelPOD.otherPlayers.Add(player2.GenOtherPlayerPOD());
			}
		}
		enterLevelPOD.region = player.region.GeneratePOD() as LevelRegionPOD;
		enterLevelPOD.region.unsafe_entities = aoiEntityPODs;
		enterLevelPOD.unsafe_levelParams = levelParams?.Clone();
		enterLevelPOD.timeHour = customTimeHour;
		return enterLevelPOD;
	}

	public override void OnReset()
	{
		_pendingDataSyncEvents.Clear();
		base.OnReset();
		foreach (LevelRegion region in m_Regions)
		{
			ClassPool.Put(region);
		}
		m_Regions.Clear();
		m_Regions = null;
		foreach (LevelPlayer player in m_Players)
		{
			ClassPool.Put(player);
		}
		m_Players.Clear();
		m_Players = null;
		_tempUpdatePlayerQueue.Clear();
		cfgLevel = null;
		isActive = false;
		delayServiceMgr.Dispose();
		delayServiceMgr = null;
		delayActionMgr.Dispose();
		delayActionMgr = null;
		_hostPlayerId = 0L;
		_allPlayerEntered = false;
		_oldIsInTimePauseMode = null;
		_IdGenerator = 0;
		id = 0L;
		isLocal = false;
		levelParams?.Clear();
		levelParams = null;
		levelFrame = 0;
		_drivingSaveFrame = 0;
		random = null;
		AllSessions.Clear();
		AllSessions = null;
		customTimeHour = -1;
		savePod4Init = null;
		_saveVersion = 0;
		_upgradedSave = null;
		_activationCompleted = false;
		ActivationFailed = false;
		isStart = false;
		createTime = 0L;
		_droppedEntities.Clear();
		_isSaveDirty = false;
		_saveReason = LevelSaveReason.None;
		isClientPause = false;
	}
}
