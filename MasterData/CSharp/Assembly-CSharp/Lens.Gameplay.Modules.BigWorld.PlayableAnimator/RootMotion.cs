using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class RootMotion
{
	public bool loop;

	public float averageSpeed;

	public Vector3 speed;

	public float duration;

	public bool hasPositionRecord;

	public AnimationCurve positionCurveX;

	public AnimationCurve positionCurveY;

	public AnimationCurve positionCurveZ;

	public bool hasRotateRecord;

	public bool useQuaternion;

	public AnimationCurve rotateCurveX;

	public AnimationCurve rotateCurveY;

	public AnimationCurve rotateCurveZ;

	public AnimationCurve rotateCurveW;

	public Quaternion startRotation;

	private Vector3 m_v3Result;

	private Vector3 EvaluatePositionAtTime(float time)
	{
		return new Vector3(positionCurveX.Evaluate(time), positionCurveY.Evaluate(time), positionCurveZ.Evaluate(time));
	}

	private Quaternion EvaluateRotationAtTime(float time)
	{
		if (useQuaternion)
		{
			return new Quaternion(rotateCurveX.Evaluate(time), rotateCurveY.Evaluate(time), rotateCurveZ.Evaluate(time), rotateCurveW.Evaluate(time));
		}
		return Quaternion.Euler(rotateCurveX.Evaluate(time), rotateCurveY.Evaluate(time), rotateCurveZ.Evaluate(time));
	}

	public Vector3 DeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		if (!hasPositionRecord || deltaTime == 0f)
		{
			return Vector3.zero;
		}
		if (loop)
		{
			time %= duration;
		}
		if (time >= duration)
		{
			return Vector3.zero;
		}
		float num = time + deltaTime;
		if (num > duration)
		{
			float num2 = num - duration;
			if (loop)
			{
				if (num > duration + duration)
				{
					m_v3Result = EvaluatePositionAtTime(duration) - EvaluatePositionAtTime(time) + MathF.Floor(num2 / duration) * (EvaluatePositionAtTime(duration) - EvaluatePositionAtTime(0f)) + EvaluatePositionAtTime(num2 % duration) - EvaluatePositionAtTime(0f);
					if (needIdentity)
					{
						m_v3Result = startRotation * m_v3Result;
					}
					return m_v3Result;
				}
				m_v3Result = EvaluatePositionAtTime(duration) - EvaluatePositionAtTime(time) + EvaluatePositionAtTime(num2) - EvaluatePositionAtTime(0f);
				if (needIdentity)
				{
					m_v3Result = startRotation * m_v3Result;
				}
				return m_v3Result;
			}
			m_v3Result = EvaluatePositionAtTime(duration) - EvaluatePositionAtTime(time);
			if (needIdentity)
			{
				m_v3Result = startRotation * m_v3Result;
			}
			return m_v3Result * deltaTime;
		}
		m_v3Result = EvaluatePositionAtTime(num) - EvaluatePositionAtTime(time);
		if (needIdentity)
		{
			m_v3Result = startRotation * m_v3Result;
		}
		return m_v3Result;
	}

	public Vector3 DeltaVelocity(float time, float deltaTime, bool needIdentity)
	{
		if (!hasPositionRecord || deltaTime == 0f)
		{
			return Vector3.zero;
		}
		if (loop)
		{
			time %= duration;
		}
		if (time >= duration)
		{
			return Vector3.zero;
		}
		float num = time + deltaTime;
		if (num > duration)
		{
			if (loop)
			{
				m_v3Result = (EvaluatePositionAtTime(duration) - EvaluatePositionAtTime(time) + EvaluatePositionAtTime(num - duration) - EvaluatePositionAtTime(0f)) / deltaTime;
				if (needIdentity)
				{
					m_v3Result = startRotation * m_v3Result;
				}
				return m_v3Result;
			}
			m_v3Result = (EvaluatePositionAtTime(duration) - EvaluatePositionAtTime(time)) / (duration - time);
			if (needIdentity)
			{
				m_v3Result = startRotation * m_v3Result;
			}
			return m_v3Result;
		}
		m_v3Result = (EvaluatePositionAtTime(num) - EvaluatePositionAtTime(time)) / deltaTime;
		if (needIdentity)
		{
			m_v3Result = startRotation * m_v3Result;
		}
		return m_v3Result;
	}

	public Quaternion DeltaRotation(float time, float deltaTime)
	{
		if (!hasRotateRecord || deltaTime == 0f)
		{
			return Quaternion.identity;
		}
		if (loop)
		{
			time %= duration;
		}
		if (time < duration)
		{
			float num = time + deltaTime;
			if (num > duration)
			{
				return Quaternion.Inverse(EvaluateRotationAtTime(time)) * EvaluateRotationAtTime(duration) * (loop ? (Quaternion.Inverse(EvaluateRotationAtTime(0f)) * EvaluateRotationAtTime(num - duration)) : Quaternion.identity);
			}
			return Quaternion.Inverse(EvaluateRotationAtTime(time)) * EvaluateRotationAtTime(num);
		}
		return Quaternion.identity;
	}

	public RootMotion DeepCopy()
	{
		return new RootMotion
		{
			loop = loop,
			averageSpeed = averageSpeed,
			duration = duration,
			hasPositionRecord = hasPositionRecord,
			positionCurveX = positionCurveX,
			positionCurveY = positionCurveY,
			positionCurveZ = positionCurveZ,
			hasRotateRecord = hasRotateRecord,
			useQuaternion = useQuaternion,
			rotateCurveX = rotateCurveX,
			rotateCurveY = rotateCurveY,
			rotateCurveZ = rotateCurveZ,
			rotateCurveW = rotateCurveW,
			startRotation = startRotation
		};
	}
}
