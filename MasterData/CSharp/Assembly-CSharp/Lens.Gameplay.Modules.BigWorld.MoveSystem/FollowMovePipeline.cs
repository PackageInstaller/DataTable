using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class FollowMovePipeline : MovePostPipeline
{
	private DoMoveState m_state;

	private float speedChangeSharpness = 4f;

	private float speedAccelerationSharpness = 6f;

	private float maxDirChangeSlerpTime = 4f;

	private float dirChangeSlerpTimeDenominator = 25f;

	private float speedChangeWithAngle;

	private const float VelocityChangeBoostMax = 2.5f;

	private ControlProperty.EMoveType m_CurMoveType;

	private float changeAngle;

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_state = state;
		m_CurMoveType = m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType;
		MoveDirectionPipeline(deltaTime);
		MoveSpeedPipeline(deltaTime);
		MoveVelocityPipeline(deltaTime);
		RotationPipeline(deltaTime);
	}

	private void MoveSpeedPipeline(float deltaTime)
	{
		MyFloat myFloat = ((SpeedAcceleration != 0f) ? SpeedAcceleration : m_entity.GetEntity<AliveEntity>().data.unitConfig.moveSpeedAcceleration);
		myFloat = Mathf.Max(myFloat, myFloat * myFloat / speedAccelerationSharpness);
		if (m_state.CurrentSpeed > m_state.TargetSpeed)
		{
			DoMoveState state = m_state;
			state.CurrentSpeed -= myFloat * deltaTime;
			float currentSpeed = MyMath.Max(m_state.CurrentSpeed, m_state.TargetSpeed);
			m_state.CurrentSpeed = currentSpeed;
		}
		else
		{
			m_state.CurrentSpeed = Mathf.Lerp(m_state.CurrentSpeed, m_state.TargetSpeed, 1f - Mathf.Exp((0f - speedChangeSharpness) * deltaTime));
		}
		m_state.CurrentSpeed *= Mathf.Exp(speedChangeWithAngle * changeAngle);
		m_state.CurrentSpeed = Mathf.Max(0f, m_state.CurrentSpeed);
	}

	private void MoveDirectionPipeline(float deltaTime)
	{
		float a = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity));
		a = Mathf.Max(a, m_state.CurrentSpeed * m_state.CurrentSpeed / dirChangeSlerpTimeDenominator);
		a = Mathf.Clamp(a, 0f, maxDirChangeSlerpTime);
		a *= CalcVelocityChangeBoost();
		Vector3 zero = Vector3.zero;
		zero = ((!(m_state.CurrentDirection == Vector3.zero)) ? m_state.CurrentDirection : m_entity.GetEntity<AliveEntity>().transform.forward);
		Vector3 currentDirection = Vector3.Slerp(zero, m_state.TargetDirection, 1f - Mathf.Exp((0f - a) * deltaTime));
		changeAngle = Vector3.Angle(zero, m_state.TargetDirection);
		m_state.CurrentDirection = currentDirection;
	}

	private void MoveVelocityPipeline(float deltaTime)
	{
		float num = ((DirChangeSlerpTime != 0f) ? DirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity));
		num *= CalcVelocityChangeBoost();
		if (m_state.CurrentVelocity != Vector3.zero || m_state.TargetVelocity != Vector3.zero)
		{
			if (m_state.CurrentVelocity == Vector3.zero)
			{
				m_state.CurrentVelocity = m_entity.GetEntity<AliveEntity>().transform.forward;
			}
			Vector3 currentVelocity = Vector3.Slerp(m_state.CurrentVelocity, m_state.TargetVelocity, 1f - Mathf.Exp((0f - num) * deltaTime));
			m_state.CurrentVelocity = currentVelocity;
		}
	}

	private float CalcVelocityChangeBoost()
	{
		float magnitude = m_state.CurrentVelocity.magnitude;
		float magnitude2 = m_state.TargetVelocity.magnitude;
		float num = Mathf.Max(magnitude, magnitude2);
		if (num < 0.01f)
		{
			return 1f;
		}
		float t = Mathf.Clamp01((m_state.CurrentVelocity - m_state.TargetVelocity).magnitude / num);
		return Mathf.Lerp(1f, 2.5f, t);
	}

	private void RotationPipeline(float deltaTime)
	{
		float num = ((AngularVelocity != 0f) ? AngularVelocity : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity));
		if (m_state.CurrentRotation != m_state.TargetRotation)
		{
			Quaternion identity = Quaternion.identity;
			identity = ((!(m_state.CurrentRotation == Quaternion.identity)) ? m_state.CurrentRotation : Quaternion.LookRotation(m_entity.GetEntity<AliveEntity>().transform.forward));
			float t = 1f - Mathf.Exp((0f - num) * deltaTime);
			m_state.CurrentRotation = Quaternion.Slerp(identity, m_state.TargetRotation, t);
		}
	}
}
