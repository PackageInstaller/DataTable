using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class EngageWaterState : BaseWaterSurfaceState
{
	private EntityHandle m_lookAtEntity;

	public override void OnReset()
	{
		base.OnReset();
		m_lookAtEntity = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 1);
		m_lookAtEntity = entity.data.lockTarget;
		entity.data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, entity.data.unitConfig.lookAtIkPoint);
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_lookAtEntity != entity.data.lockTarget)
		{
			m_lookAtEntity = entity.data.lockTarget;
			entity.data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, entity.data.unitConfig.lookAtIkPoint);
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
			return Swimming(Vector3.zero);
		}
		return Swimming(base.CalcDesiredVelocity());
	}
}
