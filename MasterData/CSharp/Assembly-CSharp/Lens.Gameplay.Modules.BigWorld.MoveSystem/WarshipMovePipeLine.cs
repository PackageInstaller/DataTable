using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class WarshipMovePipeLine : MovePostPipeline
{
	private DoMoveState m_state;

	private ControlProperty.EMoveType m_CurMoveType;

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_state = state;
		m_CurMoveType = m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType;
		MoveSpeedPipeline(deltaTime);
		MoveDirectionPipeline(deltaTime);
		MoveVelocityPipeline(deltaTime);
		RotationPipeline(deltaTime);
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
		if (m_CurMoveType == ControlProperty.EMoveType.Air)
		{
			m_state.CurrentDirection = m_state.TargetDirection;
			return;
		}
		float num = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity));
		if (m_state.CurrentDirection != m_state.TargetDirection)
		{
			if (m_state.CurrentDirection == Vector3.zero)
			{
				m_state.CurrentDirection = m_state.TargetDirection;
				return;
			}
			Vector3 currentDirection = Vector3.Slerp(m_state.CurrentDirection, m_state.TargetDirection, 1f - Mathf.Exp((0f - num) * deltaTime));
			m_state.CurrentDirection = currentDirection;
		}
	}

	private void MoveVelocityPipeline(float deltaTime)
	{
		float num = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity));
		if (m_state.CurrentVelocity != m_state.TargetVelocity)
		{
			if (m_CurMoveType == ControlProperty.EMoveType.Air)
			{
				Vector3 vector = ((m_state.TargetVelocity == Vector3.zero) ? m_state.CurrentVelocity.normalized : m_state.TargetVelocity.normalized);
				m_state.CurrentVelocity = vector * Mathf.Lerp(m_state.CurrentVelocity.magnitude, m_state.TargetVelocity.magnitude, 1f - Mathf.Exp((0f - num) * deltaTime));
			}
			else if (m_state.CurrentVelocity == Vector3.zero)
			{
				m_state.CurrentVelocity = m_state.TargetVelocity;
			}
			else
			{
				Vector3 currentVelocity = Vector3.Slerp(m_state.CurrentVelocity, m_state.TargetVelocity, 1f - Mathf.Exp((0f - num) * deltaTime));
				m_state.CurrentVelocity = currentVelocity;
			}
		}
	}

	private void RotationPipeline(float deltaTime)
	{
		float num = ((AngularVelocity != 0f) ? AngularVelocity : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity));
		if (m_state.CurrentRotation != m_state.TargetRotation)
		{
			Vector3 lhs = m_state.CurrentRotation * MyVector3.forward;
			Vector3 rhs = m_state.TargetRotation * MyVector3.forward;
			float num2 = Quaternion.Angle(m_state.CurrentRotation, m_state.TargetRotation);
			Vector3 up = m_entity.GetEntity<AliveEntity>().data.transform.up;
			up = ((!(Vector3.Cross(lhs, rhs).y >= 0f)) ? (-m_entity.GetEntity<AliveEntity>().data.transform.up) : m_entity.GetEntity<AliveEntity>().data.transform.up);
			float num3 = num * deltaTime;
			if (num2 < num3)
			{
				m_state.CurrentRotation = m_state.TargetRotation;
			}
			else
			{
				m_state.CurrentRotation = Quaternion.AngleAxis(num3, up) * m_state.CurrentRotation;
			}
		}
	}
}
