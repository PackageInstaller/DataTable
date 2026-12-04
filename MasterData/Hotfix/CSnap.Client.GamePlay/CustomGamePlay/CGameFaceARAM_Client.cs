using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CGameFaceARAM_Client : CGameFace_Client
{
	public CGameFaceARAM_Client(World world, uint battleMapID)
		: base(world, GameFaceType.GameFaceARAM_Client, new GameFaceParams
		{
			battleMapID = battleMapID
		})
	{
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new MatchPrepareSystem(), EGameMatchPhase.kMatchPhase1);
		AddMatchPhaseSystem(new MatchPrepareSystem(), EGameMatchPhase.kMatchPhase2);
		AddMatchPhaseSystem(new ClientInGameScanSystem(), EGameMatchPhase.kMatchPhase1);
		AddMatchPhaseSystem(new RoundPrepareSystem(), EGameMatchPhase.kMatchPhase2);
		AddMatchPhaseSystem(new ClientMonsterLineBuffChangeNotifyReliableSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientProcessMonsterLevelPVPBossEntityChangeReliableSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientMonsterLineEnhanceBuffSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientEnemyDetectionSystem());
		AddMatchPhaseSystem(new LocalRevengeTargetTagReactiveSystem());
		AddMatchPhaseSystem(new ClientDirectionGuideSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientPVPMatchEndSwitchControlSystem(), EGameMatchPhase.kMatchPhase6);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase12);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase5);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase6);
		AddMatchPhaseSystem(new ClientAFKSystem(), EGameMatchPhase.kMatchPhase3);
	}

	public override void InitListener_Client()
	{
		base.InitListener_Client();
		_world.GetSingletonComponent<MonsterLineEnhanceComponent>(createNew: false)?.OnRep_monsterLineNextEnhanceBuff.AddOnRepListener(OnMonsLineEnhanceBuffChange);
	}

	public override void RemoveListener_Client()
	{
		base.RemoveListener_Client();
		_world.GetSingletonComponent<MonsterLineEnhanceComponent>(createNew: false)?.OnRep_monsterLineNextEnhanceBuff.RemoveOnRepListener(OnMonsLineEnhanceBuffChange);
	}

	protected override void WarmUpEntities()
	{
		base.WarmUpEntities();
		Context context = _world.GetContexts().GetContext<Game>();
		context.PreCreateComponent<TransformPositionComponent>(30u);
		context.PreCreateComponent<TransformRotationComponent>(30u);
		context.PreCreateComponent<PropertyComponent>(30u);
		context.PreCreateComponent<InteractHandleStateComponent>(30u);
		context.PreCreateComponent<BoundaryListenerComponent>(30u);
		context.PreCreateComponent<InteractNetDataComponent>(30u);
		context.PreCreateComponent<EntityReplicationDataComponent>(30u);
		context.PreCreateComponent<HandlingInteractComponent>(30u);
		context.PreCreateComponent<MonsterInfoComponent>(30u);
		context.PreCreateComponent<SubordinationComponent>(30u);
		context.PreCreateComponent<AICombatComponent>(20u);
		context.PreCreateComponent<PawnSetupParamComponent>(30u);
		context.PreCreateComponent<ActorEventComponent>(30u);
		context.PreCreateComponent<AdditiveMovementFSMComponent>(30u);
		context.PreCreateComponent<AIReplicationStateComponent>(30u);
		context.PreCreateComponent<VelocityComponent>(30u);
		context.PreCreateComponent<AIPerceptionComponent>(30u);
	}

	private void OnMonsLineEnhanceBuffChange(VersionList<MonsterLineNextEnhanceBuff> oldvalue, VersionList<MonsterLineNextEnhanceBuff> newvalue)
	{
		Signals.Get<MonsterLineEnhanceBuffChangeSignal>().Dispatch();
	}
}
