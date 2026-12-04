using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CGameFaceGoldRush_Client : CGameFace_Client
{
	public CGameFaceGoldRush_Client(World world, uint battleMapID)
		: base(world, GameFaceType.GameFaceGR_Client, new GameFaceParams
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
		AddMatchPhaseSystem(new LocalRevengeTargetTagReactiveSystem());
		AddMatchPhaseSystem(new ClientPVEMatchEndSwitchControlSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientDirectionGuideSystem(), EGameMatchPhase.kMatchPhase3);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase12);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase5);
		AddMatchPhaseSystem(new ClientSlowMotionControlSystem(), EGameMatchPhase.kMatchPhase6);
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
