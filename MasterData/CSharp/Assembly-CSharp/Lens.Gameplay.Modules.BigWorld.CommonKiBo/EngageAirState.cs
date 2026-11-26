using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class EngageAirState : AirState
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 1);
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		entity.data.animator.SetFloat(AnimParamHash.RunSpeedRate, speedReviseRatio);
		m_lookAtEntity = m_entity.GetEntity<AliveEntity>().data.lockTarget;
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkPoint(m_lookAtEntity, m_entity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkPoint);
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
		return entity.data.characterControlProperty.GetMovementDirection() * (num * theoreticalSpeedNoScale);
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
