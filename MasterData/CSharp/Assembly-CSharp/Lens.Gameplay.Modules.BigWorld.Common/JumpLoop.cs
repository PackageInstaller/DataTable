using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class JumpLoop : BaseState
{
	public override void OnUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			TryObstacleCrossing();
		}
	}

	public override void OnFixedUpdate()
	{
		base.OnFixedUpdate();
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.DefenseTower || entity.data.entityType == EEntityType.NPC)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.Pet || entity.data.entityType == EEntityType.HomePet)
		{
			return entity.data.characterControlProperty.isInCollisionArea;
		}
		return true;
	}

	protected override void EnterDefaultPose()
	{
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.entityType != EEntityType.Pet || !entity.data.transform.IsTransformValid() || entity.IsInCollisionArea())
		{
			Vector3 desiredVelocity = CalcDesiredVelocity();
			Falling(desiredVelocity, entity.state.GetPreviousState() == EFsmStateType.CurveJump || entity.state.GetPreviousState() == EFsmStateType.CurveDoubleJump || entity.state.GetPreviousState() == EFsmStateType.CurveFastJump || entity.state.GetPreviousState() == EFsmStateType.CurveStandJump || entity.state.GetPreviousState() == EFsmStateType.RideOff);
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		base.Leave(toStateId);
	}

	protected override float GetMaxSpeed()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.jumpLateralSpeed;
	}

	protected override float GetMaxAcceleration()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxAcceleration * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.airControl;
	}

	protected override float GetMaxBrakingDeceleration()
	{
		if (!m_entity.GetEntity<AliveEntity>().characterMovement.isOnGround)
		{
			return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.brakingDecelerationFalling;
		}
		return 0f;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
