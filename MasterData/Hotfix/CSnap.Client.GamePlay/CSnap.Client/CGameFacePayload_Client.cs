using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class CGameFacePayload_Client : CGameFace_Client
{
	public CGameFacePayload_Client(World world, uint battleMapID)
		: base(world, GameFaceType.GameFacePVE_Client, new GameFaceParams
		{
			battleMapID = battleMapID
		})
	{
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new PayloadEntityDirectionSystem());
		AddMatchPhaseSystem(new ClientDirectionGuideSystem());
		AddMatchPhaseSystem(new MatchPrepareSystem(), EGameMatchPhase.kMatchPhase1);
		AddMatchPhaseSystem(new MatchPrepareSystem(), EGameMatchPhase.kMatchPhase2);
		AddMatchPhaseSystem(new RoundPrepareSystem(), EGameMatchPhase.kMatchPhase2);
		AddMatchPhaseSystem(new ClientEnemyDetectionSystem());
		AddMatchPhaseSystem(new LocalRevengeTargetTagReactiveSystem());
		AddMatchPhaseSystem(new PayloadEntityDirectionSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new PayloadCarryTransSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientPVPMatchEndSwitchControlSystem(), EGameMatchPhase.kMatchPhase6);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase12);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase5);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase6);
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
