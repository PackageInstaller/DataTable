using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;
using NetProtocol.Server;

namespace IQIGame.Onigao.Logic;

public class SLevelLogicModule : Singleton<SLevelLogicModule>, SNetLevelLogic, INetServerModule
{
	private List<Level> _levels = new List<Level>();

	private Dictionary<long, Level> _levelMap = new Dictionary<long, Level>();

	private Dictionary<long, LevelPlayer> _levelPlayers = new Dictionary<long, LevelPlayer>();

	private Dictionary<ISession, LevelPlayer> _sessionPlayers = new Dictionary<ISession, LevelPlayer>();

	public int CreateLevelCount;

	private List<Level> errorLevels = new List<Level>();

	public static SNetLevelLogic NetCore => Singleton<SLevelLogicModule>.Instance;

	public CFSMModuleManager StateMachineManager { get; private set; }

	public BehaviacManager BehaviacManager { get; private set; }

	public int LevelCount => _levels.Count;

	public List<Level> AllLevels => _levels;

	public int uniqueLevelLogicFrame
	{
		get
		{
			if (_levels.Count == 0)
			{
				return -1;
			}
			return _levels.get_Item(0).levelFrame;
		}
	}

	private SLevelLogicModule()
	{
	}

	private void InitModuleManager()
	{
		if (StateMachineManager == null)
		{
			StateMachineManager = Singleton<CFStateMachineManager>.Instance.CreateManager(driveBySelf: true);
			StateMachineManager.SetInterval(3);
		}
		if (BehaviacManager == null)
		{
			BehaviacManager = Singleton<BehaviacGlobal>.Instance.CreateManager(0.1f);
		}
	}

	private void ShutdownModuleManager()
	{
		if (StateMachineManager != null)
		{
			Singleton<CFStateMachineManager>.Instance.ReleaseManager(StateMachineManager);
			StateMachineManager = null;
		}
		if (BehaviacManager != null)
		{
			Singleton<BehaviacGlobal>.Instance.ReleaseManager(BehaviacManager);
			BehaviacManager = null;
		}
	}

	public void LogicStart()
	{
		InitModuleManager();
		LogicDataSyncModule.Instance.Init();
	}

	public void LogicOnUpdate()
	{
		for (int num = _levels.Count - 1; num >= 0; num--)
		{
			try
			{
				if (_levels.get_Item(num).ActivationFailed)
				{
					errorLevels.Add(_levels.get_Item(num));
				}
				else
				{
					_levels.get_Item(num).LogicOnUpdate();
				}
			}
			catch (Exception e)
			{
				errorLevels.Add(_levels.get_Item(num));
				LogicLog.LogException(e);
			}
		}
		if (errorLevels.Count > 0)
		{
			try
			{
				for (int i = 0; i < errorLevels.Count; i++)
				{
					Level level = errorLevels.get_Item(i);
					if (level.players != null)
					{
						foreach (LevelPlayer item in new List<LevelPlayer>(level.players))
						{
							KickPlayerOut(item.id, shutdownIfNoPlayer: false);
						}
					}
					ShutdownLevel(level.id);
				}
			}
			finally
			{
				errorLevels.Clear();
			}
		}
		try
		{
			StateMachineManager.OnUpdate(LgLevelConst.deltaTime);
			BehaviacManager.OnUpdate(LgLevelConst.deltaTime);
		}
		catch (Exception e2)
		{
			LogicLog.LogException(e2);
		}
	}

	public void LogicStop()
	{
		ShutdownModuleManager();
		LogicDataSyncModule.Instance.Clear();
	}

	private void RemoveLevel(Level level)
	{
		_levelMap.Remove(level.id);
		_levels.Remove(level);
		if (level.players != null)
		{
			foreach (LevelPlayer player in level.players)
			{
				if (_levelPlayers.TryGetValue(player.id, out var value) && value == player)
				{
					_levelPlayers.Remove(player.id);
				}
				if (player.session != null && _sessionPlayers.TryGetValue(player.session, out value) && value == player)
				{
					_sessionPlayers.Remove(player.session);
				}
			}
		}
		ClassPool.Put(level);
	}

	public Level GetLevel(long id)
	{
		_levelMap.TryGetValue(id, out var value);
		return value;
	}

