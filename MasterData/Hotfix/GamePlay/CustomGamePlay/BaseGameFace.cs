#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class BaseGameFace
{
	protected World _world;

	protected GameStateComponent _gameStateComp;

	protected AntiCheatParamLocalComponent _AntiCheatParamLocalComponent;

	protected GameFaceDataComponent _gameFaceDataComp;

	protected MatchPhaseBaseComponent _matchPhaseComp;

	private bool mIsOnInited;

	public DSLaunchData LaunchData;

	protected SystemGroup _shareSystemGroup = new SystemGroup();

	protected Dictionary<EGameMatchPhase, SystemGroup> _matchPhaseSystemGroups = new Dictionary<EGameMatchPhase, SystemGroup>();

	public GameModeCommon _gameModeCommon { get; protected set; }

	public bool IsOnInited
	{
		get
		{
			return mIsOnInited;
		}
		set
		{
			Log.Warning($"[BaseGameFace]:IsOnInited cur is {mIsOnInited},set new :{value}");
			mIsOnInited = value;
		}
	}

	public SystemGroup MatchPhaseShareGroup => _shareSystemGroup;

	public Dictionary<EGameMatchPhase, SystemGroup> MatchPhaseSystemGroup => _matchPhaseSystemGroups;

	public BaseGameFace(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
	{
		_world = world;
		_shareSystemGroup.SetWorld(world);
		_matchPhaseComp = world.GetSingletonComponent<MatchPhaseBaseComponent>();
		Initialize(world, isReinit: false, faceParams);
	}

	public virtual void OnShutdown()
	{
		foreach (KeyValuePair<EGameMatchPhase, SystemGroup> matchPhaseSystemGroup in _matchPhaseSystemGroups)
		{
			matchPhaseSystemGroup.Value.TearDown();
		}
		foreach (KeyValuePair<EGameMatchPhase, SystemGroup> matchPhaseSystemGroup2 in _matchPhaseSystemGroups)
		{
			matchPhaseSystemGroup2.Value.Cleanup();
		}
	}

	private void Initialize(World world, bool isReinit, GameFaceParams faceParams)
	{
		Log.Publish($"[LevelProcess][POI]BaseGameFace Initialize isReinit {isReinit}");
		InitializeImpl(world, isReinit, faceParams);
		OnInitialize();
		InitMatchPhaseSystems(world, _gameStateComp.GameMode);
		IsOnInited = true;
		AfterInitialize(firstInit: true);
	}

	public void ReInitialize(World world, GameFaceParams faceParams)
	{
		Log.Publish("[LevelProcess][POI]BaseGameFace ReInitialize");
		InitializeImpl(world, isReinit: true, faceParams);
		OnReInitialize();
		_gameFaceDataComp.ClearOnReInitialize();
		if (world.GetSingletonEntity().HasTag(12))
		{
			world.GetSingletonEntity().RemoveTag(12);
		}
		IsOnInited = true;
		AfterInitialize(firstInit: false);
	}

	public void ReInitializeByRound(World world, GameFaceParams faceParams)
	{
	}

	public virtual void AfterInitialize(bool firstInit)
	{
		_gameFaceDataComp.AiTickStop = false;
	}

	public void ResetBeforeInit(World world, uint oldIDMS, uint extendSceneID)
	{
		Log.Publish($"[LevelProcess][POI]BaseGameFace ResetBeforeInit oldIDMS : 【{oldIDMS}】 extendSceneID : 【{extendSceneID}】");
		RemoveAllListener();
		IsOnInited = false;
		LaunchData = null;
		_gameFaceDataComp.willSetNextLevelState = LevelState.Reset;
		if (world.GetSingletonEntity().HasTag(11))
		{
			world.GetSingletonEntity().RemoveTag(11);
		}
	}

	private void InitializeImpl(World world, bool isReinit, GameFaceParams faceParam)
	{
		if (!IsOnInited && faceParam.battleMapID != 0)
		{
			_world = world;
			world.GetSingletonComponent<GameFaceComponent>().GameFace = this;
			_gameFaceDataComp = world.GetSingletonComponent<GameFaceDataComponent>();
			if (world.IsRunningDedicatedServer() || world.IsStandalone)
			{
				InitGameFaceDataByDS(faceParam, isReinit);
			}
			if (world.IsRunningClient())
			{
				ClientReadFromDSNetComponentData();
			}
			Initialize_GameData(world, faceParam.battleMapID, faceParam.extendModeID);
			InitAllListener(world);
		}
	}

	public void InitGameFaceDataByDS(GameFaceParams faceParam, bool isReinit)
	{
		_gameFaceDataComp.Net_BattleMapID = faceParam.battleMapID;
		_gameFaceDataComp.Net_SceneId = LevelUtils.CalcSceneId(faceParam.battleMapID);
		_gameFaceDataComp.Net_ModeId = LevelUtils.CalcModeId(faceParam.battleMapID);
		_gameFaceDataComp.Net_ExtendModeID = faceParam.extendModeID;
		if (!isReinit)
		{
			_gameFaceDataComp.Net_MapGroupID = faceParam.mapGroupID;
			_gameFaceDataComp.Net_PVETowerFloorID = faceParam.towerFloorID;
			_gameFaceDataComp.Net_PVEMemberCount = faceParam.memberCount;
		}
		_world.IsKeyFrame = true;
		Log.Publish($"[GameFace]:SetDSNetComponentData:battle:{_gameFaceDataComp.Net_BattleMapID},{faceParam.ToString()}");
	}

	public void ClientReadFromDSNetComponentData()
	{
		if (_gameFaceDataComp.Net_BattleMapID != 0)
		{
			Log.Publish($"[GameFace]:ReadFromDSNetComponentData:battleMapID:{_gameFaceDataComp.Net_BattleMapID},extendModeID:{_gameFaceDataComp.Net_ExtendModeID},mapGroupID:{_gameFaceDataComp.Net_MapGroupID}");
		}
		else
		{
			Log.Warning($"[GameFace]:ReadFromDSNetComponentData:New 0,battle now is:{_gameFaceDataComp.Net_BattleMapID},extendModeID:{_gameFaceDataComp.Net_ExtendModeID},mapGroupID:{_gameFaceDataComp.Net_MapGroupID} Error,Keep Old");
		}
	}

	private void Initialize_GameData(World world, uint battleMapID, uint extendModeID)
	{
		int num = LevelUtils.CalcSceneId(battleMapID);
		int num2 = LevelUtils.CalcModeId(battleMapID);
		_gameFaceDataComp.Tmp_SceneAndModeId = battleMapID;
		_gameFaceDataComp.Tmp_SceneId = num;
		_gameFaceDataComp.Tmp_ModeId = num2;
		_gameFaceDataComp.Tmp_ExtendId = extendModeID;
		_gameStateComp = world.GetSingletonComponent<GameStateComponent>();
		_gameStateComp.GameMode = LevelUtils.CalcGameMode(num2);
		_gameStateComp.MapID = (uint)num;
		bool createNew = world.IsRunningDedicatedServer();
		_AntiCheatParamLocalComponent = world.GetSingletonComponent<AntiCheatParamLocalComponent>(createNew);
		_gameModeCommon = new GameModeCommon(world);
		if (GameConfigManager.InitWorldConfigs(world))
		{
			InitDynamicData(world);
			OnInitialize_GameData(world);
		}
	}

	protected void InitDynamicData(World _world)
	{
		LevelUtils.InitAllLevelModule(_world);
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnReInitialize()
	{
	}

	public virtual void OnInitialize_GameData(World world)
	{
	}

	public void InitDSLaunchDataTest(List<TestRoleData> roleList, uint groupID, bool matchGroupEnabled = true, bool isOBMode = false, string _playerName = null, int _nameplateId = 0, bool _afkCheck = false)
	{
		LaunchData = new DSLaunchData(isOBMode, roleList, groupID, matchGroupEnabled, _playerName, _nameplateId);
		LaunchData.AFKCheck = _afkCheck;
		_gameFaceDataComp.mGameFace = this;
		_gameFaceDataComp.DSLaunchData = LaunchData;
	}

	public void InitDSLaunchData()
	{
		LaunchData = new DSLaunchData();
		_gameFaceDataComp.mGameFace = this;
		_gameFaceDataComp.DSLaunchData = LaunchData;
	}

	public void InitDSLevelData()
	{
		LevelUtils.ChangeLevelState(_world, LevelState.Inited);
	}

	private void InitAllListener(World world)
	{
		Log.Publish("[LevelProcess][POI]BaseGameFace InitAllListener ");
		_gameFaceDataComp = world.GetSingletonComponent<GameFaceDataComponent>();
		if (world.IsRunningClient())
		{
			InitListener_Client();
		}
		if (world.IsRunningDedicatedServer() || world.IsRunningSimlateDedicatedServer())
		{
			InitListener_Server();
		}
		InitCommonRepListener(world);
	}

	public virtual void InitListener_Client()
	{
		_gameFaceDataComp.OnRep_CurLevelState.AddOnRepListener(OnClientCurLevelStateChanged);
		_gameFaceDataComp.OnRep_Net_BattleMapID.AddOnRepListener(OnClientBattleMapIDChanged);
	}

	public virtual void InitListener_Server()
	{
		_gameFaceDataComp.OnRep_CurLevelState.AddOnRepListener(OnServerCurLevelStateChanged);
		_gameFaceDataComp.OnRep_Net_BattleMapID.AddOnRepListener(OnServerBattleMapIDChanged);
		_world?.GetService<IMessageSystem>("MessageService")?.AddListenerCB<LevelState>(6001u, Server_Flow_Level_TriggerChangeLevelStateHandler);
		_world?.GetService<IMessageSystem>("MessageService")?.AddListenerCB<int, bool, string, ETeam>(6101u, OnMessage_FlowTipsCommonIndexChanged);
	}

	public virtual void RemoveListener_Client()
	{
		_gameFaceDataComp.OnRep_CurLevelState.RemoveOnRepListener(OnClientCurLevelStateChanged);
		_gameFaceDataComp.OnRep_Net_BattleMapID.RemoveOnRepListener(OnClientBattleMapIDChanged);
	}

	public virtual void RemoveListener_Server()
	{
		_gameFaceDataComp.OnRep_CurLevelState.RemoveOnRepListener(OnServerCurLevelStateChanged);
		_gameFaceDataComp.OnRep_Net_BattleMapID.RemoveOnRepListener(OnServerBattleMapIDChanged);
		_world?.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<LevelState>(6001u, Server_Flow_Level_TriggerChangeLevelStateHandler);
		_world?.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<int, bool, string, ETeam>(6101u, OnMessage_FlowTipsCommonIndexChanged);
	}

	private void RemoveAllListener()
	{
		Log.Publish("[LevelProcess][POI]BaseGameFace RemoveAllListener ");
		_gameFaceDataComp = _world.GetSingletonComponent<GameFaceDataComponent>();
		if (_world.IsRunningClient())
		{
			RemoveListener_Client();
			Log.Publish("TPSGame_Client RemoveListener_Client");
		}
		if (_world.IsRunningDedicatedServer() || _world.IsRunningSimlateDedicatedServer())
		{
			RemoveListener_Server();
			Log.Publish("TPSGame_Client RemoveListener_Server");
		}
		RemoveCommonRepListener(_world);
	}

	public virtual void InitCommonRepListener(World world)
	{
	}

	public virtual void RemoveCommonRepListener(World world)
	{
	}

	private void Server_Flow_Level_TriggerChangeLevelStateHandler(LevelState state)
	{
		if (state != LevelState.None)
		{
			if (_gameFaceDataComp.willSetNextLevelState != state)
			{
				ServerRealSwitchLevelState(state);
				_gameFaceDataComp.willSetNextLevelState = state;
				Log.Publish($"[LevelState]:Server_Flow_Level_TriggerChangeLevelStateHandler to New State :{state}");
			}
			else
			{
				Log.Error($"[LevelState]:Server_Flow_Level_TriggerChangeLevelStateHandler to Same State :{state}");
			}
		}
		else
		{
			Log.Error("[LevelState]:Server_Flow_Level_TriggerChangeLevelStateHandler to State.None");
		}
	}

	private void OnMessage_FlowTipsCommonIndexChanged(int tipIndex, bool isTipBreak, string tipsParam, ETeam teamId)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<BroadcastNotifyReliable>.Index) is BroadcastNotifyReliable broadcastNotifyReliable)
		{
			broadcastNotifyReliable.TipsID = tipIndex;
			broadcastNotifyReliable.BreakState = isTipBreak;
			broadcastNotifyReliable.TipsParam = tipsParam;
			broadcastNotifyReliable.TeamId = teamId;
			ReliableEventUtil.ServerSendReliableEvent(_world, broadcastNotifyReliable);
		}
	}

	public virtual void ServerRealSwitchLevelState(LevelState newState)
	{
	}

	private void OnServerCurLevelIndexChanged(uint oldvalue, uint newvalue)
	{
	}

	private void OnServerBattleMapIDChanged(uint oldvalue, uint newvalue)
	{
	}

	private void OnServerCurLevelStateChanged(LevelState oldvalue, LevelState newvalue)
	{
	}

	private void OnClientCurLevelIndexChanged(uint oldvalue, uint newvalue)
	{
	}

	private void OnClientBattleMapIDChanged(uint oldvalue, uint battleMapID)
	{
		Log.Publish($"[LevelProcess][POI]BaseGameFace OnClientBattleMapIDChanged 【{oldvalue}】 ===> 【{battleMapID}】");
		if (!IsOnInited && battleMapID != 0)
		{
			OnClientBattleMapIDChanged(battleMapID);
		}
		else
		{
			Log.Warning($"[NetConfigs][Changed]:ClientBattleMapID old:{oldvalue},new :{battleMapID} Miss");
		}
	}

	public virtual void OnClientBattleMapIDChanged(uint battleMapID)
	{
		Initialize(_world, isReinit: false, new GameFaceParams
		{
			battleMapID = battleMapID
		});
	}

	private void OnClientCurLevelStateChanged(LevelState oldvalue, LevelState newvalue)
	{
		_world?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(6002u, oldvalue, newvalue);
	}

	private void InitMatchPhaseSystems(World world, EGameMode gameMode)
	{
		RegisterMatchPhaseSystems(gameMode);
		_shareSystemGroup.Initialize();
		foreach (KeyValuePair<EGameMatchPhase, SystemGroup> matchPhaseSystemGroup in _matchPhaseSystemGroups)
		{
			matchPhaseSystemGroup.Value.SetWorld(world);
			matchPhaseSystemGroup.Value.Initialize();
		}
	}

	public void PostExecute()
	{
		PostExecuteMatchPhase(_matchPhaseComp.CurrentMatchPhase);
		OnPostExecute();
	}

	protected virtual void OnPostExecute()
	{
	}

	public void PreExecute()
	{
		CheckSwitchMatchPhase();
		PreExecuteMatchPhase(_matchPhaseComp.CurrentMatchPhase);
		OnPreExecute();
	}

	protected virtual void OnPreExecute()
	{
	}

	public void MonoUpdate(float deltaTime)
	{
		OnMonoUpdate(deltaTime);
	}

	protected virtual void OnMonoUpdate(float deltaTime)
	{
		MonoUpdateMatchPhase(_matchPhaseComp.CurrentMatchPhase, deltaTime);
	}

	public void Execute()
	{
		OnExecute();
	}

	protected virtual void OnExecute()
	{
		if (IsOnInited)
		{
			ExecuteMatchPhase(_matchPhaseComp.CurrentMatchPhase);
		}
	}

	protected void ExecuteMatchPhase(EGameMatchPhase phase)
	{
		if (IsOnInited)
		{
			_shareSystemGroup.Execute();
			if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
			{
				value.Execute();
			}
		}
	}

	private void MonoUpdateMatchPhase(EGameMatchPhase phase, float deltaTime)
	{
		_shareSystemGroup.MonoUpdate(deltaTime);
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.MonoUpdate(deltaTime);
		}
	}

	protected void PreExecuteMatchPhase(EGameMatchPhase phase)
	{
		_shareSystemGroup.PreExecute();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.PreExecute();
		}
	}

	protected void PostExecuteMatchPhase(EGameMatchPhase phase)
	{
		_shareSystemGroup.PostExecute();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.PostExecute();
		}
	}

	protected void EnterMatchPhase(EGameMatchPhase phase)
	{
		_world.GetSingletonComponent<GameStateComponent>().EnterMatchPhaseFrameHistory[phase] = _world.CommandFrame;
		_world.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
		_shareSystemGroup.EnterState();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.DeactivateReactiveSystems();
			value.ActivateReactiveSystems();
			value.EnterState();
		}
	}

	protected void LeaveMatchPhase(EGameMatchPhase phase)
	{
		_shareSystemGroup.LeaveState();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.DeactivateReactiveSystems();
			value.LeaveState();
		}
	}

	private void ClearMatchPhaseSystems(World world)
	{
		Log.Publish("[LevelProcess][MatchPhaseProcess]BaseGameFace.MatchPhaseSystem ClearMatchPhaseSystems Start");
		_matchPhaseSystemGroups?.Clear();
		_shareSystemGroup?.Cleanup();
	}

	public virtual void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		Log.Publish($"[LevelProcess][MatchPhaseProcess]BaseGameFace.MatchPhaseSystem OnMatchPhaseChanged 【{(EGameMatchPhaseExtend)oldValue}】 ===> 【{(EGameMatchPhaseExtend)newValue}】");
		if (_world.IsRunningClient())
		{
			LeaveMatchPhase(oldValue);
			EnterMatchPhase(newValue);
			if (newValue == EGameMatchPhase.kMatchPhaseGameOver)
			{
				_world.GetService<IMessageSystem>("MessageService").DoBroadCast(9998u);
			}
			return;
		}
		_world.IsKeyFrame = true;
		if (ReliableMsgManager.Alloc(ReliableEventIndex<S2CMatchPhaseChangeReliableMsg>.Index) is S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg)
		{
			s2CMatchPhaseChangeReliableMsg.RequestFrame = _world.CommandFrame;
			s2CMatchPhaseChangeReliableMsg.OldMatchPhase = oldValue;
			s2CMatchPhaseChangeReliableMsg.NewMatchPhase = newValue;
			ReliableEventUtil.ServerSendReliableEvent(_world, s2CMatchPhaseChangeReliableMsg);
		}
		Log.Publish($"[LevelProcess][MatchPhaseProcess]BaseGameFace.MatchPhaseSystem Send MathPhaseChangeReliable 【{(EGameMatchPhaseExtend)oldValue}】 ===> 【{(EGameMatchPhaseExtend)newValue}】 Frame : 【{_world.CommandFrame}】");
	}

	public virtual void SetMatchPhase(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		Log.Publish($"[BaseGameFace]:SetMatchPhase 【{(EGameMatchPhaseExtend)oldValue}】 ===> 【{(EGameMatchPhaseExtend)newValue}】");
		if (_world.IsRunningDedicatedServer())
		{
			if (oldValue != newValue && newValue == EGameMatchPhase.kMatchPhaseGameOver)
			{
				Server_OnGameOverStateSwitched();
			}
			_matchPhaseComp.PendingMatchPhase = newValue;
		}
	}

	public virtual void Server_OnGameOverStateSwitched()
	{
		Log.Publish("[BaseGameFace]:Server SetMatchPhase GameOver");
	}

	protected void CheckSwitchMatchPhase()
	{
		if (_matchPhaseSystemGroups.Count == 0)
		{
			return;
		}
		if (_matchPhaseComp.CurrentMatchPhase == EGameMatchPhase.kMatchPhaseGameOver && _matchPhaseComp.PendingMatchPhase != EGameMatchPhase.kMatchPhaseGameOver && _matchPhaseComp.PendingMatchPhase == EGameMatchPhase.kInvaidMathPhase)
		{
			GameStateComponent singletonComponent = _world.GetSingletonComponent<GameStateComponent>();
			if (!singletonComponent.IsGameOver)
			{
				singletonComponent.IsGameOver = true;
				_matchPhaseComp.PendingMatchPhase = EGameMatchPhase.kMatchPhaseGameOver;
				_matchPhaseComp.CurrentMatchPhase = EGameMatchPhase.kMatchPhaseGameOver;
				EnterMatchPhase(EGameMatchPhase.kMatchPhaseGameOver);
				return;
			}
		}
		if (_matchPhaseComp.PendingMatchPhase != EGameMatchPhase.kInvaidMathPhase && _matchPhaseComp.PendingMatchPhase != _matchPhaseComp.CurrentMatchPhase && _matchPhaseComp.CurrentMatchPhase != EGameMatchPhase.kMatchPhaseGameOver)
		{
			EGameMatchPhase currentMatchPhase = _matchPhaseComp.CurrentMatchPhase;
			LeaveMatchPhase(_matchPhaseComp.CurrentMatchPhase);
			if (_matchPhaseComp.PendingMatchPhase == EGameMatchPhase.kMatchPhaseGameOver)
			{
				_world.GetSingletonComponent<GameStateComponent>().IsGameOver = true;
			}
			EGameMatchPhase pendingMatchPhase = _matchPhaseComp.PendingMatchPhase;
			_matchPhaseComp.LastMatchPhase = _matchPhaseComp.CurrentMatchPhase;
			_matchPhaseComp.CurrentMatchPhase = pendingMatchPhase;
			_world.GetService<IMessageSystem>("MessageService").DoBroadCast(9997u, pendingMatchPhase, _matchPhaseComp.CurrentMatchPhase);
			_matchPhaseComp.EnterMatchPhaseFrame = _world.CommandFrame;
			_matchPhaseComp.LeaveMatchPhaseFrame = _gameModeCommon.GetNextPhaseFrame(pendingMatchPhase);
			_matchPhaseComp.PendingMatchPhase = EGameMatchPhase.kInvaidMathPhase;
			EnterMatchPhase(_matchPhaseComp.CurrentMatchPhase);
			if (_world.IsRunningDedicatedServer())
			{
				OnMatchPhaseChanged(currentMatchPhase, pendingMatchPhase);
			}
		}
	}

	private void RegisterMatchPhaseSystems(EGameMode gameMode)
	{
		if (_world.IsRunningClient())
		{
			OnRegisterClientShareSystemsCommon(gameMode);
		}
		else
		{
			OnRegisterServerShareSystemsCommon(gameMode);
		}
		OnRegisterMatchPhaseSystems(gameMode);
	}

	protected virtual void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		Log.Publish("[LevelProcess][MatchPhaseProcess]BaseGameFace.MatchPhaseSystem Base.OnRegisterClientShareSystemsCommon");
		AddMatchPhaseSystem(new LeaveMatchSendOperationInfoSystem(), EGameMatchPhase.kMatchPhaseGameShutdown);
	}

	protected virtual void OnRegisterServerShareSystemsCommon(EGameMode gameMode)
	{
		Log.Publish("[LevelProcess][MatchPhaseProcess]BaseGameFace.MatchPhaseSystem Base.OnRegisterServerShareSystemsCommon");
		AddMatchPhaseSystem(new StorePreorderSystem());
		AddMatchPhaseSystem(new BoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new StrongHoldBoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new ClientReliableBoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new InteractBoundaryStaySystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new InteractHandleSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new HandlingInteractSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new StrongHoldStateSwitchSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new InteractDeathSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new InteractLifeCountAutoChangeSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new NewInteractOccupySystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new BoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new StrongHoldBoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new ClientReliableBoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new InteractBoundaryStaySystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new InteractHandleSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new HandlingInteractSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new StrongHoldStateSwitchSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new InteractDeathSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new InteractLifeCountAutoChangeSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossVote);
		AddMatchPhaseSystem(new BoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new StrongHoldBoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new ClientReliableBoundaryCheckSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new InteractBoundaryStaySystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new InteractHandleSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new HandlingInteractSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new StrongHoldStateSwitchSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new InteractDeathSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
		AddMatchPhaseSystem(new InteractLifeCountAutoChangeSystem(), EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch);
	}

	protected virtual void OnRegisterMatchPhaseSystems(EGameMode gameMode)
	{
	}

	protected void AddMatchPhaseSystem(SystemBase system)
	{
		AddMatchPhaseSystem(system, EGameMatchPhase.kInvaidMathPhase);
	}

	protected void AddMatchPhaseSystem(SystemBase system, EGameMatchPhaseExtend phase)
	{
		AddMatchPhaseSystem(system, (EGameMatchPhase)phase);
	}

	protected void AddMatchPhaseSystem(SystemBase system, List<EGameMatchPhase> phaseList)
	{
		foreach (EGameMatchPhase phase in phaseList)
		{
			AddMatchPhaseSystem(system, phase);
		}
	}

	protected void AddMatchPhaseSystem(SystemBase system, List<EGameMatchPhaseExtend> phaseList)
	{
		foreach (EGameMatchPhaseExtend phase in phaseList)
		{
			AddMatchPhaseSystem(system, (EGameMatchPhase)phase);
		}
	}

	protected void AddMatchPhaseSystem(SystemBase system, EGameMatchPhase phase)
	{
		if (phase == EGameMatchPhase.kInvaidMathPhase)
		{
			_shareSystemGroup.Add(system);
		}
		else
		{
			if (!_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
			{
				value = new SystemGroup();
				value.SetWorld(_world);
				_matchPhaseSystemGroups.Add(phase, value);
			}
			value.Add(system);
		}
		(system as MatchPhaseSystemBase)?.SetGameModeSystem(this, _gameModeCommon);
	}

	public void SetMatchPhaseSystemEnable<T>(bool value, EGameMatchPhase phase = EGameMatchPhase.kInvaidMathPhase) where T : SystemBase
	{
		if (phase == EGameMatchPhase.kInvaidMathPhase)
		{
			SystemUtil.SetSystemEnable<T>(_shareSystemGroup, value);
			{
				foreach (SystemGroup value3 in _matchPhaseSystemGroups.Values)
				{
					SystemUtil.SetSystemEnable<T>(value3, value);
				}
				return;
			}
		}
		SystemGroup value2 = null;
		if (_matchPhaseSystemGroups.TryGetValue(phase, out value2))
		{
			SystemUtil.SetSystemEnable<T>(value2, value);
		}
	}
}
