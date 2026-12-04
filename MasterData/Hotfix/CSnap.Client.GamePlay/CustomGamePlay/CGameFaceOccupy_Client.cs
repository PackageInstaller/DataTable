using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CGameFaceOccupy_Client : CGameFace_Client
{
	public CGameFaceOccupy_Client(World world, uint battleMapID)
		: base(world, GameFaceType.GameFaceOccupy_Client, new GameFaceParams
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
		AddMatchPhaseSystem(new RoundPrepareSystem(), EGameMatchPhase.kMatchPhase2);
		AddMatchPhaseSystem(new ClientEnemyDetectionSystem());
		AddMatchPhaseSystem(new LocalRevengeTargetTagReactiveSystem());
		AddMatchPhaseSystem(new ClientDirectionGuideSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientOccupyGameModeSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientProgressOccupyGmVictoryReliableSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientProgressOccupyGmMemberReliableSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientPVPRoundEndSwitchControlSystem(), EGameMatchPhase.kMatchPhase12);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase12);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase5);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase6);
		AddMatchPhaseSystem(new ClientPVPMatchEndSwitchControlSystem(), EGameMatchPhase.kMatchPhase6);
		AddMatchPhaseSystem(new ClientAFKSystem(), EGameMatchPhase.kMatchPhase3);
	}

	public override void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		base.OnMatchPhaseChanged(oldValue, newValue);
		Signals.Get<OnMatchPhaseChangeSignal>().Dispatch((EGameMatchPhaseExtend)newValue);
	}

	protected override void WarmUpEntities()
	{
		base.WarmUpEntities();
		Context context = _world.GetContexts().GetContext<Game>();
		context.PreCreateComponent<TransformPositionComponent>(10u);
		context.PreCreateComponent<TransformRotationComponent>(10u);
		context.PreCreateComponent<PropertyComponent>(10u);
		context.PreCreateComponent<InteractHandleStateComponent>(10u);
		context.PreCreateComponent<BoundaryListenerComponent>(10u);
		context.PreCreateComponent<InteractNetDataComponent>(10u);
		context.PreCreateComponent<EntityReplicationDataComponent>(10u);
		context.PreCreateComponent<HandlingInteractComponent>(10u);
		context.PreCreateComponent<SubordinationComponent>(10u);
		context.PreCreateComponent<AICombatComponent>(10u);
		context.PreCreateComponent<PawnSetupParamComponent>(10u);
		context.PreCreateComponent<ActorEventComponent>(10u);
		context.PreCreateComponent<AdditiveMovementFSMComponent>(10u);
		context.PreCreateComponent<AIReplicationStateComponent>(10u);
		context.PreCreateComponent<VelocityComponent>(10u);
		context.PreCreateComponent<AIPerceptionComponent>(10u);
	}
}
