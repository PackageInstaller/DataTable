using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class EngageIdleAirState : AirState
{
	private EntityHandle m_lookAtEntity;

	public override void OnReset()
	{
		base.OnReset();
		m_lookAtEntity = null;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		m_lookAtEntity = m_entity.GetEntity<AliveEntity>().data.lockTarget;
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, m_entity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}

	public override void OnUpdate()
	{
		if (m_lookAtEntity != m_entity.GetEntity<AliveEntity>().data.lockTarget)
		{
			m_lookAtEntity = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, m_entity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
		}
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.ResetLookAtIkPoint();
		base.Leave(toStateId);
	}
}
