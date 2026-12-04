#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using CSnap.Core;
using CSnap.Execution;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.Performance;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Flux;
using Main.Client;
using Newtonsoft.Json;
using UnityEngine;

namespace CSnap.Client;

public abstract class TPSGame_Client : CSnapBaseGame, IGameLogicLifeSpan
{
	private enum LanguageId
	{
		BattleEnd = 9121,
		ReconnectTimeOut = 9031,
		Reconnect = 9041,
		ECSFAIL = 9241
	}

	protected HudDataService hudService;

	protected EGameMatchPhaseExtend mCurMatchPhase;

	private GameFaceParams _faceParams;

	private int _poiSitchTimes;

	private bool mLocalPeerWillShutDown;

	private bool LocalPlayerReady;

	private bool LevelScene;

	public GameObject GameFaceGORoot;

	private bool _isWaitingForWorldInit;

	private float _worldInitTimer;

	private const float WorldInitTimeout = 60f;

	private NetworkConnectionManagerFSM networkConnectionManagerFSM;

	private readonly ConcurrentQueue<Action> _MainThreadTaskQueue = new ConcurrentQueue<Action>();

	private uint _lastConfirmedFrame;

	private float _timeSinceLastDFUpdate;

	private int _timeoutCount;

	private const float DF_UPDATE_TIMEOUT_SECONDS = 3f;

	private const int MAX_TIMEOUT_COUNT = 2;

	private bool _isHeartbeatCheckPaused;

	private readonly object _isThrowingLock = new object();

	protected bool isThrowing;

	private Action<TaskOperationHandle<uint>> _action;

	public BaseGameFace mGameFace { get; set; }

	protected abstract string GameModeTag { get; }

	protected override void OnInitialize()
	{
		Log.Publish("[Launch]:TPSGame_Client Initialize  ");
		base.OnInitialize();
		mLocalPeerWillShutDown = false;
		GameStateAdapter.SetInBattleState(isInBattle: true);
		world.SetWorldExceptionThrow(ThrowExceptionWindow);
		CSnap.Core.MonoSingleton<BattleApplicationState>.Instance.SetWorld(world);
		RandomUtil.worldRandomSetSeed((uint)DateTime.Now.Ticks);
		hudService = world.GetService<HudDataService>("HudDataService");
		hudService.onInitialize(world);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetWorld(world);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.InitHud();
		CSnap.Core.MonoSingleton<UI3dViewManager>.Instance.SetWorld(world);
		CSnap.Core.MonoSingleton<QualityManager>.Instance.SetWorld(world);
		EntitySpawnUtil.SpawnCameraEntity(world);
		GuideLine.Init(world);
		StartWarmUp();
		StartWaitingForWorldInit();
		SkillMapperHelper.LoadSkillMapperAsset();
		Signals.Get<LocalPlayerReadySignal>().AddListener(OnLocalPlayerReadySignal);
		Signals.Get<LevelSceneReadySignal>().AddListener(OnLevelSceneReadySignal);
		Signals.Get<PlayerQuitGameSignal>().AddListener(PlayerManuallyQuitGameRequest);
		Signals.Get<AFKKickSignal>().AddListener(HandleKickDisconnection);
		InitializeNetworkConnectionManager();
	}

	protected override void OnShutdown()
	{
		Log.Publish("[LevelProcess][Launch]:TPSGame_Client OnShutdown ");
		if (world == null)
		{
			Log.Error("[Launch]:exception TPSGame_Client OnShutdown but world is null ");
		}
		if (mGameFace != null)
		{
			CSnap.Core.MonoSingleton<UI3dViewManager>.Instance.ShutDown();
			hudService?.Shutdown();
			OnCleanupECSInited();
			ResetUDPPING();
			FinishWarmUp();
			SkillMapperHelper.Dispose();
			CSnap.Core.MonoSingleton<BattleApplicationState>.Instance.OnBattleShutDown();
			OnNetworkConnectionManagerDispose();
			CommonClientEntryBase.ShutDownSingleton();
			XSingleton<HudDataManager>.Instance.OnShutdown();
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ClearHud();
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ReleaseBattleWorldAndShutDown();
			mGameFace.OnShutdown();
			base.OnShutdown();
			Signals.Get<PlayerQuitGameSignal>().RemoveListener(PlayerManuallyQuitGameRequest);
			Signals.Get<LocalPlayerReadySignal>().RemoveListener(OnLocalPlayerReadySignal);
			Signals.Get<LevelSceneReadySignal>().RemoveListener(OnLevelSceneReadySignal);
			Signals.Get<AFKKickSignal>().RemoveListener(HandleKickDisconnection);
			mCurMatchPhase = EGameMatchPhaseExtend.kInvaidMathPhase;
			GameConfigManager.Clear();
			GameStateAdapter.SetInBattleState(isInBattle: false);
		}
	}

	public virtual void OnNewSceneLoadCompleted()
	{
		uint sceneAndModeId = LevelUtils.GetSceneAndModeId(world);
		uint extendId = LevelUtils.GetExtendId(world);
		CreateFlowControllerByLevel(sceneAndModeId, extendId);
		CreateNavigationByLevel(sceneAndModeId, extendId);
	}

	public virtual void DoSceneLoadedCommon()
	{
		CheckClientInteractOriginalRecordInited();
		CreateClientInteracts(world);
	}

