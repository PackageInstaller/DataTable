using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Gameplay.Service;
using CSnap.PhysicUtil;
using CustomGamePlay;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class CustomMultiPlayerEntry : MultiPlayerEntry
{
	protected override void OnStart()
	{
		base.OnStart();
		GuideLine.Init(m_CurrentMainWorld);
		GuideVFX.Init(m_CurrentMainWorld);
	}

	public override void Shutdown()
	{
		base.Shutdown();
	}

	protected override void AddGamePlayJobSystems(World world)
	{
		AddJobSystem(new VFXLifeCycleJobSystem(null));
		AddJobSystem(new ClientJobUpdateAnimationSystem());
		if (GameRecordUtil.ClientRecordEnabled)
		{
			string dataPath = UnityUtil.GetDataPath();
			GameRecordsComponent singletonComponent = GetWorld().GetSingletonComponent<GameRecordsComponent>();
			singletonComponent.EnableRecording = true;
			singletonComponent.RecordBasePath = dataPath;
			GlobalDatastore.GameMapId = DSConnectionBlackBoard.GameMapId;
			GlobalDatastore.BuildVersion = Application.version;
			AddJobSystem(new GameRecordSystem());
		}
	}

	public override void AddGameModeBeforeBaseModeSystems(SystemGroup systemGroup)
	{
		base.AddGameModeBeforeBaseModeSystems(systemGroup);
		systemGroup.Add(new ClientLoadSceneSystem());
	}

	public override void AddGameModeReliableProcessSystems(SystemGroup systemGroup)
	{
		base.AddGameModeReliableProcessSystems(systemGroup);
		systemGroup.Add(new ClientProcessPOISwitchReliableSystem());
		systemGroup.Add(new ClientProcessServerOutReliableSystem());
		systemGroup.Add(new ClientResPawnProcessReliableSystem());
		systemGroup.Add(new ClientProcessKeyBattleInfoReliableSystem());
		systemGroup.Add(new ClientProcessRebuildSkillNotifyReliableSystem());
		systemGroup.Add(new ClientProcessDamageNotifyReliableSystem());
		systemGroup.Add(new ClientProcessSkillNotifyReliableSystem());
		systemGroup.Add(new ClientProcessChangeInteractInBoundarySystem());
		systemGroup.Add(new ClientProcessInteractEventReliableSystem());
		systemGroup.Add(new ClientProcessChangeInteractLifeCountDataSystem());
		systemGroup.Add(new ClientProcessDpEventReliableSystem());
		systemGroup.Add(new ClientProcessAirBoxNotifyReliableSystem());
		systemGroup.Add(new ClientObstacleItemHitSystem());
		systemGroup.Add(new ClientAtmosphereReliableSystem());
		systemGroup.Add(new ClientProcessChainLightningJumpInfoReliableSystem());
		systemGroup.Add(new ClientProcessEffectNotifyReliableSystem());
		systemGroup.Add(new ClientProcessBroadcastNotifyReliableSystem());
		systemGroup.Add(new ClientTimelineNotifyReliableSystem());
		systemGroup.Add(new ClientProcessAreaDamageDetailEffectNotifyReliableSystem());
		systemGroup.Add(new ClientProcessKillStreakReliableSystem());
		systemGroup.Add(new ClientProcessKillInfoReliableSystem());
		systemGroup.Add(new ClientProcessDropDataReliableSystem());
		systemGroup.Add(new ClientProcessMoveStateReliableSystem());
		systemGroup.Add(new ClientProcessDisplacementCurveMoveReliableSystem());
		systemGroup.Add(new ClientProcessAdditiveCustomVelocityMoveReliableSystem());
		systemGroup.Add(new ClientProcessGuideNotifyReliableSystem());
		systemGroup.Add(new ClientProcessPosIllegalReliableSystem());
		systemGroup.Add(new ClientTauntBasedTargetProcessReliableSystem());
		systemGroup.Add(new ClientProcessMatchPhaseChangeReliableSystem());
		systemGroup.Add(new ClientProcessBotTagReliableSystem());
		systemGroup.Add(new ClientProcessPayloadHoldingReliableSystem());
		systemGroup.Add(new ClientProcessS2CPayloadInitDataReliableSystem());
		systemGroup.Add(new ClientOccupyModeDataReliableSystem());
		systemGroup.Add(new ClientAFKReliableSystem());
		systemGroup.Add(new ClientTeleportStartProcessReliableSystem());
		systemGroup.Add(new ClientTeleportEndNotifyReliableSystem());
		systemGroup.Add(new ClientProcessBossBDShowS2CReliableSystem());
		systemGroup.Add(new ClientProcessSpBDDispatchS2CReliableSystem());
		systemGroup.Add(new ClientProcessStoreBatchRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreSingleRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreLevelRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreRefreshResetReliableSystem());
		systemGroup.Add(new ClientProcessNotifyStoreStateReliableSystem());
		systemGroup.Add(new ClientProcessStoreLogReliableSystem());
		systemGroup.Add(new ClientSceneAudioNotifyReliableSystem());
		systemGroup.Add(new ClientSceneBGMAudioNotifyReliableSystem());
		systemGroup.Add(new ClientSceneAMBAudioNotifyReliableSystem());
		systemGroup.Add(new ClientProcessShowDialogReliableSystem());
		systemGroup.Add(new ClientProcessRoleStatisticDataSystem());
		systemGroup.Add(new ClientProcessRoleDeathInfoSystem());
		systemGroup.Add(new ClientMergedDamageExecuteSystem());
	}

	protected override void AddGamePlaySystems(World world, SystemGroup systemGroup)
	{
		base.AddGamePlaySystems(world, systemGroup);
		AddGameModeBeforeBaseModeSystems(systemGroup);
		AddGameModeReliableProcessSystems(systemGroup);
		CustomEntrySystemRegister.RegisterUniversalSystem(systemGroup);
		systemGroup.Add(new ClientMonsterEntityLODSystem());
		systemGroup.Add(new ClientMonsterLODChangeSystem());
		systemGroup.Add(new ClientTickXlsTriggerSystem());
		systemGroup.Add(new ClientNavmeshGuideLineSystem());
		systemGroup.Add(new OutOfSceneBoundNeedResetSystem());
		systemGroup.Add(new ClientEntityVFXUpdateSystem());
		systemGroup.Add(new PlayerVFXWallProximitySystem());
		systemGroup.Add(new ClientInteractOccupySystem());
		systemGroup.Add(new ClientInteractLifeCountSystem());
		systemGroup.Add(new ClientKillStreakWindowSystem());
		systemGroup.Add(new AvatarRendererSystem());
	}

	protected override void AddObGamePlaySystems(World world, SystemGroup obSystemGroup)
	{
		base.AddObGamePlaySystems(world, obSystemGroup);
		obSystemGroup.Add(new ClientOBWatchBattleTickSystem());
	}

	protected override void AddGamePlayService()
	{
		base.AddGamePlayService();
		SetupService(new InputService_Mobile(m_CurrentMainWorld), tickable: true);
		PoolService poolService = new PoolService(AssetFacade4Battle.InstantiateGameObject, AssetFacade4Battle.AsyncInstantiateGameObject, PathMapper.WrapPath);
		SetupService(poolService, tickable: false);
		PbConfigService pbConfigService = new PbConfigService();
		SetupService(new UnityDebugToolService(), tickable: false);
		SetupService(pbConfigService, tickable: false);
		MessageService messageService = new MessageService();
		messageService.SetWorld(m_CurrentMainWorld);
		SetupService(messageService, tickable: false);
		SetupService(new NavMeshService(), tickable: false);
		SetupService(new ClientAirBoxService(), tickable: false);
		SetupService(new UnityPhysicsService(), tickable: false);
		SetupService(new ExecutorService(), tickable: false);
		SetupService(new ClientFlowService(), tickable: false);
		SetupService(new TimeLineService(), tickable: false);
		SetupService(new DirectionGuideService(), tickable: false);
		SetupService(new RaycastCommandService(), tickable: false);
		SetupService(new AsioService(), tickable: false);
		SetupService(new UnityAudioService(), tickable: true);
		SetupService(new VFXService(m_CurrentMainWorld, poolService, pbConfigService), tickable: true);
		SetupService(new HudDataService(), tickable: true);
		SetupService(new ClientHUDTimerService(), tickable: true);
		SetupService(new ClientShaderEffectService(), tickable: true);
		SetupService(new CustomClientProfileService(), tickable: false);
	}
}
