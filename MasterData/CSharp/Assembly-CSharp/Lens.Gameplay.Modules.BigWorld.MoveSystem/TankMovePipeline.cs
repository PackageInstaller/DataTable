using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class TankMovePipeline : MovePostPipeline
{
	private DoMoveState m_state;

	private float m_RotationThreshold = 30f;

	private bool m_isRotationOver;

	private ControlProperty.EMoveType m_CurMoveType;

	private Vector3 m_refVelocity;

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_state = state;
		m_CurMoveType = m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType;
		MoothOrientationCorrection(deltaTime);
		MoveDirectionPipeline(deltaTime);
		MoveVelocityPipeline(deltaTime);
		RotationPipeline(deltaTime);
		MoveSpeedPipeline(deltaTime);
	}

	private void MoveSpeedPipeline(float deltaTime)
	{
		MyFloat myFloat = m_entity.GetEntity<AliveEntity>().data.unitConfig.moveSpeedAcceleration;
		if (m_state.CurrentSpeed < m_state.TargetSpeed)
		{
			DoMoveState state = m_state;
			state.CurrentSpeed += myFloat * deltaTime;
			m_state.CurrentSpeed = MyMath.Min(m_state.CurrentSpeed, m_state.TargetSpeed);
		}
		else if (m_state.CurrentSpeed > m_state.TargetSpeed)
		{
			DoMoveState state2 = m_state;
			state2.CurrentSpeed -= myFloat * deltaTime;
			m_state.CurrentSpeed = MyMath.Max(m_state.CurrentSpeed, m_state.TargetSpeed);
		}
	}

	private void MoveDirectionPipeline(float deltaTime)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float num = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)entity.data.unitConfig.moveDirAngularVelocity));
		if (m_CurMoveType == ControlProperty.EMoveType.Air)
		{
			m_state.CurrentDirection = m_state.TargetDirection;
		}
		else if (m_state.CurrentSpeed == 0f && m_state.TargetSpeed > 0f)
		{
			if (m_state.FsmStateType != EFsmStateType.Engage && m_state.FsmStateType == EFsmStateType.Run)
			{
				m_state.CurrentDirection = m_entity.GetEntity<AliveEntity>().transform.forward;
			}
		}
		else
		{
			Vector3 currentDirection = Vector3.Slerp(m_state.CurrentDirection, m_state.TargetDirection, 1f - Mathf.Exp((0f - num) * deltaTime));
			m_state.CurrentDirection = currentDirection;
		}
		if (entity.state.currentState.calculationVelocityType == EFsmCharacterVelocityType.RootMotion)
		{
			m_state.CurrentDirection = Vector3.Slerp(m_state.CurrentDirection, m_state.TargetDirection, 1f - Mathf.Exp((0f - num) * deltaTime));
		}
	}

	private void MoveVelocityPipeline(float deltaTime)
	{
		float num = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity));
		if (!(m_state.CurrentVelocity != Vector3.zero) && !(m_state.TargetVelocity != Vector3.zero))
		{
			return;
		}
		if (m_CurMoveType == ControlProperty.EMoveType.Air)
		{
			Vector3 vector = ((m_state.TargetVelocity == Vector3.zero) ? m_state.CurrentVelocity.normalized : m_state.TargetVelocity.normalized);
			m_state.CurrentVelocity = vector * Mathf.Lerp(m_state.CurrentVelocity.magnitude, m_state.TargetVelocity.magnitude, 1f - Mathf.Exp((0f - num) * deltaTime));
		}
		else if (m_isRotationOver)
		{
			Vector3 vector2 = Vector3.Slerp(m_state.CurrentVelocity, m_state.TargetVelocity, 1f - Mathf.Exp((0f - num) * deltaTime));
			if (Vector3.Angle(m_state.CurrentVelocity, vector2) > m_RotationThreshold)
			{
				vector2 = Vector3.Slerp(m_state.CurrentVelocity, m_state.TargetVelocity, 1f - Mathf.Exp((0f - num) * Time.fixedDeltaTime));
			}
			m_state.CurrentVelocity = vector2;
		}
		else
		{
			Vector3 currentVelocity = Vector3.Slerp(m_state.CurrentVelocity, m_state.TargetVelocity, 1f - Mathf.Exp((0f - num) * deltaTime));
			m_state.CurrentVelocity = currentVelocity;
		}
	}

	private void RotationPipeline(float deltaTime)
	{
		float num = ((AngularVelocity != 0f) ? AngularVelocity : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity));
		if (m_CurMoveType == ControlProperty.EMoveType.Air)
		{
			num = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity));
		}
		if (m_state.CurrentRotation != m_state.TargetRotation)
		{
			float t = 1f - Mathf.Exp((0f - num) * deltaTime);
			m_state.CurrentRotation = Quaternion.Slerp(m_state.CurrentRotation, m_state.TargetRotation, t);
		}
	}

	private void MoothOrientationCorrection(float deltaTime)
	{
		if (!m_entity.GetEntity<AliveEntity>().data.aiProperty.IsOrientateCorrect || m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.KiBo || m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.KiBoMonster || m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.KiBoRingNpcEntity || m_CurMoveType == ControlProperty.EMoveType.Air)
		{
			m_isRotationOver = false;
		}
		else if (Quaternion.Angle(m_state.CurrentRotation, m_state.TargetRotation) > m_RotationThreshold)
		{
			if ((m_state.LastFsmStateType == EFsmStateType.Engage && m_state.FsmStateType == EFsmStateType.Run) || (m_state.LastFsmStateType == EFsmStateType.None && m_state.FsmStateType == EFsmStateType.Run))
			{
				m_isRotationOver = true;
				m_state.TargetRotation = m_state.CurrentRotation;
				Vector3 vector = m_entity.GetEntity<AliveEntity>().LogicForward.toXZ();
				m_state.CurrentVelocity = vector * m_state.CurrentVelocity.magnitude;
				m_state.CurrentDirection = vector;
			}
			else
			{
				m_isRotationOver = false;
			}
		}
		else
		{
			m_isRotationOver = false;
		}
	}
}
