using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Gameplay.Service;
using CSnap.Performance;
using CSnap.PhysicUtil;
using CustomGamePlay;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class CustomPlaybackEntry : SingleWorldStandaloneEntry
{
	public CustomPlaybackEntry()
		: base(EGameNetMode.NM_Client, EWorldPlayMode.ReplayRecord)
	{
	}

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
	}

	protected override void AddGamePlayJobSystems(World world)
	{
		AddJobSystem(new VFXLifeCycleJobSystem(null));
		AddJobSystem(new ClientJobUpdateAnimationSystem());
	}

	public virtual void AddGameModeBeforeBaseModeSystems(SystemGroup systemGroup)
	{
		systemGroup.Add(new GameReplaySystem());
		systemGroup.Add(new ClientLoadSceneSystem());
	}

	public virtual void AddGameModeReliableProcessSystems(SystemGroup systemGroup)
	{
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
		systemGroup.Add(new ClientTeleportStartProcessReliableSystem());
		systemGroup.Add(new ClientTeleportEndNotifyReliableSystem());
		systemGroup.Add(new ClientProcessBossBDShowS2CReliableSystem());
		systemGroup.Add(new ClientProcessSpBDDispatchS2CReliableSystem());
		systemGroup.Add(new ClientProcessStoreBatchRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreSingleRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreLevelRefreshReliableSystem());
		systemGroup.Add(new ClientProcessStoreRefreshResetReliableSystem());
		systemGroup.Add(new ClientSceneAudioNotifyReliableSystem());
		systemGroup.Add(new ClientSceneBGMAudioNotifyReliableSystem());
		systemGroup.Add(new ClientSceneAMBAudioNotifyReliableSystem());
		systemGroup.Add(new ClientProcessShowDialogReliableSystem());
		systemGroup.Add(new ClientProcessRoleDeathInfoSystem());
	}

	protected override void AddGamePlaySystems(World world, SystemGroup systemGroup)
	{
		AddGameModeBeforeBaseModeSystems(systemGroup);
		AddGameModeReliableProcessSystems(systemGroup);
		CustomEntrySystemRegister.RegisterUniversalSystem(systemGroup);
		systemGroup.Add(new ClientTickXlsTriggerSystem());
		systemGroup.Add(new ClientNavmeshGuideLineSystem());
		systemGroup.Add(new ClientMonsterEntityLODSystem());
		systemGroup.Add(new ClientMonsterLODChangeSystem());
		systemGroup.Add(new OutOfSceneBoundNeedResetSystem());
		systemGroup.Add(new ClientMergedDamageExecuteSystem());
		systemGroup.Add(new PlayerVFXWallProximitySystem());
		systemGroup.Add(new ClientInteractOccupySystem());
		systemGroup.Add(new ClientInteractLifeCountSystem());
		systemGroup.Add(new ClientKillStreakWindowSystem());
		systemGroup.Add(new AvatarRendererSystem());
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

	public override void Update(float deltaTime)
	{
		deltaTime = Time.deltaTime;
		base.Update(deltaTime);
	}

	public override void UpdateWorlds(float deltaTime)
	{
		foreach (World allWorld in World.AllWorlds)
		{
			if (allWorld.WorldState == EWorldState.Running)
			{
				Log.SetCurCommandFrame(allWorld.CommandFrame);
				allWorld.PlaybackUpdate(deltaTime);
			}
		}
	}
}
