using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class JumpLoopWState : BaseWaterSurfaceState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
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
		return true;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
		}
		else
		{
			entity.characterMovement.constrainToGround = entity.data.controlProperty.CanGround;
		}
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 desiredVelocity = CalcDesiredVelocity();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Falling(desiredVelocity, entity.state.GetPreviousState() == EFsmStateType.CurveJumpW || entity.state.GetPreviousState() == EFsmStateType.CurveDoubleJumpW);
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.rootMotionController.FlushAccumulatedDeltas();
		entity.characterMovement.constrainToGround = true;
		base.Leave(toStateId);
	}

	protected override float GetMaxSpeed()
	{
		return m_entity.GetEntity<AliveEntity>()?.data.characterControlProperty.jumpLateralSpeed ?? 0f;
	}

	protected override float GetMaxAcceleration()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return 0f;
		}
		return entity.data.characterControlProperty.maxAcceleration * entity.data.characterControlProperty.airControl;
	}

	protected override float GetMaxBrakingDeceleration()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return 0f;
		}
		if (!entity.characterMovement.isOnGround)
		{
			return entity.data.characterControlProperty.brakingDecelerationFalling;
		}
		return 0f;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