	private void CheckClientInteractOriginalRecordInited()
	{
		OriginalSceneConfigRecord_Interact originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(world, EModuleCfgType.Interact);
		originalSceneConfig.Clear();
		string export_TriggerCfgClient = GameConfigManager.GetCurSingleGameConfigData(world).Export_TriggerCfgClient;
		if (string.IsNullOrEmpty(export_TriggerCfgClient))
		{
			Log.Warning("[Interact][LevelProcess][GameConfigManager]ClientStaticSpawnSystem CheckClientInteractOriginalRecordInited Export_TriggerCfgClient path empty!!!");
			return;
		}
		InteractsConfig configCollector = LoadConfigs<InteractsConfig>(export_TriggerCfgClient) as InteractsConfig;
		originalSceneConfig.Init(configCollector);
		Log.Publish("[Interact][LevelProcess][GameConfigManager]ClientStaticSpawnSystem Client Init OriginalSceneConfigRecordInteract Success!!!");
	}

	private IGameCfgScene LoadConfigs<T>(string assetPath) where T : IGameCfgScene
	{
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>(assetPath);
		if ((object)textAsset == null)
		{
			Log.Error("[LevelProcess][GameConfigManager]ClientStaticSpawnSystem 无法获取编辑器配置文件!!,请检查路径:" + assetPath);
			return null;
		}
		if (textAsset != null && textAsset.text != null)
		{
			return JsonConvert.DeserializeObject<T>(textAsset.text, new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto
			});
		}
		Log.Error("[LevelProcess][GameConfigManager]:  Load  Fail,at assetPath:" + assetPath);
		return null;
	}

	private void CreateClientInteracts(World _world)
	{
		Dictionary<string, List<InteractSingalConfig>> eventToSpawnEditorCfgDic = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(_world, EModuleCfgType.Interact).EventToSpawnEditorCfgDic;
		if (eventToSpawnEditorCfgDic.Count <= 0)
		{
			return;
		}
		foreach (List<InteractSingalConfig> value2 in eventToSpawnEditorCfgDic.Values)
		{
			if (value2 == null)
			{
				continue;
			}
			foreach (InteractSingalConfig item in value2)
			{
				if (item != null && item.ClientOnly)
				{
					int value = item.InteractSpawnInfor.dynamicInitParamIndex.Value;
					if (!(item.InteractSpawnInfor is Interact_NewConfig interact_NewConfig))
					{
						Log.Error("[LevelProcess][ClientInteract]ClientStaticSpawnSystem Format ClientInteract Config Fail!!! Name : " + item.EventName);
					}
					else
					{
						CSnap.Core.MonoSingleton<TriggerClientManager>.Instance.AddTrigger(_world, item.EventName, item.InteractSpawnPoint.ToFloat3().ToVector3(), new Vector3(item.InteractSpawnScale.x * interact_NewConfig.Size.x, item.InteractSpawnScale.y * interact_NewConfig.Size.y, item.InteractSpawnScale.z * interact_NewConfig.Size.z), Quaternion.Euler(item.InteractSpawnRotation.x, item.InteractSpawnRotation.y, item.InteractSpawnRotation.z), value);
					}
				}
			}
		}
	}

	public virtual void OnPreparePrepareEnter(uint idMS, uint extendModeID)
	{
	}

	public virtual void OnRoundPrepareEnter(uint idMS, uint extendModeID)
	{
	}

	public virtual void OnResetBeforeInitGameFace(uint idMS, uint extendModeID)
	{
		(world.GetService<IAirBoxService>("AirBoxService") as ClientAirBoxService)?.Reset();
		GameConfigManager.Clear();
		mGameFace?.ResetBeforeInit(world, idMS, extendModeID);
		mGameFace?.ReInitialize(world, new GameFaceParams
		{
			battleMapID = idMS,
			extendModeID = extendModeID
		});
	}

	public virtual void OnBattleMapIDOrExtendModeChange(uint idMS, uint extendModeID, uint oldIdMS, uint oldExtendModeID)
	{
	}

	public virtual void OnUnLoadAllLevelControllerSet(uint idMS, uint extendModeID, uint levelIndex, bool isLaunchOnLoad = true)
	{
		UnloadFlowControllerByLevel(idMS, extendModeID, levelIndex);
	}

	public override void Execute()
	{
		mGameFace?.Execute();
		base.Execute();
	}

	public override void MonoUpdate(float deltaTime)
	{
		mGameFace?.MonoUpdate(deltaTime);
		base.MonoUpdate(deltaTime);
		UpdateECSInitWaiting(deltaTime);
		UpdateUDPPING(deltaTime);
		networkConnectionManagerFSM?.MonoUpdate(deltaTime);
		if (_MainThreadTaskQueue.Count > 0)
		{
			Action result;
			while (_MainThreadTaskQueue.Count > 0 && _MainThreadTaskQueue.TryDequeue(out result))
			{
				result();
			}
		}
	}

	protected override void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		EGameMatchPhaseExtend eGameMatchPhaseExtend = (EGameMatchPhaseExtend)newValue;
		if (eGameMatchPhaseExtend != mCurMatchPhase)
		{
			Log.Publish($"[LevelProcess][MatchPhaseProcess]TPSGame_Client RealDoOnMatchPhaseChanged 【{(EGameMatchPhaseExtend)oldValue}】 => 【{(EGameMatchPhaseExtend)newValue}】");
			mCurMatchPhase = eGameMatchPhaseExtend;
			mGameFace?.OnMatchPhaseChanged(oldValue, newValue);
			if (eGameMatchPhaseExtend == EGameMatchPhaseExtend.kMatchRoundInProgress)
			{
				CSnap.Core.MonoSingleton<GuideManager>.Instance.AddModePlayeCountByMode(LevelUtils.GetModeId(world), (int)DSConnectionBlackBoard.BattleId);
			}
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(3011u, oldValue, newValue);
		}
	}

	protected virtual void CreateGameFace(GameFaceParams faceParams)
	{
		CGameFace_Client cGameFace_Client = new CGameFace_Client(world, faceParams)
		{
			mBaseGame = this
		};
		mGameFace = cGameFace_Client;
		_faceParams = faceParams;
	}

	private void InitGameFace()
	{
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		uint num = 0u;
		uint num2 = 0u;
		int num3 = 0;
		if (mGameFace == null && singletonComponent != null)
		{
			num = singletonComponent.Net_BattleMapID;
			num2 = singletonComponent.Net_ExtendModeID;
			num3 = singletonComponent.Net_MapGroupID;
			DSConnectionBlackBoard.GameMapId = num;
			GameFaceParams faceParams = new GameFaceParams
			{
				battleMapID = num,
				extendModeID = num2,
				mapGroupID = num3,
				IsStandaloneFormal = (world.IsStandalone && DSConnectionBlackBoard.IsStandaloneFormal)
			};
			CreateGameFace(faceParams);
		}
	}

	public override void OnECSWorldInitCompleted()
	{
		OnECSWorldInitCompleted_NETWORK();
		int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
		if (currentState != 6 && IsInGamePreState(currentState))
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGame>();
			Log.Publish($"[WorldInit][Network]  Success! curState is {currentState},SetGameState GameState_InGame ");
		}
		InitGameFace();
	}

	private bool IsInGamePreState(int state)
	{
		if (state != 5)
		{
			return state == 10;
		}
		return true;
	}

	protected void ReInitGameFace(uint idMS, uint extendModeID)
	{
		OnResetBeforeInitGameFace(idMS, extendModeID);
		DSConnectionBlackBoard.GameMapId = idMS;
	}

	protected override void ProcessGlobalActorEvent(BaseActorRemoteEvent cmd)
	{
		if (cmd.CmdType == 20)
		{
			ActorRemoteEvent_POIChangeNotify actorRemoteEvent_POIChangeNotify = cmd as ActorRemoteEvent_POIChangeNotify;
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(5500u, actorRemoteEvent_POIChangeNotify.EndFrame, arg2: true);
		}
	}

	private void ClientTestConnectionLost()
	{
		if (networkConnectionManagerFSM.IsReconnecting)
		{
			Log.Warning("[GM]:[NewWork] ClientTestConnectionLost. The client is in the process of reconnecting, ignore it!");
			return;
		}
		Log.Publish("[GM]:[NewWork] ClientTestConnectionLost");
		ReplicatedSessionComponent singletonComponent = world.GetSingletonComponent<ReplicatedSessionComponent>();
		ReplicatedSessionUtil.ClientPendingSwitchConnectionState(world.CommandFrame, singletonComponent, ESwitchConnectionStateReason.Start);
		world.GetSingletonEntity().AddTag(5);
		OnClientDisConnected(GlobalDatastore.LocalPlayerId, DisconnectReason.GM);
	}

	private void PlayerManuallyQuitGameRequest(byte reason)
	{
		Log.Publish($"[Network][DsaUtility][GM/SET]:quit TPSGame_Client PlayerQuitGameRequest by {reason}");
		ClientLocalPlayerQuitBattle(reason);
		OnNetworkConnectionManagerDispose();
	}

	protected override void OnNotifyPlayerQuitBattle(uint playerid, byte quitReason = 0)
	{
		base.OnNotifyPlayerQuitBattle(playerid, quitReason);
		if (GlobalDatastore.LocalPlayerId == playerid)
		{
			mLocalPeerWillShutDown = true;
			ForbidPeerReconnect();
			PlayerQuitBattleReason playerQuitBattleReason = PlayerQuitBattleReason.kDefault;
			if (quitReason > 0 && quitReason < 6)
			{
				playerQuitBattleReason = (PlayerQuitBattleReason)quitReason;
				switch (playerQuitBattleReason)
				{
				default:
					CommonClientEntryBase.QuitGame();
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService").DoBroadCast(9998u);
					break;
				case PlayerQuitBattleReason.kQuitByPlayerSelf:
				case PlayerQuitBattleReason.kQuitByDisconnectTolong:
				case PlayerQuitBattleReason.kQuitByClientAFKKick:
					break;
				}
			}
			Log.Publish($"[Network][DsaUtility]:localplayer quit battle {playerid},equitReason：{playerQuitBattleReason},addTag BattleCheckPeerChangeFlag");
		}
		else
		{
			Log.Publish($"[Network][DsaUtility]other player quit battle {playerid},addTag BattleCheckPeerChangeFlag");
		}
	}

	private void OnLocalPlayerReadySignal(bool value)
	{
		LocalPlayerReady = value;
		OnGameReadySignal();
	}

	private void OnLevelSceneReadySignal(bool value)
	{
		LevelScene = value;
		OnGameReadySignal();
	}

	private void OnGameReadySignal()
	{
		if (LocalPlayerReady && LevelScene)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideLoadingSceneMask();
		}
	}

	protected override BasePlayerPawnSpawnParameters AcquireAndFillPlayerPawnSpawnParameters(PlayerSyncInfo userInfo)
	{
		if (!(userInfo is BattlePlayerSyncInfo battlePlayerSyncInfo))
		{
			throw new InvalidCastException("PlayerSyncInfo cannot be cast to BattlePlayerSyncInfo.");
		}
		CombatPlayerSpawnParameters combatPlayerSpawnParameters = world.AcquireEntitySpawnParameters<CombatPlayerEntityFactory, CombatPlayerSpawnParameters>(userInfo.PlayerId);
		if (world.IsStandalone)
		{
			combatPlayerSpawnParameters.SpawnPosition = battlePlayerSyncInfo.StandaloneSpawnPos;
			combatPlayerSpawnParameters.SpawnRotation = battlePlayerSyncInfo.StandaloneSpawnRot;
		}
		else
		{
			combatPlayerSpawnParameters.SpawnPosition = float3.zero;
			combatPlayerSpawnParameters.SpawnRotation = float3.zero;
		}
		combatPlayerSpawnParameters.PlayerId = battlePlayerSyncInfo.PlayerId;
		combatPlayerSpawnParameters.PlayerIndex = battlePlayerSyncInfo.GroupIndex;
		combatPlayerSpawnParameters.GroupId = battlePlayerSyncInfo.GroupId;
		combatPlayerSpawnParameters.PlayerName = battlePlayerSyncInfo.PlayerName;
		combatPlayerSpawnParameters.MainRoleIndex = battlePlayerSyncInfo.MainRoleIndex;
		combatPlayerSpawnParameters.IsAIPlayer = battlePlayerSyncInfo.IsAIPlayer;
		if (battlePlayerSyncInfo.RoleInfos != null)
		{
			for (int i = 0; i < battlePlayerSyncInfo.RoleInfos.Count; i++)
			{
				RoleInfo other = battlePlayerSyncInfo.RoleInfos.get_Item(i);
				combatPlayerSpawnParameters.RoleDatas.Add(new RoleInfo(other));
			}
		}
		return combatPlayerSpawnParameters;
	}

	private void PrepareNavMeshData(int mapSceneID)
	{
		NavMeshUtilityCommon.InitializeNavMesh(world);
		NavMeshUtilityCommon.LoadNavMeshSurfaces(world, mapSceneID, world.GetService<IService>("NewPoolService") as PoolService);
	}

	private void ClearNavMeshData()
	{
		NavMeshUtilityCommon.ClearNavMeshSurfaces(world);
		NavMeshUtilityCommon.ClearNavMesh(world, world.GetService<IService>("NewPoolService") as PoolService);
	}

	private void CreateAISpineLineByLevel(PoolService poolService, uint isMS, uint extendID, uint levelIndex)
	{
	}

	private void CreateNavMeshLinkByLevel(PoolService poolService, uint isMS, uint extendID, uint levelIndex)
	{
		LevelModuleDataImpl_NavMesh moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_NavMesh>(world, EModuleCfgType.NavMeshData);
		if (moduleDataImpl != null)
		{
			LevelUtilityCommon.NavMeshLinkSpawn(poolService, moduleDataImpl.NavMeshLinkConfig);
		}
	}

	private void CreateNavigationByLevel(uint idMS, uint extendModeID)
	{
		int sceneIdByIdMS = (int)LevelUtils.GetSceneIdByIdMS(idMS);
		List<int> list = default;
		if (GameConfigUtil.GetLoadNavMeshCfg((IPbConfigService)world.GetService<PbConfigService>(EServiceType.PbConfig), sceneIdByIdMS, ref list))
		{
			uint levelIndex = 0u;
			string name = $"[GameFace_{idMS}]";
			GameFaceGORoot = new GameObject(name);
			PoolService poolService = world.GetService<IService>("NewPoolService") as PoolService;
			ClearNavMeshData();
			if (world.IsRunningDedicatedServer())
			{
				CreateAISpineLineByLevel(poolService, idMS, extendModeID, levelIndex);
			}
			CreateNavMeshLinkByLevel(poolService, idMS, extendModeID, levelIndex);
			PrepareNavMeshData(sceneIdByIdMS);
		}
	}

	protected void CreateFlowControllerByLevel(uint idMS, uint extendID, uint levelIndex = 0u)
	{
		if (!CSnap.Core.MonoSingleton<GuideManager>.Instance.IsForceGuideMap((int)idMS))
		{
			return;
		}
		IFlowService service = world.GetService<IFlowService>("FlowService");
		if (service == null)
		{
			Log.Warning("[引导][Launch][Guide]Create GuideFlow Failure!!! FlowService Is NULL !!!");
			return;
		}
		int gameMode = (int)LevelUtils.GetGameMode(world);
		if (world.IsStandalone || CSnap.Core.MonoSingleton<GuideManager>.Instance.CheckPlayerGuideCountByMode(gameMode))
		{
			SingleGameConfigData curSingleGameConfigData = GameConfigManager.GetCurSingleGameConfigData(world);
			FlowCreateParamStruct createParam = new FlowCreateParamStruct
			{
				Path = curSingleGameConfigData.ClientFlowStage,
				FlowType = EFlowControllerType.Guide,
				IntParam = 0,
				ForceChange = false
			};
			service.AddFlow(world, createParam);
			CSnap.Core.MonoSingleton<GuideManager>.Instance.CheckActiveGuideFlow((int)idMS, FlowPrepareCompleteEnum.SceneComplete);
		}
	}

	private void UnloadFlowControllerByLevel(uint idMS, uint extendModeID, uint levelIndex)
	{
		world.GetService<IFlowService>("FlowService")?.RemoveFlow(world, EFlowControllerType.Guide, 0);
	}

	protected void InitializeNetworkConnectionManager()
	{
		if (networkConnectionManagerFSM == null)
		{
			networkConnectionManagerFSM = new NetworkConnectionManagerFSM(world, InitiateConnectionAttempt);
			networkConnectionManagerFSM.OnSilentReconnectAttemptStarted += HandleSilentReconnectStarted;
			networkConnectionManagerFSM.OnAutoNonSilentReconnectStarted += HandleAutoNonSilentReconnectStarted;
			networkConnectionManagerFSM.OnUserNonSilentReconnectStarted += HandleExplicitlyReconnectStarted;
			networkConnectionManagerFSM.OnReconnectSucceeded += HandleManagerReconnectSucceeded;
			networkConnectionManagerFSM.OnECSReconnectsFailed += HandleOnECSReconnectsFailed;
			networkConnectionManagerFSM.OnAllReconnectsFailed += HandleManagerAllReconnectsFailed;
			networkConnectionManagerFSM.OnUserPromptRequiredForReconnect += HandleManagerUserPromptRequired;
		}
	}

	private void InitiateConnectionAttempt()
	{
		if (world.IsStandalone)
		{
			Log.Publish("[Network] InitiateConnectionAttempt skipped: world.IsStandalone.");
			_MainThreadTaskQueue.Enqueue(() =>
			{
				networkConnectionManagerFSM?.HandleConnectionFailed();
			});
		}
		else
		{
			Log.Publish("[Network] InitiateConnectionAttempt: Resetting PrefabPool loading states before reconnect.");
			(world?.GetService<IService>("NewPoolService") as PoolService)?.GetDefault()?.ResetAllLoadingStates();
			Log.Publish("[Network] InitiateConnectionAttempt: Calling ReconnectToServer.");
			ReconnectToServer(EReconnectType.Normal);
		}
	}

	public void StartWaitingForWorldInit()
	{
		if (!world.IsStandalone)
		{
			Log.Publish("[WorldInit][Network]  Starting to wait for OnECSWorldInitCompleted.");
			_isWaitingForWorldInit = true;
			_worldInitTimer = 0f;
			PauseHeartbeatCheck(isPaused: true);
		}
	}

	private void UpdateECSInitWaiting(float dt)
	{
		if (_isWaitingForWorldInit)
		{
			_worldInitTimer += dt;
			if (_worldInitTimer > 60f)
			{
				Log.Error($"[WorldInit][Network] Timeout! OnECSWorldInitCompleted was not called within {60f} seconds.");
				_isWaitingForWorldInit = false;
				networkConnectionManagerFSM?.HandleECSInitedFailed();
			}
		}
	}

	private void OnECSWorldInitCompleted_NETWORK()
	{
		if (_isWaitingForWorldInit)
		{
			Log.Publish($"[WorldInit][Network]  Success! OnECSWorldInitCompleted called after {_worldInitTimer} seconds  ,CommandFrame at {world.CommandFrame}.");
			_isWaitingForWorldInit = false;
			_worldInitTimer = 0f;
		}
	}

	private void OnCleanupECSInited()
	{
		Log.Publish("[WorldInit][Network] :TPSGame_Client OnCleanupECSInited ");
		_isWaitingForWorldInit = false;
		_worldInitTimer = 0f;
	}

	private void PauseHeartbeatCheck(bool isPaused)
	{
		if (_isHeartbeatCheckPaused == isPaused)
		{
			return;
		}
		_isHeartbeatCheckPaused = isPaused;
		if (isPaused)
		{
			Log.Publish("[NetWork][DSMonitor] Heartbeat check is PAUSED due to loading.");
			ResetUDPPING();
			return;
		}
		Log.Publish("[NetWork][DSMonitor] Heartbeat check is RESUMED after loading.");
		ReplicatedSessionComponent replicatedSessionComponent = world?.GetSingletonComponent<ReplicatedSessionComponent>();
		if (replicatedSessionComponent != null)
		{
			_lastConfirmedFrame = replicatedSessionComponent.DF;
		}
	}

	public void UpdateUDPPING(float deltaTime)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.IsStandalone || _isHeartbeatCheckPaused)
		{
			return;
		}
		if (world.IsStandalone || networkConnectionManagerFSM == null || networkConnectionManagerFSM.IsForBINDState() || networkConnectionManagerFSM.IsReconnecting)
		{
			ResetUDPPING();
			return;
		}
		ReplicatedSessionComponent singletonComponent = world.GetSingletonComponent<ReplicatedSessionComponent>();
		if (singletonComponent == null || singletonComponent.DF == 0)
		{
			return;
		}
		if (singletonComponent.DF > _lastConfirmedFrame)
		{
			ResetUDPPING();
			_lastConfirmedFrame = singletonComponent.DF;
		}
		else if (singletonComponent.DF == _lastConfirmedFrame && _lastConfirmedFrame != 0)
		{
			_timeSinceLastDFUpdate += deltaTime;
			if (!(_timeSinceLastDFUpdate >= 3f))
			{
				return;
			}
			_timeoutCount++;
			_timeSinceLastDFUpdate = 0f;
			if (_timeoutCount < 2)
			{
				return;
			}
			if (world.IsRunning())
			{
				Entity singletonEntity = world.GetSingletonEntity();
				if (singletonEntity != null && singletonEntity.isEnabled)
				{
					SingletonGameStatisticDataComponent singletonComponent2 = world.GetSingletonComponent<SingletonGameStatisticDataComponent>();
					if (singletonComponent2 != null)
					{
						singletonComponent2.client_struct_event_disconnect.is_heartDelay = _timeoutCount;
					}
				}
			}
			Log.Warning("[NetWork][DSMonitor] DF stuck for too long. Triggering disconnection process.");
			networkConnectionManagerFSM.StartReconnectionProcess(DisconnectReason.DS_Timeout);
			ResetUDPPING();
		}
		else if (_lastConfirmedFrame == 0 && singletonComponent.DF != 0)
		{
			_lastConfirmedFrame = singletonComponent.DF;
		}
	}

	private void ResetUDPPING()
	{
		_timeSinceLastDFUpdate = 0f;
		_timeoutCount = 0;
	}

	private void HandleSilentReconnectStarted()
	{
		Log.Publish("[Network] FSM Event: Silent reconnect started.");
	}

	private void HandleAutoNonSilentReconnectStarted()
	{
		Log.Publish("[Network] FSM Event: Auto non-silent reconnect started (Show Spinner).");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowReConnectPanelController(WaitPanelType.Immediate, WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.LockUITouch();
	}

	private void HandleExplicitlyReconnectStarted()
	{
		Log.Publish("[Network] FSM Event: Explicit reconnect started.");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowReConnectPanelController(WaitPanelType.Immediate, WaitTriggerTypes.Ds, 20);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.LockUITouch();
	}

	private void HandleManagerReconnectSucceeded(bool isFirstConnect, bool wasSilent, float reconnectTimes)
	{
		Log.Publish($"[Network] FSM Event: Reconnect SUCCEEDED. WasSilent: {wasSilent},reconnectTimes:{reconnectTimes}");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.UnLockAllUITouch();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		OnTPSGameReConnectedSuccess(isFirstConnect, wasSilent, reconnectTimes);
	}

	private void HandleManagerAllReconnectsFailed()
	{
		Log.Publish("[Network] FSM Event: All reconnect attempts failed");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.UnLockAllUITouch();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.ReconnectTimeOut)), "", 7, () =>
		{
			QuitGameOnFail("HandleManagerAllReconnectsFailed");
		});
		OnTPSGameReConnectedFail();
	}

	private void HandleOnECSReconnectsFailed()
	{
		Log.Publish("[Network] FSM Event: ECS reconnect attempts failed.");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.UnLockAllUITouch();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.ECSFAIL)), "", 7, () =>
		{
			QuitGameOnFail("HandleOnECSReconnectsFailed");
		});
		OnTPSGameReConnectedFail();
	}

	private void HandleManagerOnOneReconnectsFailed()
	{
		Log.Publish("[Network] FSM Event: one reconnect attempts failed.");
	}

	private void HandleManagerUserPromptRequired(int attemptNumber)
	{
		Log.Publish($"[Network] FSM Event: User prompt required for attempt #{attemptNumber}.UnLockUITouch");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.UnLockAllUITouch();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalizationManager.Instance.GetLanguage(Util.EnumValue(LanguageId.Reconnect)), "", 0, () =>
		{
			networkConnectionManagerFSM?.UserConfirmedReconnect();
		}, () =>
		{
			networkConnectionManagerFSM?.UserCancelledReconnect();
		});
	}

	private void QuitGameOnFail(string whyStr)
	{
		Log.Warning("[BaseGame][Network]: Quitting game after failed reconnection. by " + whyStr);
		(world?.GetService<IMessageSystem>("MessageService"))?.DoBroadCast(9998u);
	}

	public virtual void OnTPSGameReConnectedSuccess(bool isFirstConnect, bool wasSilent, float reconnectTimes)
	{
		Log.Publish($"-------------[Network][Business Logic] OnTPSGameReConnectedSuccess, isFirstConnect:{isFirstConnect}, wasSilent:{wasSilent},IsStandalone:{world.IsStandalone},WorldState = {world.WorldState}--------------");
		if (world.IsStandalone)
		{
			return;
		}
		(world?.GetService<IService>("NewPoolService") as PoolService)?.GetDefault()?.ResetAllLoadingStates();
		Signals.Get<ReconnectBattleSignal>().Dispatch(arg1: true);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OnBattleUIReconnectSuccess();
		if (world == null || !world.IsRunning())
		{
			return;
		}
		Entity singletonEntity = world.GetSingletonEntity();
		if (singletonEntity == null || !singletonEntity.isEnabled)
		{
			return;
		}
		SingletonGameStatisticDataComponent singletonComponent = world.GetSingletonComponent<SingletonGameStatisticDataComponent>();
		if (singletonComponent != null)
		{
			singletonComponent.client_struct_event_disconnect.reconnect_success_attempt_count++;
			uint reconnect_success_type = 0u;
			if (!wasSilent)
			{
				reconnect_success_type = 1u;
			}
			singletonComponent.client_struct_event_disconnect.battleID = DSConnectionBlackBoard.BattleId;
			singletonComponent.client_struct_event_disconnect.reconnect_success_type = reconnect_success_type;
			singletonComponent.client_struct_event_disconnect.reconnect_total_duration_ms = (uint)reconnectTimes;
		}
		if (ReliableMsgManager.Alloc(ReliableEventIndex<C2SReportGameStatisticDataReliableMsg>.Index) is C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg && singletonComponent != null)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			c2SReportGameStatisticDataReliableMsg.ConnectId = (entity?.GetComponent<EntityReplicationDataComponent, Game>()?.ConnectId).GetValueOrDefault();
			c2SReportGameStatisticDataReliableMsg.PlayerID = entity?.ID ?? 0;
			c2SReportGameStatisticDataReliableMsg.EventDisconnect = singletonComponent.client_struct_event_disconnect.DeepCopy();
			ReliableEventUtil.ClientSendReliableEvent(world, c2SReportGameStatisticDataReliableMsg);
		}
	}

	public virtual void OnTPSGameReConnectedFail()
	{
		Log.Publish($"-------------[Network][Business Logic] OnTPSGameReConnectedFail,IsStandalone:{world.IsStandalone},WorldState = {world.WorldState}-------------");
		if (world.IsStandalone)
		{
			return;
		}
		Signals.Get<ReconnectBattleSignal>().Dispatch(arg1: false);
		if (!world.IsRunning())
		{
			return;
		}
		Entity singletonEntity = world.GetSingletonEntity();
		if (singletonEntity != null && singletonEntity.isEnabled)
		{
			SingletonGameStatisticDataComponent singletonComponent = world.GetSingletonComponent<SingletonGameStatisticDataComponent>();
			if (singletonComponent != null)
			{
				singletonComponent.client_struct_event_disconnect.reconnect_fail_attempt_count++;
			}
		}
	}

	public virtual void OnTPSGameDisConnect(DisconnectReason DisconnectReason)
	{
		if (world == null || world.IsStandalone)
		{
			return;
		}
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9990u);
		Signals.Get<ReconnectTriggerBattleSignal>().Dispatch(arg1: false);
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance != null)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OnBattleUIDisconnect();
		}
		if (!world.IsRunning())
		{
			return;
		}
		Entity singletonEntity = world.GetSingletonEntity();
		if (singletonEntity != null && singletonEntity.isEnabled)
		{
			SingletonGameStatisticDataComponent singletonComponent = world.GetSingletonComponent<SingletonGameStatisticDataComponent>();
			if (singletonComponent != null)
			{
				singletonComponent.client_struct_event_disconnect.reconnect_total_attempt_count++;
			}
		}
	}

	public override void OnClientDisConnected(uint playerid, DisconnectReason disconnectReason)
	{
		Log.Publish($"[Network] TPSGame_Client.NetWork: OnClientDisConnected for player {playerid}, DisconnectReason:{disconnectReason}");
		HandleOnClientDisConnected(disconnectReason);
	}

	private void HandleOnClientDisConnected(DisconnectReason disconnectReason)
	{
		_MainThreadTaskQueue.Enqueue(() =>
		{
			OnTPSGameDisConnect(disconnectReason);
			networkConnectionManagerFSM?.StartReconnectionProcess(disconnectReason);
		});
	}

	public override void OnClientConnecting()
	{
		Log.Publish("[Network] Raw Callback: OnClientConnecting");
	}

	public override void OnClientConnectFailed(DisconnectReason DisconnectReason)
	{
		Log.Publish($"[Network] Raw Callback: OnClientConnectFailed by :{DisconnectReason}");
		_MainThreadTaskQueue.Enqueue(() =>
		{
			networkConnectionManagerFSM?.StartReconnectionProcess(DisconnectReason);
		});
	}

	public override void OnClientConnected(uint playerid, bool isFirstConnect = false, bool isObConnection = false)
	{
		Log.Publish($"[Network] Raw Callback: OnClientConnected for player {playerid}, isFirstConnect:{isFirstConnect}");
		PauseHeartbeatCheck(isPaused: false);
		_MainThreadTaskQueue.Enqueue(() =>
		{
			networkConnectionManagerFSM?.HandleConnectionSuccess(isFirstConnect);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OnBattleUIConnected();
		});
		Signals.Get<ClientNetConnectSignal>().Dispatch();
	}

	protected override void OnProcessInvalidConnect(uint playerid, bool isLocalPlayer)
	{
		Log.Publish($"[Network] Raw Callback: OnProcessInvalidConnect for player {playerid}");
		if (isLocalPlayer)
		{
			ForbidPeerReconnect();
		}
	}

	protected override void OnProcessInvalidCheatConnect(uint playerid, bool isLocalPlayer)
	{
		Log.Publish($"[Network] Raw Callback: OnProcessInvalidCheatConnect for player {playerid}");
		if (isLocalPlayer)
		{
			ForbidPeerReconnect();
			CommonClientEntryBase.QuitGame();
			world?.GetService<IMessageSystem>("MessageService").DoBroadCast(9998u);
		}
	}

	private void ForbidPeerReconnect()
	{
		Log.Warning("[Network] ForbidPeerReconnect trigger");
		_MainThreadTaskQueue.Enqueue(() =>
		{
			networkConnectionManagerFSM?.TransitionToFORBIND();
		});
	}

	private void OnNetworkConnectionManagerDispose()
	{
		Log.Publish("[Network] Disposing NetworkConnectionManagerFSM.");
		_MainThreadTaskQueue.Enqueue(() =>
		{
			networkConnectionManagerFSM?.Dispose();
			networkConnectionManagerFSM = null;
		});
	}

	public void HandleKickDisconnection(DisconnectReason reason)
	{
		Log.Warning($"[Network] Handling kick disconnection. Reason: {reason}. Transitioning to FORBIND state.");
		networkConnectionManagerFSM?.TransitionToFORBIND("Kicked by server");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideReConnectPanelController(WaitTriggerTypes.Ds);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.UnLockAllUITouch();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		OnTPSGameReConnectedFail();
	}

	protected void ThrowExceptionWindow(Exception e)
	{
	}

	public static string FormatWithNewlines(string text, int lineLength = 999)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= lineLength)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		while (num < text.Length)
		{
			int num2 = math.min(lineLength, text.Length - num);
			stringBuilder.Append(text.Substring(num, num2));
			num += num2;
			if (num < text.Length)
			{
				stringBuilder.Append('\n');
			}
		}
		return stringBuilder.ToString();
	}

	protected void StartWarmUp()
	{
		foreach (Type item in from p in Enumerable.SelectMany(AppDomain.CurrentDomain.GetAssemblies(), (Assembly s) => s.GetTypes())
			where Attribute.IsDefined(p, typeof(TimelineEventAttribute))
			select p)
		{
			TimelineEventAttribute timelineEventAttribute = (TimelineEventAttribute)Attribute.GetCustomAttribute(item, typeof(TimelineEventAttribute));
			for (int num = 0; num < timelineEventAttribute.InitialCount; num++)
			{
				LogicTimelineEventBase obj = (LogicTimelineEventBase)Activator.CreateInstance(item);
				CommonObjectPool.Instance().ClearSpecifiedPool(item);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
		MonsterWarmUp();
	}

	protected void FinishWarmUp()
	{
	}

	private void MonsterWarmUp()
	{
		_action = WarmUpOperation;
		CommonObjectPool.Instance().Preload<FormStateMgr>(6);
		CommonObjectPool.Instance().Preload<MonsterEntityActor4ClientDelegateHandler>(20);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyIdleState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyFallingState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyIdleRotationState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyRepelState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyLocomotionState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyLocomotionStartState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyLocomotionEndState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyTransitionState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyStunState>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyFlyState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidIdleState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidLocomotionState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidRepelState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidLocomotionStartState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidLocomotionEndState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidFullBodyTransitionState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidFlyState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidUpperBodyNoneState>(30);
		CommonObjectPool.Instance().Preload<AIUpperBodyFireAndZoomState>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidUpperBodyTransitionState>(30);
		CommonObjectPool.Instance().Preload<HumanoidBaseLayerFSM>(30);
		CommonObjectPool.Instance().Preload<HumanoidUpperBodyLayerFSM>(30);
		CommonObjectPool.Instance().Preload<HumanoidFullBodyMontageLayerFSM>(30);
		CommonObjectPool.Instance().Preload<AIHumanoidFullBodyMontageNoneState>(30);
		CommonObjectPool.Instance().Preload<GenericFullbodyMontageState>(30);
		CommonObjectPool.Instance().Preload<GenericUpperBodyAdditiveMontageState>(30);
		CommonObjectPool.Instance().Preload<GenericUpperBodyMontageState>(30);
		CommonObjectPool.Instance().Preload<StaticEffectCtrl>(30);
		CommonObjectPool.Instance().Preload<XCEventsRunnerContext>(30);
		CommonObjectPool.Instance().Preload<ComponentEventContainer>(30);
		CommonObjectPool.Instance().Preload<SpawnTaskOperation>(60);
		CommonObjectPool.Instance().Preload<ProxyEvent>(60);
		CollectionPool<List<FAISkillExecutingData>, FAISkillExecutingData>.Preload(30);
		CollectionPool<List<XCEventsRunner>, XCEventsRunner>.Preload(30);
		CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Preload(30);
		CollectionPool<List<FShaderEffectHandle>, FShaderEffectHandle>.Preload(30);
		CollectionPool<Dictionary<FShaderEffectHandle, LerpEffectCtrl>, KeyValuePair<FShaderEffectHandle, LerpEffectCtrl>>.Preload(30);
	}

	private void WarmUpOperation(TaskOperationHandle<uint> handle)
	{
	}
}
