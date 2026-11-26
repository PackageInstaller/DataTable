using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class ForceSwimState : SwimBaseState
{
	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(stateId).stateType == EFsmStateType.Entry;
	}

	protected override void UpdateSwimParameter()
	{
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 desiredVelocity = CalcDesiredVelocity();
		Swimming(desiredVelocity);
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
	}

	protected override void HandlePlayerInput_localControlled()
	{
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
		if (m_entity.GetEntity<AliveEntity>().state.GetPreviousState() == EFsmStateType.Entry)
		{
			m_entity.GetEntity<AliveEntity>().data.animator.Play("SwimingIdle");
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("SwimingIdle", 0.2f);
		}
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
