using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class FallWState : MountWaterSurfaceState
{
	private bool m_isNotFalling;

	public override void OnUpdate()
	{
		if (m_isNotFalling)
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.IdleWater);
			m_isNotFalling = false;
		}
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
		entity?.data.animator.SetBool(AnimParamHash.Fall_W, value: true);
		entity?.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		entity.characterMovement.constrainToGround = entity.data.controlProperty.CanGround;
		m_isNotFalling = entity.data.animator.GetCurrentStateName(0) != "Fall_W";
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 desiredVelocity = CalcDesiredVelocity();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Falling(desiredVelocity, entity.state.GetPreviousState() == EFsmStateType.CurveJumpW || entity.state.GetPreviousState() == EFsmStateType.CurveDoubleJumpW);
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity?.data.animator.SetBool(AnimParamHash.Fall_W, value: false);
		entity?.data.controlProperty.SetCanUseGravity(canUseGravity: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
		entity.characterMovement.constrainToGround = true;
		m_isNotFalling = false;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		return Swimming(base.CalcDesiredVelocity());
	}
}
