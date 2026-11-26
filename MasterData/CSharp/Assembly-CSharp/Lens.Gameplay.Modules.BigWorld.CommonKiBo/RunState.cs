using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class RunState : BaseGroundState
{
	private EntityHandle m_lookAtEntity;

	private bool lastInBattle;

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
		if (m_lookAtEntity != entity.data.aiProperty.targetEntity && BattleManager.IsInBattle(m_entity))
		{
			m_lookAtEntity = entity.data.aiProperty.targetEntity;
			entity.data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, entity.data.unitConfig.lookAtIkPoint);
			lastInBattle = true;
		}
		else if (!BattleManager.IsInBattle(m_entity) && lastInBattle)
		{
			m_lookAtEntity = null;
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.ResetLookAtIkPoint();
			lastInBattle = false;
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		if (BattleManager.IsInBattle(m_entity))
		{
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.ResetLookAtIkPoint();
		}
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_lookAtEntity = null;
		lastInBattle = false;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
		if (BattleManager.IsInBattle(m_entity))
		{
			m_lookAtEntity = m_entity.GetEntity<AliveEntity>().data.aiProperty.targetEntity;
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, m_entity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
		}
	}

	protected override void RotateWithCurve()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 vector = new Vector3(entity.data.inputVector.x, 0f, entity.data.inputVector.y);
		if (vector != Vector3.zero)
		{
			blackBoard.targetRotationAngle = Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up);
			float num = Mathf.Abs(blackBoard.targetRotationAngle);
			float num2 = entity.data.characterControlProperty.rotateVelocityCurve.Evaluate(num);
			entity.characterMovement.RotateTowards((entity.data.characterControlProperty.flyRotationRate >= 0f) ? vector : (-vector), num2 * blackBoard.deltaTime);
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float num = entity.data.characterControlProperty.runVelocityCurve.Evaluate(time);
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.moveSpeed, entity.data.aliveProperty.SpeedReviseRatio);
		return entity.transform.forward * (num * theoreticalSpeedNoScale);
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
