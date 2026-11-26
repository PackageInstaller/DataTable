using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class EngageState : BaseGroundState
{
	private EntityHandle m_lookAtEntity;

	public override void OnReset()
	{
		base.OnReset();
		m_lookAtEntity = null;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 1);
		m_lookAtEntity = m_entity.GetEntity<AliveEntity>().data.lockTarget;
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, m_entity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
	}

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		if (m_lookAtEntity != m_entity.GetEntity<AliveEntity>().data.lockTarget)
		{
			m_lookAtEntity = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, m_entity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.ResetLookAtIkPoint();
		base.Leave(toStateId);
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