	public Level GetLocalLevel()
	{
		if (_levels.Count > 1)
		{
			throw new Exception("not local mode");
		}
		if (_levels.Count == 1)
		{
			Level level = _levels.get_Item(0);
			if (!level.isLocal)
			{
				throw new Exception("not local mode");
			}
			return level;
		}
		return null;
	}

	public Level EditorGetLevelByCid(int levelCid)
	{
		return null;
	}

	public LevelPlayer GetLevelPlayer(ISession session)
	{
		if (_sessionPlayers.TryGetValue(session, out var value))
		{
			return value;
		}
		return null;
	}

	public LogicPlayer GetPlayerData(long pid)
	{
		if (_levelPlayers.TryGetValue(pid, out var value))
		{
			return value.logicPlayer;
		}
		return null;
	}

	private void NotifyError(int code, string msg = "")
	{
		if (code != 0)
		{
			LogicLog.LogError($"Request Error, code: {code}, msg: {msg}");
		}
	}

	private bool ValidateLevel(CreateLevelPOD levelPOD)
	{
		if (TableCenter.level.Get(levelPOD.cid) == null)
		{
			LogicLog.LogFatal($"找不到关卡：{levelPOD.cid}");
			return false;
		}
		if (_levelMap.ContainsKey(levelPOD.id))
		{
			LogicLog.LogFatal($"重复创建关卡：{levelPOD.id}");
			return false;
		}
		foreach (long allPlayer in levelPOD.allPlayers)
		{
			if (_levelPlayers.ContainsKey(allPlayer))
			{
				LogicLog.LogFatal($"重复关卡玩家：{allPlayer}");
				return false;
			}
		}
		return true;
	}

