using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class SwimTurnBackState : SwimBaseState
{
	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.Turn, value: false);
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
		m_entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.Turn, value: true);
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 velocity = CalcDesiredVelocity();
		SetVelocity(velocity, immediatelyMove: true, blackBoard.deltaTime);
	}

	protected override void HandlePlayerInput_localControlled()
	{
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
	}

	protected override void UpdateRotation()
	{
		if (m_entity.GetEntity<AliveEntity>() != null)
		{
			_ = m_entity.GetEntity<AliveEntity>().data;
		}
		RotateWithRootMotion();
	}
}
