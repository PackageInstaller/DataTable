using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitMovePostPipeline : BaseMovePostPipeline
{
	private Vector3 m_PreciseCorrectionReverseDiffVector;

	private float m_PreciseCorrectionStartTime;

	private float m_PreciseCorrectionEndTime;

	private float m_RecordedCrossValue;

	private float m_RecordedCrossTime;

	private TDUnit m_CachedUnitConfig;

	private TDUnit UnitConfig
	{
		get
		{
			if (m_CachedUnitConfig == null && Owner != null)
			{
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(Owner.SpawnerId);
				if (data != null)
				{
					m_CachedUnitConfig = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId);
				}
			}
			return m_CachedUnitConfig;
		}
	}

	public override void PostPipeLine(UnitMoveState state, float deltaTime)
	{
		if (state.TargetDirection == Vector3.zero)
		{
			Quaternion logicRotation = Owner.logicRotation;
			state.TargetDirection = logicRotation * Vector3.forward;
			state.TargetRotation = logicRotation;
			state.TargetSpeed = 0f;
			state.TargetVelocity = Vector3.zero;
		}
		MoveDirectionPipeline(state, deltaTime);
		MoveSpeedPipeline(state, deltaTime);
		DeadCircleProcess(state, deltaTime);
		RotationPipeline(state, deltaTime);
		MoveVelocityPipeline(state, deltaTime);
		PrecisePosCorrection(state, deltaTime);
	}

	private void MoveDirectionPipeline(UnitMoveState state, float deltaTime)
	{
		float time = Time.time;
		if (time - m_RecordedCrossTime < 0.4f)
		{
			if (Vector3.Cross(state.CurrentDirection, state.TargetDirection).y * m_RecordedCrossValue < 0f)
			{
				state.TargetDirection = state.CurrentDirection;
				return;
			}
		}
		else
		{
			m_RecordedCrossValue = Vector3.Cross(state.CurrentDirection, state.TargetDirection).y;
			m_RecordedCrossTime = time;
		}
		float f;
		if (DirChangeSlerpTime != 0f)
		{
			f = DirChangeSlerpTime;
		}
		else
		{
			f = ((UnitConfig != null) ? ((float)UnitConfig.moveDirAngularVelocity) : 10f);
		}
		f = Mathf.Abs(f) * deltaTime;
		f = 1f - Mathf.Exp(0f - f);
		if (Vector3.Dot(state.CurrentDirection, state.TargetDirection) < 0.99999f)
		{
			state.CurrentDirection = Vector3.Slerp(state.CurrentDirection, state.TargetDirection, f);
		}
		else
		{
			state.CurrentDirection = state.TargetDirection;
		}
		state.CurrentDirection = state.CurrentDirection.normalized;
	}

	private void MoveSpeedPipeline(UnitMoveState state, float deltaTime)
	{
		float num;
		if (SpeedAcceleration != 0f)
		{
			num = SpeedAcceleration;
		}
		else
		{
			num = ((UnitConfig != null) ? UnitConfig.moveSpeedAcceleration : 10f);
		}
		if (state.CurrentSpeed < state.TargetSpeed)
		{
			state.CurrentSpeed += num * deltaTime;
			state.CurrentSpeed = Mathf.Min(state.CurrentSpeed, state.TargetSpeed);
		}
		else if (state.CurrentSpeed > state.TargetSpeed)
		{
			state.CurrentSpeed -= num * deltaTime;
			state.CurrentSpeed = Mathf.Max(state.CurrentSpeed, state.TargetSpeed);
		}
	}

	private void MoveVelocityPipeline(UnitMoveState state, float deltaTime)
	{
		state.CurrentVelocity = state.CurrentDirection * state.CurrentSpeed;
	}

	private void DeadCircleProcess(UnitMoveState state, float deltaTime)
	{
		if (!(state.EndOfPath == Vector3.zero) && MovementUtility.CheckMoveForwardDeadCircle(Owner.GetCurrentPos(), state.EndOfPath, state.CurrentDirection, state.TargetDirection, state.CurrentSpeed))
		{
			state.CurrentDirection = state.TargetDirection;
		}
	}

	private void RotationPipeline(UnitMoveState state, float deltaTime)
	{
		Vector3 vector = state.CurrentDirection.toXZ();
		if (!(vector == Vector3.zero))
		{
			Quaternion quaternion = Quaternion.LookRotation(vector);
			float f;
			if (AngularVelocity != 0f)
			{
				f = AngularVelocity;
			}
			else
			{
				f = ((UnitConfig != null) ? ((float)UnitConfig.rotationAngularVelocity) : 360f);
			}
			float num = Mathf.Clamp(Quaternion.Dot(state.CurrentRotation, quaternion), -1f, 1f);
			if (num < 0.99999f)
			{
				float num2 = Mathf.Abs(f);
				float num3 = Mathf.Abs(Mathf.Acos(num) * 57.29578f);
				float t = Mathf.Clamp(num2 * deltaTime / num3, 0f, 1f);
				state.CurrentRotation = Quaternion.Slerp(state.CurrentRotation, quaternion, t);
			}
			else
			{
				state.CurrentRotation = quaternion;
			}
			state.CurrentRotation = state.CurrentRotation.normalized;
		}
	}

	private void PrecisePosCorrection(UnitMoveState state, float deltaTime)
	{
		if (!requirePreciseDestination)
		{
			return;
		}
		switch (precisePosCorrectionState)
		{
		case EPrecisePosCorrectionState.NotStarted:
		{
			Vector3 preciseCorrectionReverseDiffVector = Owner.GetCurrentPos() - precisePosCorrectionTarget;
			if (preciseCorrectionReverseDiffVector.magnitude <= precisePosCorrectionDistance || 2f * preciseCorrectionReverseDiffVector.magnitude <= state.CurrentSpeed * precisePosCorrectionDuration)
			{
				float num3 = ((state.CurrentSpeed < 0.01f) ? precisePosCorrectionDuration : Mathf.Min(precisePosCorrectionDuration, 2f * preciseCorrectionReverseDiffVector.magnitude / state.CurrentSpeed));
				precisePosCorrectionState = EPrecisePosCorrectionState.InProgress;
				m_PreciseCorrectionReverseDiffVector = preciseCorrectionReverseDiffVector;
				m_PreciseCorrectionStartTime = Time.time;
				m_PreciseCorrectionEndTime = m_PreciseCorrectionStartTime + num3;
			}
			break;
		}
		case EPrecisePosCorrectionState.InProgress:
		{
			Vector3 currentPos = Owner.GetCurrentPos();
			float time = Time.time;
			if (time >= m_PreciseCorrectionEndTime || (double)(currentPos - precisePosCorrectionTarget).sqrMagnitude <= 0.0001)
			{
				precisePosCorrectionState = EPrecisePosCorrectionState.Finished;
				Owner.SetCurrentPos(precisePosCorrectionTarget);
				state.CurrentVelocity = Vector3.zero;
				state.CurrentDirection = Owner.logicRotation * Vector3.forward;
			}
			else
			{
				float num = Mathf.InverseLerp(m_PreciseCorrectionStartTime, m_PreciseCorrectionEndTime, time);
				float num2 = 1f - num;
				Vector3 b = (precisePosCorrectionTarget + m_PreciseCorrectionReverseDiffVector * num2 * num2 - currentPos) / deltaTime;
				state.CurrentVelocity = Vector3.LerpUnclamped(state.CurrentVelocity, b, precisePosCorrectionCurve.Evaluate(num));
				state.CurrentDirection = (((double)state.CurrentVelocity.sqrMagnitude > 1E-06) ? state.CurrentVelocity.normalized : (Owner.logicRotation * Vector3.forward));
			}
			break;
		}
		}
	}
}
