using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class StoryState : BaseState
{
	public override void OnUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
	}

	public override void Move(bool addVelocity = false)
	{
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			Vector3 velocity = CalcDesiredVelocity();
			SetVelocity(velocity, immediatelyMove: true, blackBoard.deltaTime);
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 zero = Vector3.zero;
		zero += m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentDeltaPosition(blackBoard.deltaTime) * m_entity.GetEntity<AliveEntity>().data.GetModelScale().x;
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		return m_entity.GetEntity<AliveEntity>().characterMovement.ConstrainVectorToPlane(zero);
	}
}
