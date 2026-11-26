using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class AirMovePipeline : MovePostPipeline
{
	private ECornerTurMode? m_CornerTurnMode;

	private float? m_CornerTurnAngleCos;

	private float? m_CornerTurnMaxSpeed;

	private ESteeringTureMode? m_SteeringTureMode;

	private Vector3? m_PrecicePosCorrectionTarget;

	private float? m_PrecisePosCorrectionDistance;

	private float? m_PrecisePosCorrectionDuration;

	private AnimationCurve m_PrecisePosCorrectionCurve;

	private Vector3 m_PreciseCorrectionReverseDiffVector;

	private float m_PreciseCorrectionStartTime;

	private float m_PreciseCorrectionEndTime;

	private DoMoveState m_State;

	private ESteeringTureMode SteeringTureMode => m_PipelineParams.GetValueOrDefault("steeringTureMode", ESteeringTureMode.ModVelSeparated);

	private float ModTurnSpeed
	{
		get
		{
			if (AngularVelocity == 0f)
			{
				return m_entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity;
			}
			return AngularVelocity;
		}
	}

	private float VelDirChangeLerp
	{
		get
		{
			if (DirChangeSlerpTime == 0f)
			{
				return m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity;
			}
			return DirChangeSlerpTime;
		}
	}

	private ECornerTurMode cornerTurnMode
	{
		get
		{
			ECornerTurMode valueOrDefault = m_CornerTurnMode.GetValueOrDefault();
			if (!m_CornerTurnMode.HasValue)
			{
				valueOrDefault = m_PipelineParams.GetValueOrDefault("conerTurnMode", ECornerTurMode.SpeedDown);
				m_CornerTurnMode = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private float cornerTurnAngleCos
	{
		get
		{
			float valueOrDefault = m_CornerTurnAngleCos.GetValueOrDefault();
			if (!m_CornerTurnAngleCos.HasValue)
			{
				valueOrDefault = Mathf.Cos(m_PipelineParams.GetValueOrDefault("conerTurnAngle", 90f));
				m_CornerTurnAngleCos = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private float cornerTurnMaxSpeed
	{
		get
		{
			float valueOrDefault = m_CornerTurnMaxSpeed.GetValueOrDefault();
			if (!m_CornerTurnMaxSpeed.HasValue)
			{
				valueOrDefault = m_PipelineParams.GetValueOrDefault("cornerturnMaxSpeedRatio", 0.6f) * m_State.TargetSpeed;
				m_CornerTurnMaxSpeed = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private ESteeringTureMode steeringTureMode
	{
		get
		{
			ESteeringTureMode valueOrDefault = m_SteeringTureMode.GetValueOrDefault();
			if (!m_SteeringTureMode.HasValue)
			{
				valueOrDefault = m_PipelineParams.GetValueOrDefault("steeringTureMode", ESteeringTureMode.ModVelSeparated);
				m_SteeringTureMode = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private float m_ModTurnSpeed
	{
		get
		{
			if (AngularVelocity == 0f)
			{
				return m_entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity;
			}
			return AngularVelocity;
		}
	}

	private Vector3 precisePosCorrectionTarget
	{
		get
		{
			Vector3 valueOrDefault = m_PrecicePosCorrectionTarget.GetValueOrDefault();
			if (!m_PrecicePosCorrectionTarget.HasValue)
			{
				valueOrDefault = m_PipelineParams.GetValueOrDefault("precisePosCorrectionTarget", Vector3.zero);
				m_PrecicePosCorrectionTarget = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private float precisePosCorrectionDistance
	{
		get
		{
			float valueOrDefault = m_PrecisePosCorrectionDistance.GetValueOrDefault();
			if (!m_PrecisePosCorrectionDistance.HasValue)
			{
				valueOrDefault = m_PipelineParams.GetValueOrDefault("precisePosCorrectionDistance", 0f);
				m_PrecisePosCorrectionDistance = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private float precisePosCorrectionDuration
	{
		get
		{
			float valueOrDefault = m_PrecisePosCorrectionDuration.GetValueOrDefault();
			if (!m_PrecisePosCorrectionDuration.HasValue)
			{
				valueOrDefault = m_PipelineParams.GetValueOrDefault("precisePosCorrectionDuration", 0f);
				m_PrecisePosCorrectionDuration = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private AnimationCurve precisePosCorrectionCurve => m_PrecisePosCorrectionCurve ?? (m_PrecisePosCorrectionCurve = m_PipelineParams.GetValueOrDefault<AnimationCurve>("precisePosCorrectionCurve", null));

	protected override void OnInit()
	{
		base.OnInit();
		m_SteeringTureMode = null;
		m_CornerTurnMode = null;
		m_CornerTurnAngleCos = null;
		m_CornerTurnMaxSpeed = null;
		ResetPreciseCorrection();
	}

	public override void ResetParams()
	{
		base.ResetParams();
		m_SteeringTureMode = null;
		m_CornerTurnMode = null;
		m_CornerTurnAngleCos = null;
		m_CornerTurnMaxSpeed = null;
		ResetPreciseCorrection();
	}

	public override void ResetPreciseCorrection()
	{
		base.ResetPreciseCorrection();
		m_PrecicePosCorrectionTarget = null;
		m_PrecisePosCorrectionDistance = null;
		m_PrecisePosCorrectionDuration = null;
		m_PrecisePosCorrectionCurve = null;
	}

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_State = state;
		if (state.TargetDirection == Vector3.zero)
		{
			state.TargetDirection = m_entity.GetEntity<AliveEntity>().transform.forward;
			state.TargetRotation = m_entity.GetEntity<AliveEntity>().transform.rotation;
			state.TargetSpeed = 0f;
			state.TargetVelocity = Vector3.zero;
		}
		if (state.CurrentDirection == Vector3.zero)
		{
			state.CurrentDirection = m_entity.GetEntity<AliveEntity>().transform.forward;
			state.CurrentRotation = m_entity.GetEntity<AliveEntity>().transform.rotation;
		}
		if (Vector3.Dot(m_State.CurrentRotation * Vector3.forward, m_State.TargetDirection) < cornerTurnAngleCos && cornerTurnMode != ECornerTurMode.None)
		{
			CornerTurnPipeline(deltaTime);
			DeadCirleProcess(deltaTime);
			MoveVelocityPipeline(deltaTime);
			PrecisePosCorrection(deltaTime);
		}
		else
		{
			MoveDirectionPipeline(deltaTime);
			RotationPipeline(deltaTime);
			MoveSpeedPipeline(deltaTime);
			DeadCirleProcess(deltaTime);
			MoveVelocityPipeline(deltaTime);
			PrecisePosCorrection(deltaTime);
		}
	}

	private void MoveDirectionPipeline(float deltaTime)
	{
		float num = Mathf.Abs(VelDirChangeLerp) * deltaTime;
		num = 1f - Mathf.Exp(0f - num);
		if (Vector3.Dot(m_State.CurrentDirection, m_State.TargetDirection) < 0.99999f)
		{
			m_State.CurrentDirection = Vector3.Slerp(m_State.CurrentDirection, m_State.TargetDirection, num);
		}
		else
		{
			m_State.CurrentDirection = m_State.TargetDirection;
		}
		m_State.CurrentDirection = m_State.CurrentDirection.normalized;
	}

	private void MoveSpeedPipeline(float deltaTime)
	{
		float num = ((SpeedAcceleration != 0f) ? SpeedAcceleration : m_entity.GetEntity<AliveEntity>().data.unitConfig.moveSpeedAcceleration);
		if (m_State.CurrentSpeed < m_State.TargetSpeed)
		{
			m_State.CurrentSpeed += num * deltaTime;
			m_State.CurrentSpeed = MyMath.Min(m_State.CurrentSpeed, m_State.TargetSpeed);
		}
		else if (m_State.CurrentSpeed > m_State.TargetSpeed)
		{
			m_State.CurrentSpeed -= num * deltaTime;
			m_State.CurrentSpeed = MyMath.Max(m_State.CurrentSpeed, m_State.TargetSpeed);
		}
	}

	private void MoveVelocityPipeline(float deltaTime)
	{
		m_State.CurrentVelocity = m_State.CurrentDirection * m_State.CurrentSpeed;
	}

	private void RotationPipeline(float deltaTime)
	{
		switch (SteeringTureMode)
		{
		case ESteeringTureMode.Immediately:
		{
			Vector3 normalized = m_State.TargetDirection.normalized;
			Quaternion currentRotation = Quaternion.identity;
			if (normalized != Vector3.zero)
			{
				currentRotation = Quaternion.LookRotation(normalized.toXZ());
			}
			m_State.CurrentRotation = currentRotation;
			break;
		}
		case ESteeringTureMode.ModVelSeparated:
		{
			Quaternion identity = Quaternion.identity;
			if (m_State.CurrentDirection != Vector3.zero)
			{
				identity = Quaternion.LookRotation(m_State.CurrentDirection.toXZ());
				float num = Mathf.Clamp(Quaternion.Dot(m_State.CurrentRotation, identity), -1f, 1f);
				if (num < 0.99999f)
				{
					float num2 = Mathf.Abs(ModTurnSpeed);
					float num3 = Mathf.Abs(Mathf.Acos(num) * 180f / MathF.PI);
					float t = Mathf.Clamp(num2 * deltaTime / num3, 0f, 1f);
					m_State.CurrentRotation = Quaternion.Slerp(m_State.CurrentRotation, identity, t);
				}
				else
				{
					m_State.CurrentRotation = identity;
				}
				break;
			}
			return;
		}
		case ESteeringTureMode.ModVelAligned:
			m_State.CurrentRotation = Quaternion.LookRotation(m_State.CurrentDirection.toXZ());
			break;
		}
		m_State.CurrentRotation = m_State.CurrentRotation.normalized;
	}

	private void CornerTurnPipeline(float deltaTime)
	{
		switch (cornerTurnMode)
		{
		case ECornerTurMode.StayAndTurn:
			m_State.CurrentDirection = m_State.TargetDirection;
			RotationPipeline(deltaTime);
			if (m_State.CurrentSpeed > 0f)
			{
				float num2 = ((SpeedAcceleration != 0f) ? SpeedAcceleration : m_entity.GetEntity<AliveEntity>().data.unitConfig.moveSpeedAcceleration);
				m_State.CurrentSpeed -= num2 * deltaTime;
				m_State.CurrentSpeed = MyMath.Max(m_State.CurrentSpeed, 0);
			}
			break;
		case ECornerTurMode.SpeedDown:
		{
			MoveDirectionPipeline(deltaTime);
			RotationPipeline(deltaTime);
			float num = ((SpeedAcceleration != 0f) ? SpeedAcceleration : m_entity.GetEntity<AliveEntity>().data.unitConfig.moveSpeedAcceleration);
			if (m_State.CurrentSpeed < cornerTurnMaxSpeed)
			{
				m_State.CurrentSpeed += num * deltaTime;
				m_State.CurrentSpeed = MyMath.Min(m_State.CurrentSpeed, cornerTurnMaxSpeed);
			}
			else if (m_State.CurrentSpeed > cornerTurnMaxSpeed)
			{
				m_State.CurrentSpeed -= num * deltaTime;
				m_State.CurrentSpeed = MyMath.Max(m_State.CurrentSpeed, cornerTurnMaxSpeed);
			}
			break;
		}
		}
	}

	private void DeadCirleProcess(float deltaTime)
	{
		ESteeringTureMode eSteeringTureMode = steeringTureMode;
		if (eSteeringTureMode == ESteeringTureMode.ModVelSeparated)
		{
			if (MovementUtility.CheckMoveForwardDeadCircle(m_entity.GetEntity<AliveEntity>().transform.position, m_State.Destination, m_State.CurrentDirection, m_State.TargetDirection, m_State.CurrentSpeed))
			{
				m_State.CurrentDirection = m_State.TargetDirection;
			}
			return;
		}
		float angleSpeed = m_ModTurnSpeed * (MathF.PI / 180f);
		if (eSteeringTureMode != ESteeringTureMode.Immediately && MovementUtility.CheckMoveForwardDeadCircle(m_entity.GetEntity<AliveEntity>().transform.position, m_State.Destination, m_State.CurrentSpeed, angleSpeed))
		{
			m_State.CurrentDirection = m_State.TargetDirection;
		}
	}

	private void PrecisePosCorrection(float deltaTime)
	{
		if (!requirePreciseDestination)
		{
			return;
		}
		switch (precisePosCorrectionState)
		{
		case EPrecisePosCorrectionState.NotStarted:
		{
			Vector3 preciseCorrectionReverseDiffVector = m_entity.GetEntity<AliveEntity>().transform.position - precisePosCorrectionTarget;
			float magnitude = preciseCorrectionReverseDiffVector.magnitude;
			if (magnitude <= precisePosCorrectionDistance || 2f * magnitude <= m_State.CurrentSpeed * precisePosCorrectionDuration)
			{
				float num3 = ((m_State.CurrentSpeed < 0.01f) ? precisePosCorrectionDuration : Mathf.Min(precisePosCorrectionDuration, 2f * magnitude / m_State.CurrentSpeed));
				precisePosCorrectionState = EPrecisePosCorrectionState.InProgress;
				m_PreciseCorrectionReverseDiffVector = preciseCorrectionReverseDiffVector;
				m_PreciseCorrectionStartTime = Time.time;
				m_PreciseCorrectionEndTime = m_PreciseCorrectionStartTime + num3;
			}
			break;
		}
		case EPrecisePosCorrectionState.InProgress:
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			Vector3 position = entity.transform.position;
			float time = Time.time;
			if (time >= m_PreciseCorrectionEndTime || (double)(position - precisePosCorrectionTarget).sqrMagnitude <= 0.0001)
			{
				precisePosCorrectionState = EPrecisePosCorrectionState.Finished;
				entity.SetPosition(precisePosCorrectionTarget, forceMovement: true);
				m_State.CurrentVelocity = Vector3.zero;
				m_State.CurrentDirection = entity.transform.forward;
			}
			else
			{
				float num = Mathf.InverseLerp(m_PreciseCorrectionStartTime, m_PreciseCorrectionEndTime, time);
				float num2 = 1f - num;
				Vector3 b = (precisePosCorrectionTarget + m_PreciseCorrectionReverseDiffVector * num2 * num2 - position) / deltaTime;
				m_State.CurrentVelocity = Vector3.LerpUnclamped(m_State.CurrentVelocity, b, precisePosCorrectionCurve.Evaluate(num));
				m_State.CurrentDirection = (((double)m_State.CurrentVelocity.sqrMagnitude > 1E-06) ? m_State.CurrentVelocity.normalized : entity.transform.forward);
			}
			break;
		}
		}
	}
}
