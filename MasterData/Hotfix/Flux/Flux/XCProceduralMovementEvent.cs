using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using KinematicCharacterController;

namespace Flux;

[Serializable]
public class XCProceduralMovementEvent : XCEvent
{
	public FProceduralMovementEventData Data;

	private MonsterMovementDataComponent m_MoveDataComp;

	private KinematicCharacterMotor KCMotor;

	public XCProceduralMovementEvent(FProceduralMovementEvent fevent)
	{
		Data = fevent.Data;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		if ((!skillOwner.OwnerWorld.IsRunningDedicatedServer() && !skillOwner.OwnerWorld.IsStandalone) || skillOwner.OwnerWorld == null)
		{
			return;
		}
		Entity entity = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId);
		if (entity == null)
		{
			return;
		}
		CombatBasePawnActor combatActor = PawnUtil.GetCombatActor<CombatBasePawnActor>(entity);
		if (combatActor == null)
		{
			return;
		}
		DisplacementCurveMoveConfig displacementCurveMoveConfig = combatActor.GetMoveConfigByState(EMoveState.MonsterProceduralMove) as DisplacementCurveMoveConfig;
		if (!(displacementCurveMoveConfig != null) || !(MoveUtil.GetCustomMovementConfigData(skillOwner.OwnerWorld, entity, displacementCurveMoveConfig) is CustomDisplacementCurveConfig { config: var config }))
		{
			return;
		}
		DisplacementCurveConfig config2 = displacementCurveMoveConfig.config;
		config.HasTarget = false;
		AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent, Game>();
		Entity entity2 = null;
		if (component != null)
		{
			entity2 = skillOwner.OwnerWorld.GetEntity(component.CurrentTargetEntityId);
			if (entity2 != null)
			{
				config.HasTarget = true;
				config.TargetLocation = AIViewUtility.GetCenter(entity2);
			}
		}
		config2.duration = Data.duration;
		config2.axisXCurve = Data.axisXCurve;
		config2.NormalzieX = Data.NormalzieX;
		config2.axisYCurve = Data.axisYCurve;
		config2.NormalzieY = Data.NormalzieY;
		config2.axisZCurve = Data.axisZCurve;
		config2.NormalzieZ = Data.NormalzieZ;
		config2.moveRotationMode = Data.RotationMode;
		m_MoveDataComp = entity.GetComponent<MonsterMovementDataComponent>();
		if (m_MoveDataComp == null)
		{
			return;
		}
		m_MoveDataComp.IsProceduralMoving = true;
		MoveUtil.ChangeMoveState(skillOwner.OwnerWorld, skillOwner.OwnerEntity, skillOwner.OwnerEntity.ID, displacementCurveMoveConfig);
		EntityActor entityActor = entity.GetEntityActor<IEntityActor>() as EntityActor;
		if ((bool)entityActor)
		{
			KCMotor = entityActor.GetComponent<KinematicCharacterMotor>();
			if ((bool)KCMotor)
			{
				KCMotor.SetMovementCollisionsSolvingActivation(movementCollisionsSolvingActive: true);
			}
		}
	}

	public override void OnFinish()
	{
		base.OnFinish();
		if ((skillOwner.OwnerWorld.IsRunningDedicatedServer() || skillOwner.OwnerWorld.IsStandalone) && m_MoveDataComp != null)
		{
			m_MoveDataComp.IsProceduralMoving = false;
			Entity entity = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId);
			if (entity != null)
			{
				entity.GetComponent<MovementFSMComponent, Game>().AirState = EAirState.Falling;
				entity.GetComponent<VelocityComponent, Game>().IsGrounded = false;
			}
			if ((bool)KCMotor)
			{
				KCMotor.SetGroundSolvingActivation(stabilitySolvingActive: true);
			}
		}
		m_MoveDataComp = null;
	}
}
