using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class RunWaterState : BaseWaterSurfaceState
{
	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		blackBoard.slopAngle = 0f;
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
		float speedReviseRatio = m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio;
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.RunSpeedRate, speedReviseRatio);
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
			return Swimming(Vector3.zero);
		}
		return Swimming(base.CalcDesiredVelocity());
	}
}