	public bool CreateLevel(CreateLevelPOD levelPOD, LevelSavePOD levelSavePOD, long createTime)
	{
		try
		{
			if (!ValidateLevel(levelPOD))
			{
				return false;
			}
			LevelSavePOD levelSavePOD2 = LevelSaveUpgrader.Upgrade(levelPOD.cid, levelSavePOD);
			bool saveUpgraded = levelSavePOD2 != levelSavePOD;
			levelSavePOD = levelSavePOD2;
			int latestVersion = LevelSaveUpgrader.GetLatestVersion(levelPOD.cid);
			Level level = ClassPool.Get<Level>();
			level.createTime = createTime;
			level.Init(levelPOD, levelSavePOD, saveUpgraded, latestVersion);
			foreach (LevelPlayer player in level.players)
			{
				_levelPlayers.Add(player.id, player);
			}
			_levelMap.Add(level.id, level);
			_levels.Add(level);
			CreateLevelCount++;
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return false;
	}

	public bool ShutdownLevel(long levelId)
	{
		try
		{
			Level level = GetLevel(levelId);
			if (level == null)
			{
				return false;
			}
			if (level.HasPlayers())
			{
				LogicLog.LogFatal("Level KickPlayerOut is required");
			}
			RemoveLevel(level);
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return false;
	}

	public bool OnPlayerConnect(LogicPlayer logicPlayer, long levelId)
	{
		try
		{
			Level level = GetLevel(levelId);
			if (level == null)
			{
				LogicLog.LogFatal($"找不到关卡 {levelId}");
				return false;
			}
			LevelPlayer levelPlayer = level.InitPlayer(logicPlayer);
			if (levelPlayer == null)
			{
				LogicLog.LogFatal($"找不到玩家 {logicPlayer.id}");
				return false;
			}
			if (!level.EnterLevel(levelPlayer, logicPlayer.session))
			{
				LogicLog.LogFatal($"进入关卡失败, levelId = {levelId}, levelCid = {level.cfgLevel.Id}, player = {logicPlayer.id}");
				return false;
			}
			_sessionPlayers.Add(logicPlayer.session, levelPlayer);
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return false;
	}

	public bool KickPlayerOut(long pid, bool shutdownIfNoPlayer = true)
	{
		try
		{
			if (_levelPlayers.TryGetValue(pid, out var value))
			{
				if (value.logicPlayer == null)
				{
					Level level = value.level;
					level.players.Remove(value);
					if (shutdownIfNoPlayer && !level.HasPlayers())
					{
						RemoveLevel(level);
					}
					RemovePlayer(value);
				}
				else
				{
					try
					{
						value.level.Save(LevelSaveReason.KickOutPlayer, now: true);
					}
					catch (Exception e)
					{
						LogicLog.LogException(e);
					}
					LeaveLevel(value, 0, 0, 0, shutdownIfNoPlayer);
				}
				return true;
			}
		}
		catch (Exception e2)
		{
			LogicLog.LogException(e2);
		}
		return false;
	}

	public void LeaveLevel(LevelPlayer player, int outRegionCid, int outPortalMcid, int anotherLevelCid, bool shutdownIfNoPlayer = true)
	{
		ShutdownBattle(player);
		ISession session = player.session;
		long id = player.id;
		Level level = player.level;
		long id2 = level.id;
		try
		{
			level.OnPlayerLeave(player);
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		RemovePlayer(player);
		if (shutdownIfNoPlayer && !level.HasPlayers())
		{
			ShutdownLevel(level.id);
		}
		LogicHelper.OnPlayerLeaveLevel?.Invoke(id, id2);
		NetCore.SC_NotifyLeave(session, outRegionCid, outPortalMcid, anotherLevelCid);
	}

	private void RemovePlayer(LevelPlayer player)
	{
		_levelPlayers.Remove(player.id);
		if (player.session != null)
		{
			_sessionPlayers.Remove(player.session);
		}
		ClassPool.Put(player);
	}

	public void StartBattle(LevelPlayer player, CreateBattlePOD battlePOD, LogicPlayerPOD logicPlayerPOD)
	{
		if (player.battleId > 0 && player.battleId != battlePOD.id)
		{
			LogicLog.LogError($"上一场战斗未关闭，先关闭：pid = {player.id}, oldBattleId = {player.battleId}, newBattleId = {battlePOD.id}");
			ShutdownBattle(player);
		}
		player.battleId = battlePOD.id;
		Singleton<CBattleLogicModule>.Instance.InitLocalBattle(battlePOD, logicPlayerPOD, OnBattleEnd);
	}

	private void OnBattleEnd(BattleEndData data)
	{
		if (_levelPlayers.TryGetValue(data.hostPlayerId, out var value))
		{
			ShutdownBattle(value);
			BattleSettlementPOD battleSettlementPOD = new BattleSettlementPOD();
			battleSettlementPOD.battleType = BattleType.Level;
			battleSettlementPOD.resultType = SuccessTeamToBattleResult((BattleTeamId)data.successTeam);
			battleSettlementPOD.statisticsPOD = data.GenStatisticPOD(data.hostPlayerId);
			battleSettlementPOD.levelSettlementPOD = new BattleLevelSettlementPOD();
			NetCore.SC_NotifyBattleSettlement(value.session, battleSettlementPOD);
			DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
			{
				type = DataSyncType.BattleEnd
			};
			dataSyncEventPOD.intParams.Add((int)battleSettlementPOD.resultType);
			LogicDataSyncModule.Instance.Push(value.logicPlayer, dataSyncEventPOD);
			value.level.OnBattleEnd(value, battleSettlementPOD.resultType, data);
			value.CheckTeamHP();
		}
	}

	private BattleResultType SuccessTeamToBattleResult(BattleTeamId successTeam)
	{
		return successTeam switch
		{
			BattleTeamId.Red => BattleResultType.Success, 
			BattleTeamId.Blue => BattleResultType.Failed, 
			_ => BattleResultType.Draw, 
		};
	}

	private void ShutdownBattle(LevelPlayer player)
	{
		long battleId = player.battleId;
		if (battleId > 0)
		{
			player.battleId = 0L;
			Singleton<SBattleLogicModule>.Instance.KickPlayerOut(player.id);
			Singleton<SBattleLogicModule>.Instance.ShutdownBattle(battleId);
		}
	}

	SNetLevelLogic.EnterRegionResult SNetLevelLogic.CS_EnterRegion(ISession session, int regionCid, int portalMcid)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_EnterRegionResult(2, 0, 0);
		}
		int code = levelPlayer.level.OnRequestEnterRegion(levelPlayer, regionCid, portalMcid);
		return NetCore.SC_EnterRegionResult(code, regionCid, portalMcid);
	}

	bool SNetLevelLogic.CS_GmTeleport(ISession session, int regionCid, float x, float y, float z)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		return levelPlayer.level.OnGmTeleport(levelPlayer, regionCid, LgLevelConvertUtil.UnityXYZToLogicVector(x, y, z));
	}

	bool SNetLevelLogic.CS_Move(ISession session, float x, float y, float z)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		levelPlayer.level.Move(levelPlayer, new Vector3Logic(x, y, z));
		return true;
	}

