using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class SprintSwimState : SwimBaseState
{
	private float m_swimSpeedRate;

	private float m_swimSharpness = 25f;

	public override void OnFixedUpdate()
	{
	}

	public override void Leave(long toStateId)
	{
		if (m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(toStateId).stateType != EFsmStateType.SwimTurnBack)
		{
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.FastRun, v: false);
			m_entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.FastRunning, value: false);
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.remoteEvadeFastRun = false;
		}
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
	}

	public override void Move(bool addVelocity = false)
	{
		float magnitude = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection().magnitude;
		m_swimSpeedRate = Mathf.Lerp(m_swimSpeedRate, magnitude, 1f - Mathf.Exp((0f - m_swimSharpness) * Time.deltaTime));
		Vector3 desiredVelocity = CalcDesiredVelocity();
		if (desiredVelocity.sqrMagnitude <= 0f)
		{
			if (m_swimSpeedRate <= 0.1f)
			{
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.FastRun, v: false);
				m_entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.FastRunning, value: false);
				m_entity.GetEntity<AliveEntity>().data.characterControlProperty.remoteEvadeFastRun = false;
			}
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.FastRunning, value: true);
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.remoteEvadeFastRun = true;
		}
		Swimming(desiredVelocity);
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
	}

	protected override float GetMaxSpeed()
	{
		p_currentMaxSpeed = p_fastVelocity * m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio;
		return p_currentMaxSpeed;
	}

	protected override void HandlePlayerInput_localControlled()
	{
		EntityHandle player = m_entity.GetEntity<AliveEntity>().GetPlayer();
		if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.entityId != m_entity.GetEntity<AliveEntity>().data.entityId)
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.movementInput = Vector2.zero;
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
		}
		blackBoard.movementDirection = Vector3.zero;
		blackBoard.movementDirection += Vector3.right * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.x;
		blackBoard.movementDirection += Vector3.forward * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.y;
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
		{
			Vector3 inputRelativeForward = m_entity.GetEntity<AliveEntity>().state.globalData.inputRelativeForward;
			blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(inputRelativeForward);
		}
		else
		{
			blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(CameraManager.mainCamera.transform);
		}
		m_entity.GetEntity<AliveEntity>().data.inputVector = new Vector2(blackBoard.movementDirection.x, blackBoard.movementDirection.z);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, m_entity.GetEntity<AliveEntity>().data.inputVector.magnitude);
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		m_entity.GetEntity<AliveEntity>().data.inputVector = new Vector2(blackBoard.movementDirection.x, blackBoard.movementDirection.z);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, m_entity.GetEntity<AliveEntity>().data.inputVector.magnitude);
	}

	protected override void UpdateRotation()
	{
		if (m_entity.GetEntity<AliveEntity>() != null)
		{
			_ = m_entity.GetEntity<AliveEntity>().data;
		}
		Vector3 vector = new Vector3(m_entity.GetEntity<AliveEntity>().data.inputVector.x, 0f, m_entity.GetEntity<AliveEntity>().data.inputVector.y);
		if (vector != Vector3.zero)
		{
			float num = Vector3.Angle(m_entity.GetEntity<AliveEntity>().transform.forward, vector);
			if (num > m_entity.GetEntity<AliveEntity>().data.characterControlProperty.swimTurnAngle)
			{
				m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Turn);
				m_entity.GetEntity<AliveEntity>().SetAnimatorBool(AnimParamHash.Turn, value: true);
			}
			else
			{
				float num2 = p_fastAngularVelocity * blackBoard.deltaTime;
				float num3 = ((num > num2) ? num2 : num);
				num3 = ((Vector3.Dot(Vector3.Cross(m_entity.GetEntity<AliveEntity>().transform.forward, vector.normalized).normalized, m_entity.GetEntity<AliveEntity>().transform.up) > 0f) ? num3 : (0f - num3));
				Quaternion quaternion = Quaternion.AngleAxis(num3, m_entity.GetEntity<AliveEntity>().transform.up);
				m_entity.GetEntity<AliveEntity>().characterMovement.rotation *= quaternion;
				m_entity.GetEntity<AliveEntity>().characterMovement.targetRotation = m_entity.GetEntity<AliveEntity>().characterMovement.rotation;
				blackBoard.targetRotationAngle = Vector3.SignedAngle(m_entity.GetEntity<AliveEntity>().characterMovement.rotation * Vector3.forward, m_entity.GetEntity<AliveEntity>().characterMovement.targetRotation * Vector3.forward, Vector3.up);
			}
		}
		RotateWithRootMotion();
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetMovementDirection(m_entity.GetEntity<AliveEntity>().transform.forward * vector.magnitude);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(m_entity.GetEntity<AliveEntity>().transform.forward * vector.magnitude);
	}

	protected override float GetMaxBrakingDeceleration()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.brakingDecelerationSwimming;
	}
}
