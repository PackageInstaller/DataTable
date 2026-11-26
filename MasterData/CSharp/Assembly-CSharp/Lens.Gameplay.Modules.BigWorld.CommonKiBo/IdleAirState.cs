using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class IdleAirState : AirState
{
	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		float num = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.runVelocityCurve.Evaluate(time);
		float theoreticalSpeedNoScale = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeedNoScale(m_entity.GetEntity<AliveEntity>().data.aliveProperty.moveSpeed, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * (num * theoreticalSpeedNoScale);
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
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
