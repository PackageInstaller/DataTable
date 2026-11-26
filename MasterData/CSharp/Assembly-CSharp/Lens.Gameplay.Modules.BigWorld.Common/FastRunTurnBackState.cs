using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class FastRunTurnBackState : BaseState
{
	private Quaternion startRotation;

	private Quaternion rotation;

	private bool canRotate;

	protected override void EnterDefaultPose()
	{
		canRotate = false;
		rotationModeType = EFsmRotationModeType.OrientWithRootMotion;
		startRotation = m_entity.GetEntity<AliveEntity>().transform.rotation;
		rotation = startRotation;
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Turn, value: true);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FastRunning, value: true);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		if (!canRotate && time > m_entity.GetEntity<AliveEntity>().data.characterControlProperty.fastRunTurnBackLockRotateTime)
		{
			canRotate = true;
			rotationModeType = EFsmRotationModeType.OrientToMovement | EFsmRotationModeType.OrientWithRootMotion;
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += startRotation * (m_entity.GetEntity<AliveEntity>().data.GetModelScale().x * m_entity.GetEntity<AliveEntity>().rootMotionController.offsetValue * m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentDeltaVelocity(blackBoard.deltaTime));
		}
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		return m_entity.GetEntity<AliveEntity>().characterMovement.ConstrainVectorToPlane(zero);
	}

	protected override void UpdateRotation()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canRotate)
		{
			return;
		}
		if ((rotationModeType & EFsmRotationModeType.OrientToMovement) == EFsmRotationModeType.OrientToMovement)
		{
			Vector3 vector = new Vector3(m_entity.GetEntity<AliveEntity>().data.inputVector.x, 0f, m_entity.GetEntity<AliveEntity>().data.inputVector.y);
			if (vector != Vector3.zero)
			{
				Vector3 up = m_entity.GetEntity<AliveEntity>().characterMovement.transform.up;
				float num = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.fastRunTurnBackRotationRate * blackBoard.deltaTime;
				Vector3 normalized = Vector3.Slerp(m_entity.GetEntity<AliveEntity>().characterMovement.transform.forward, vector, 1f - Mathf.Exp(0f - num)).normalized;
				Quaternion targetRotation = Quaternion.LookRotation(normalized, up);
				m_entity.GetEntity<AliveEntity>().characterMovement.targetRotation = targetRotation;
				blackBoard.targetRotationAngle = Vector3.SignedAngle(m_entity.GetEntity<AliveEntity>().transform.forward, normalized, Vector3.up);
				startRotation = Quaternion.Euler(0f, blackBoard.targetRotationAngle, 0f) * startRotation;
				rotation = Quaternion.Euler(0f, blackBoard.targetRotationAngle, 0f) * rotation;
			}
		}
		if ((rotationModeType & EFsmRotationModeType.OrientWithRootMotion) == EFsmRotationModeType.OrientWithRootMotion)
		{
			rotation *= m_entity.GetEntity<AliveEntity>().GetRootMotionDeltaRotation(blackBoard.deltaTime);
		}
		m_entity.GetEntity<AliveEntity>().characterMovement.rotation = rotation;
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
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Turn, value: false);
	}
}