	SNetLevelLogic.ReadyToStartResult SNetLevelLogic.CS_ReadyToStart(ISession session)
	{
		LevelPlayer player = GetLevelPlayer(session);
		if (player == null)
		{
			return NetCore.SC_ReadyToStartResult(2);
		}
		if (player.level != null && player.level.isActive)
		{
			return NetCore.SC_ReadyToStartResult(6);
		}
		return NetCore.SC_ReadyToStartResult(0).SetDelayCall(() =>
		{
			if (player.level.players.Count <= 1 || !player.isReadyToStart)
			{
				Level level = player.level;
				bool flag = !player.isReadyToStart;
				player.isReadyToStart = true;
				if (flag)
				{
					LogicHelper.OnPlayerEnterLevel?.Invoke(player.id, level.id);
				}
				level.FinishActivation();
			}
		});
	}

	SNetLevelLogic.InteractResult SNetLevelLogic.CS_Interact(ISession session, int entityId, int delayMilliseconds)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return NetCore.SC_InteractResult(2, anyExecDone: false);
		}
		bool anyExecDone = levelPlayer.region.InteractWithEntity(levelPlayer, entityId, delayMilliseconds);
		return NetCore.SC_InteractResult(0, anyExecDone);
	}

	SNetLevelLogic.LeaveResult SNetLevelLogic.CS_Leave(ISession session, int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		LevelPlayer player = GetLevelPlayer(session);
		if (player == null)
		{
			return NetCore.SC_LeaveResult(2);
		}
		if (!player.CanManuallyLeaveLevel())
		{
			return NetCore.SC_LeaveResult(10);
		}
		if (player.level.Save(LevelSaveReason.PlayerRequestLeaveLevel, now: true))
		{
			return NetCore.SC_LeaveResult(0).SetDelayCall(() =>
			{
				LeaveLevel(player, outRegionCid, outPortalMcid, anotherLevelCid);
			});
		}
		return NetCore.SC_LeaveResult(10);
	}

	SNetLevelLogic.JumpResult SNetLevelLogic.CS_Jump(ISession session, int entityId, float dirX, float dirZ)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_JumpResult(2);
		}
		int code = levelPlayer.level.HeroJump(levelPlayer, entityId, dirX, dirZ);
		Vector3Logic position = levelPlayer.entity.position;
		return NetCore.SC_JumpResult(code, position.x, position.y, position.z);
	}

	bool SNetLevelLogic.CS_SwitchPhysicNavMode(ISession session, bool isPhysical, float x, float y, float z)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		return levelPlayer.level.SwitchPhysicNavMode(levelPlayer, isPhysical, x, y, z) == 0;
	}

	bool SNetLevelLogic.CS_TriggerInEntityState(ISession session, int entityId, int state)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		return levelPlayer.level.OnTriggerInEntityState(levelPlayer, entityId, state) == 0;
	}

	SNetLevelLogic.RepoStoryDialogSelectionResult SNetLevelLogic.CS_RepoStoryDialogSelection(ISession session, List<int> selectionIndexes)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_RepoStoryDialogSelectionResult(2);
		}
		int code = levelPlayer.level.OnRepoStoryDialogEnd(levelPlayer, selectionIndexes);
		return NetCore.SC_RepoStoryDialogSelectionResult(code);
	}

	SNetLevelLogic.GetMapEntitiesResult SNetLevelLogic.CS_GetMapEntities(ISession session, int regionCid, List<int> extraMcids)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_GetMapEntitiesResult(2, null);
		}
		return NetCore.SC_GetMapEntitiesResult(0, levelPlayer.level.GetMapEntities(levelPlayer, regionCid, extraMcids));
	}

	SNetLevelLogic.ConfirmItemSubmitResult SNetLevelLogic.CS_ConfirmItemSubmit(ISession session, List<long> itemIdList)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_ConfirmItemSubmitResult(2);
		}
		bool flag = levelPlayer.level.OnConfirmItemSubmit(levelPlayer, itemIdList, out var isPass);
		return NetCore.SC_ConfirmItemSubmitResult((!flag) ? 10 : 0, isPass);
	}

	SNetLevelLogic.AcceptQuestResult SNetLevelLogic.CS_AcceptQuest(ISession session, int entityId, int questCid)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_AcceptQuestResult(2);
		}
		LevelEntity entityById = levelPlayer.region.GetEntityById(entityId);
		if (entityById == null)
		{
			return NetCore.SC_AcceptQuestResult(5);
		}
		if (!entityById.entityConfig.paramMap.TryGetValue(EntityDynamicParamType.QuestList, out var value))
		{
			return NetCore.SC_AcceptQuestResult(13);
		}
		bool flag = false;
		foreach (int offerQuest in (value as EntityParamQuest).offerQuests)
		{
			if (offerQuest == questCid)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return NetCore.SC_AcceptQuestResult(13);
		}
		if (!LogicQuestModule.Instance.IsAcceptable(levelPlayer.logicPlayer, questCid, entityById))
		{
			return NetCore.SC_AcceptQuestResult(13);
		}
		bool flag2 = LogicQuestModule.Instance.AcceptQuest(levelPlayer.logicPlayer, questCid);
		return NetCore.SC_AcceptQuestResult((!flag2) ? 13 : 0);
	}

	SNetLevelLogic.RequestReviveResult SNetLevelLogic.CS_RequestRevive(ISession session)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_RequestReviveResult(2);
		}
		levelPlayer.level.Revive(levelPlayer);
		return NetCore.SC_RequestReviveResult(0);
	}

	SNetLevelLogic.MarkTrackingEntityResult SNetLevelLogic.CS_MarkTrackingEntity(ISession session, int entityId)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return NetCore.SC_MarkTrackingEntityResult(2);
		}
		int code = levelPlayer.region.ChangeManualTrackingEntity(levelPlayer, entityId);
		return NetCore.SC_MarkTrackingEntityResult(code);
	}

	bool SNetLevelLogic.CS_PushEntityArrive(ISession session, int entityId, int x, int y, int z)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		return levelPlayer.region.EndPushEntity(levelPlayer, entityId, x, y, z);
	}

	SNetLevelLogic.SwitchPhasingResult SNetLevelLogic.CS_SwitchPhasing(ISession session, GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return NetCore.SC_SwitchPhasingResult(2);
		}
		if (!levelPlayer.region.SwitchPhasing(levelPlayer, phasing, new Vector3Logic(mainPhasingPosX, mainPhasingPosY, mainPhasingPosZ), rotationY))
		{
			return NetCore.SC_SwitchPhasingResult(10);
		}
		return NetCore.SC_SwitchPhasingResult(0);
	}

	bool SNetLevelLogic.CS_SwitchPhasingNoAwait(ISession session, GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return true;
		}
		levelPlayer.region.SwitchPhasing(levelPlayer, phasing, new Vector3Logic(mainPhasingPosX, mainPhasingPosY, mainPhasingPosZ), rotationY);
		return true;
	}

	bool SNetLevelLogic.CS_TryPauseLevelOnSingleMode(ISession session, bool isPause)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			return true;
		}
		if (levelPlayer.level == null)
		{
			return true;
		}
		levelPlayer.level.TryPauseByClient(isPause);
		return true;
	}

	bool SNetLevelLogic.CS_RepoGuideBattleEnd(ISession session, int successTeam)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		BattleResultType battleResult = SuccessTeamToBattleResult((BattleTeamId)successTeam);
		levelPlayer.region.EndGuideBattle(levelPlayer, battleResult);
		return true;
	}

	bool SNetLevelLogic.CS_GmSetLevelParam(ISession session, int key, int value, int type)
	{
		LevelPlayer levelPlayer = GetLevelPlayer(session);
		if (levelPlayer == null)
		{
			NotifyError(2, "player is not found.");
			return false;
		}
		if (!levelPlayer.level.isLocal)
		{
			LogicLog.LogError("仅本地关卡支持GM设值关卡参数");
			NotifyError(15, "player is not found.");
			return false;
		}
		levelPlayer.level.SetLevelParam(key, value, (ExecChangeValueType)type);
		return true;
	}
}
