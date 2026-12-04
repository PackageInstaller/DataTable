using Alux.Runtime;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Gameplay.Service;
using CSnap.Math;
using CSnap.Performance;
using CSnap.PhysicUtil;
using CustomGamePlay;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class CustomStandaloneEntry : SingleWorldStandaloneEntry
{
	private int _cacheDeviceLevel = -1;

	protected override void OnStart()
	{
		base.OnStart();
		GameFaceDataComponent singletonComponent = m_CurrentMainWorld.GetSingletonComponent<GameFaceDataComponent>();
		singletonComponent.Net_BattleMapID = DSConnectionBlackBoard.GameMapId;
		singletonComponent.willSetNextLevelState = LevelState.Inited;
		MonoSingleton<UIViewManager>.Instance.SetWorld(m_CurrentMainWorld);
		MonoSingleton<QualityManager>.Instance.SetWorld(m_CurrentMainWorld);
		GuideLine.Init(m_CurrentMainWorld);
		GuideVFX.Init(m_CurrentMainWorld);
		_cacheDeviceLevel = (int)MonoSingleton<QualityManager>.Instance.CurDeviceLevel;
		int num = math.min(_cacheDeviceLevel + 1, 3);
		if (num < 2)
		{
			num = 2;
		}
		MonoSingleton<QualityManager>.Instance.SetDeviceLevel((DeviceLevel)num);
	}

	protected override void AddGamePlayJobSystems(World world)
	{
		AddJobSystem(new VFXLifeCycleJobSystem(null));
		AddJobSystem(new ClientJobUpdateAnimationSystem());
	}

	public virtual void AddGameModeBeforeBaseModeSystems(SystemGroup systemGroup)
	{
		systemGroup.Add(new ClientLoadSceneSystem());
	}

	public virtual void AddGameModeReliableProcessSystems(SystemGroup systemGroup)
	{
		systemGroup.Add(new ClientProcessKeyBattleInfoReliableSystem());
		systemGroup.Add(new ClientProcessDamageNotifyReliableSystem());
		systemGroup.Add(new ClientProcessSkillNotifyReliableSystem());
		systemGroup.Add(new ClientProcessInteractEventReliableSystem());
		systemGroup.Add(new ClientProcessAirBoxNotifyReliableSystem());
		systemGroup.Add(new ClientObstacleItemHitSystem());
		systemGroup.Add(new ClientProcessChainLightningJumpInfoReliableSystem());
		systemGroup.Add(new ClientProcessEffectNotifyReliableSystem());
		systemGroup.Add(new ClientProcessBroadcastNotifyReliableSystem());
		systemGroup.Add(new ClientProcessKillInfoReliableSystem());
		systemGroup.Add(new ClientProcessDropDataReliableSystem());
		systemGroup.Add(new ClientProcessMoveStateReliableSystem());
		systemGroup.Add(new ClientProcessDisplacementCurveMoveReliableSystem());
		systemGroup.Add(new ClientProcessAdditiveCustomVelocityMoveReliableSystem());
		systemGroup.Add(new ClientProcessGuideNotifyReliableSystem());
		systemGroup.Add(new ClientProcessPosIllegalReliableSystem());
		systemGroup.Add(new ClientTimelineNotifyReliableSystem());
		systemGroup.Add(new ClientSimulateProcessBDRequestReliableSystem());
		systemGroup.Add(new ClientProcessKillStreakReliableSystem());
		systemGroup.Add(new ClientProcessBossBDShowS2CReliableSystem());
		systemGroup.Add(new ClientProcessSpBDDispatchS2CReliableSystem());
		systemGroup.Add(new ClientProcessStoreBatchRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreSingleRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreLevelRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreRefreshResetReliableSystem());
		systemGroup.Add(new ClientProcessRoleStatisticDataSystem());
		systemGroup.Add(new ClientProcessRoleDeathInfoSystem());
	}

	protected override void AddGamePlaySystems(World world, SystemGroup systemGroup)
	{
		AddGameModeReliableProcessSystems(systemGroup);
		AddGameModeBeforeBaseModeSystems(systemGroup);
		CustomEntrySystemRegister.RegisterUniversalSystem(systemGroup);
		systemGroup.Add(new PushHealedSystem());
		systemGroup.Add(new SendBattleNotifyReliableSystem());
		systemGroup.Add(new ClientResPawnProcessReliableSystem());
		systemGroup.Add(new ClientSceneAudioNotifyReliableSystem());
		systemGroup.Add(new ClientSceneBGMAudioNotifyReliableSystem());
		systemGroup.Add(new ClientSceneAMBAudioNotifyReliableSystem());
		systemGroup.Add(new ClientTauntBasedTargetProcessReliableSystem());
		systemGroup.Add(new InitRoleReactiveSystem());
		systemGroup.Add(new BoundaryCheckSystem());
		systemGroup.Add(new InteractHandleSystem());
		systemGroup.Add(new HandlingInteractSystem());
		systemGroup.Add(new StandalonePlayerCoinScoreSystem());
		systemGroup.Add(new StandaloneModifyEntityAttrValueSystem());
		systemGroup.Add(new StandaloneChangeEntityAnimationSystem());
		systemGroup.Add(new RoleAssistPassiveTriggerSystem());
		systemGroup.Add(new ClientProcessAreaDamageDetailEffectNotifyReliableSystem());
		systemGroup.Add(new AoeManagerSystem());
		systemGroup.Add(new AIPerceptionListenerUpdateSystem());
		systemGroup.Add(new AIPerceptionSourceUpdateSystem());
		systemGroup.Add(new AISenseUpdateSystem());
		systemGroup.Add(new AICombatSystem());
		systemGroup.Add(new StandaloneMonsterLifeSpanSystem());
		systemGroup.Add(new MonsterLifetimeSystem());
		systemGroup.Add(new AOETriggerHitDurationManagerSystem());
		systemGroup.Add(new ClientEntityVFXUpdateSystem());
		systemGroup.Add(new ClientDirectionGuideSystem());
		systemGroup.Add(new EntityCPURasterSystem());
		systemGroup.Add(new PlayerVFXWallProximitySystem());
		systemGroup.Add(new GameModeServerInitWeaponSystem());
		systemGroup.Add(new BaseGameStatisEventSystem());
		systemGroup.Add(new ClientSimulateProcessGmInstructionReliableSystem());
		systemGroup.Add(new ClientSimulateProcessSwitchRoleReliableSystem());
		systemGroup.Add(new ClientSimulateBackPackChangeReliableSystem());
		systemGroup.Add(new GlobalStoreSystem());
		systemGroup.Add(new ClientSimulateStorePurchaseReliableSystem());
		systemGroup.Add(new ClientSimulateStoreRefreshReliableSystem());
		systemGroup.Add(new ClientSimulateStoreCancelPreorderReliableSystem());
		systemGroup.Add(new TimelinePlayableSystem());
		systemGroup.Add(new AvatarRendererSystem());
		systemGroup.Add(new ClientMergedDamageExecuteSystem());
	}

	protected override void AddGamePlayService()
	{
		base.AddGamePlayService();
		SetupService(new AsioService(), tickable: false);
		SetupService(new InputService_Mobile(m_CurrentMainWorld), tickable: true);
		PoolService poolService = new PoolService(AssetFacade4Battle.InstantiateGameObject, AssetFacade4Battle.AsyncInstantiateGameObject, PathMapper.WrapPath);
		SetupService(poolService, tickable: false);
		PbConfigService pbConfigService = new PbConfigService();
		SetupService(new UnityDebugToolService(), tickable: false);
		SetupService(new UnityPhysicsService(), tickable: false);
		SetupService(new ExecutorService(), tickable: false);
		SetupService(pbConfigService, tickable: false);
		SetupService(new VFXService(m_CurrentMainWorld, poolService, pbConfigService), tickable: true);
		SetupService(new UnityAudioService(), tickable: true);
		MessageService messageService = new MessageService();
		messageService.SetWorld(m_CurrentMainWorld);
		SetupService(messageService, tickable: false);
		SetupService(new HudDataService(), tickable: true);
		SetupService(new DirectionGuideService(), tickable: false);
		SetupService(new TimeLineService(), tickable: false);
		SetupService(new ClientFlowService(), tickable: false);
		SetupService(new ClientShaderEffectService(), tickable: true);
		SetupService(new ClientAirBoxService(), tickable: false);
		SetupService(new ClientAiControllerService(), tickable: false);
		SetupService(new CustomClientProfileService(), tickable: false);
		SetupService(new NavMeshService(), tickable: false);
		SetupService(new RaycastCommandService(), tickable: false);
	}

	public override void Shutdown()
	{
		MonoSingleton<QualityManager>.Instance.SetDeviceLevel((DeviceLevel)_cacheDeviceLevel);
		base.Shutdown();
	}
}
