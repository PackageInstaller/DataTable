using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class EvadeBackTurnFastRun : BaseState
{
	private Quaternion startRotation;

	private Quaternion rotation;

	private bool m_useUnityRootMotion;

	private bool canRotate;

	protected override void EnterDefaultPose()
	{
		canRotate = false;
		m_useUnityRootMotion = m_entity.GetEntity<AliveEntity>().useUnityRootMotion;
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = false;
		startRotation = m_entity.GetEntity<AliveEntity>().transform.rotation;
		rotation = Quaternion.LookRotation(-1f * m_entity.GetEntity<AliveEntity>().transform.forward, Vector3.up);
		m_entity.GetEntity<AliveEntity>().SetRotation(rotation);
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
		if (!canRotate && time > m_entity.GetEntity<AliveEntity>().data.characterControlProperty.evadeBackTurnFastRunRotateTime)
		{
			canRotate = true;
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
			zero += startRotation * (m_entity.GetEntity<AliveEntity>().data.GetModelScale().x * m_entity.GetEntity<AliveEntity>().rootMotionController.offsetValue * m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentDeltaVelocity(blackBoard.deltaTime, needIdentity: false));
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += m_entity.GetEntity<AliveEntity>().data.transform.forward * GetMaxSpeed();
		}
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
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
				float num = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lowSpeedRotationRate * blackBoard.deltaTime;
				Vector3 normalized = Vector3.Slerp(m_entity.GetEntity<AliveEntity>().characterMovement.transform.forward, vector, 1f - Mathf.Exp(0f - num)).normalized;
				Quaternion targetRotation = Quaternion.LookRotation(normalized, up);
				if (canRotate)
				{
					m_entity.GetEntity<AliveEntity>().characterMovement.targetRotation = targetRotation;
					blackBoard.targetRotationAngle = Vector3.SignedAngle(m_entity.GetEntity<AliveEntity>().transform.forward, normalized, Vector3.up);
					rotation *= Quaternion.Euler(0f, blackBoard.targetRotationAngle, 0f);
					startRotation = Quaternion.LookRotation(-1f * normalized, Vector3.up);
				}
			}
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
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = m_useUnityRootMotion;
	}
}
