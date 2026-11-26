using System;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletSurroundMove : BulletBaseMove
{
	private Matrix4x4 m_targetLocalToWorldCenter;

	private Vector3 m_currentPosition;

	private Quaternion m_currentRotation;

	private Vector3 m_currentVelocity;

	private Vector3 m_orbitCenter;

	private Vector3 m_orbitNormal;

	private Vector3 m_entryPoint;

	private Vector3 m_tangentDirection;

	private float m_currentApproachTime;

	private bool m_isApproaching;

	private bool m_isOrbiting;

	private bool m_clockwise = true;

	private Vector3 arcStartPosition;

	private float m_startSpeed;

	private float m_acceleration;

	private float m_curveLength;

	private Vector3 m_hermiteStartTangent;

	private Vector3 m_hermiteEndTangent;

	private int m_candidatePoints = 12;

	private float m_pathAlignmentWeight = 1.5f;

	private float m_frontBias = 0.2f;

	private float m_lastT;

	private Vector3 m_lastCenter;

	private float m_entryAngle;

	private float m_elapsedTime;

	private float currentOrbitAngle;

	private Vector3 m_localOrbitReferenceVector;

	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		m_bulletMoveAgent.SetPosition(bulletMoveData.bornPosition);
		m_bulletMoveAgent.SetRotation(bulletMoveData.bornRotation);
		m_clockwise = m_bulletMoveData.surroundRotationDir == BulletConfig.ESurroundRotationDir.Clockwise;
		m_currentPosition = bulletMoveData.bornPosition;
		m_currentRotation = bulletMoveData.bornRotation;
		m_currentVelocity = bulletMoveData.bornDir.normalized;
		m_startSpeed = m_bulletMoveData.curSpeed(0f);
		m_lastT = 0f;
		m_curveLength = 0f;
		m_elapsedTime = 0f;
		UpdateSurroundCenter();
		ModifyBornDir();
		m_lastCenter = m_orbitCenter;
		if (CheckIfAlreadyInOrbit())
		{
			m_isOrbiting = true;
			m_isApproaching = false;
			InitializeOrbitPosition();
		}
		else
		{
			StartApproach();
		}
	}

	private void ModifyBornDir()
	{
		if (m_bulletMoveData.bornToSurroundDir)
		{
			Vector3 normalized = (m_orbitCenter - m_currentPosition).normalized;
			m_currentVelocity = (m_clockwise ? Vector3.Cross(normalized, m_orbitNormal) : Vector3.Cross(m_orbitNormal, normalized)).normalized;
			if (Macro.displayCollisionCheckBox || !Application.isPlaying)
			{
				Debug.DrawLine(m_currentPosition, m_currentPosition + m_currentVelocity * 0.5f, Color.red, 5f);
			}
		}
	}

	private float CalculateArcLength(float t0, float t1, int segments, Vector3 start, Vector3 end)
	{
		float num = 0f;
		Vector3 a = CalculateArcPoint(start, end, t0);
		for (int i = 1; i <= segments; i++)
		{
			float t2 = t0 + (t1 - t0) * (float)i / (float)segments;
			Vector3 vector = CalculateArcPoint(start, end, t2);
			num += Vector3.Distance(a, vector);
			a = vector;
		}
		return num;
	}

	private void StartApproach()
	{
		SelectEntryPoint();
		m_isApproaching = true;
		m_isOrbiting = false;
		arcStartPosition = m_currentPosition;
		m_curveLength = CalculateArcLength(0f, 1f, 100, arcStartPosition, m_entryPoint);
		m_currentApproachTime = CalculateMotionParameters(m_curveLength);
		m_elapsedTime = 0f;
		CalculateOptimizedTangents();
	}

	private float CalculateMotionParameters(float curveLength)
	{
		float num = 0f;
		if (Mathf.Approximately(curveLength, 0f))
		{
			m_acceleration = 0f;
			return 0f;
		}
		m_acceleration = (CircleSpeed() * CircleSpeed() - m_startSpeed * m_startSpeed) / (2f * curveLength);
		if (Mathf.Approximately(m_acceleration, 0f))
		{
			num = curveLength / ((m_startSpeed + CircleSpeed()) / 2f);
		}
		else
		{
			num = (CircleSpeed() - m_startSpeed) / m_acceleration;
			if (num < 0f)
			{
				num = Mathf.Abs(num);
			}
		}
		return num;
	}

	private Vector3 CalculateArcPoint(Vector3 start, Vector3 end, float t)
	{
		float num = t * t;
		float num2 = num * t;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = num2 - 2f * num + t;
		float num5 = -2f * num2 + 3f * num;
		float num6 = num2 - num;
		return num3 * start + num4 * m_hermiteStartTangent + num5 * end + num6 * m_hermiteEndTangent;
	}

	private Vector3 CalculateArcTangent(float t)
	{
		float num = t * t;
		float num2 = 6f * num - 6f * t;
		float num3 = 3f * num - 4f * t + 1f;
		float num4 = -6f * num + 6f * t;
		float num5 = 3f * num - 2f * t;
		return (num2 * arcStartPosition + num3 * m_hermiteStartTangent + num4 * m_entryPoint + num5 * m_hermiteEndTangent).normalized;
	}

	private bool CheckIfAlreadyInOrbit()
	{
		m_orbitCenter = m_targetLocalToWorldCenter.GetPosition();
		Vector3 vector = m_orbitCenter - m_currentPosition;
		bool flag = Mathf.Abs(vector.magnitude - m_bulletMoveData.surroundRadius) < m_bulletMoveData.surroundRadius * 0.1f;
		Vector3 normalized = vector.normalized;
		bool flag2 = Mathf.Abs(Vector3.Dot(rhs: Vector3.Cross(normalized, m_orbitNormal), lhs: m_targetLocalToWorldCenter * Vector3.up)) < 0.1f;
		Vector3 vector2 = (m_clockwise ? Vector3.Cross(normalized, m_orbitNormal) : Vector3.Cross(m_orbitNormal, normalized));
		bool flag3 = Vector3.Angle(m_currentVelocity.normalized, vector2.normalized) < 5f;
		return flag & flag2 & flag3;
	}

	private void SelectEntryPoint()
	{
		Vector3 normalized = Vector3.ProjectOnPlane(m_currentVelocity, m_orbitNormal).normalized;
		float num = float.MinValue;
		float entryAngle = 0f;
		Vector3 entryPoint = Vector3.zero;
		Vector3 tangentDirection = Vector3.zero;
		for (int i = 0; i < m_candidatePoints; i++)
		{
			float num2 = (float)i * (360f / (float)m_candidatePoints);
			float f = num2 * (MathF.PI / 180f);
			Vector3 vector = new Vector3(Mathf.Cos(f) * m_bulletMoveData.surroundRadius, Mathf.Sin(f) * m_bulletMoveData.surroundRadius, 0f);
			vector = Quaternion.FromToRotation(Vector3.forward, m_bulletMoveData.curRotationAxis) * vector;
			Vector3 vector2 = m_targetLocalToWorldCenter.MultiplyPoint(vector);
			Vector3 normalized2 = (vector2 - m_currentPosition).normalized;
			float num3 = Vector3.Angle(normalized, normalized2);
			float num4 = Mathf.Clamp01(1f - num3 / 90f);
			Vector3 normalized3 = (m_orbitCenter - vector2).normalized;
			Vector3 normalized4 = (m_clockwise ? Vector3.Cross(normalized3, m_orbitNormal) : Vector3.Cross(m_orbitNormal, normalized3)).normalized;
			float num5 = Vector3.Angle(normalized, normalized4);
			float num6 = Mathf.Clamp01(1f - num5 / 90f);
			float num7 = Mathf.Clamp01(Vector3.Dot(normalized2, normalized4) * 2f);
			float num8 = Vector3.Distance(m_currentPosition, vector2);
			float num9 = Mathf.Clamp01(1f - num8 / (m_bulletMoveData.surroundRadius * 5f));
			float num10 = num4 * m_frontBias + num6 * 1f + num7 * m_pathAlignmentWeight + num9 * 0.5f;
			if (num10 > num)
			{
				num = num10;
				entryAngle = num2;
				entryPoint = vector2;
				tangentDirection = normalized4;
			}
		}
		m_entryAngle = entryAngle;
		m_entryPoint = entryPoint;
		UpdateEntryPointFromAngle();
		m_tangentDirection = tangentDirection;
	}

	private void UpdateEntryPointFromAngle()
	{
		float f = m_entryAngle * (MathF.PI / 180f);
		Vector3 vector = new Vector3(Mathf.Cos(f) * m_bulletMoveData.surroundRadius, Mathf.Sin(f) * m_bulletMoveData.surroundRadius, 0f);
		vector = Quaternion.FromToRotation(Vector3.forward, m_bulletMoveData.curRotationAxis) * vector;
		m_entryPoint = m_targetLocalToWorldCenter.MultiplyPoint(vector);
	}

	private Vector3 PredictEntryPoint()
	{
		Vector3 vector = PredictTargetPosition();
		float num = Vector3.Angle(m_orbitNormal, m_targetLocalToWorldCenter.MultiplyVector(m_bulletMoveData.curRotationAxis));
		float f = (m_entryAngle + num) * (MathF.PI / 180f);
		Vector3 vector2 = new Vector3(Mathf.Cos(f) * m_bulletMoveData.surroundRadius, Mathf.Sin(f) * m_bulletMoveData.surroundRadius, 0f);
		vector2 = Quaternion.FromToRotation(Vector3.forward, m_bulletMoveData.curRotationAxis) * vector2;
		return m_targetLocalToWorldCenter.MultiplyPoint(vector2) + (vector - m_orbitCenter);
	}

	private Vector3 PredictTargetPosition()
	{
		return m_targetLocalToWorldCenter.GetPosition();
	}

	private void CalculateOptimizedTangents()
	{
		float magnitude = (m_entryPoint - m_currentPosition).magnitude;
		m_hermiteStartTangent = m_currentVelocity.normalized;
		m_hermiteEndTangent = m_tangentDirection;
		magnitude *= 0.7f;
		m_hermiteStartTangent *= magnitude;
		m_hermiteEndTangent *= magnitude;
	}

	private float CircleSpeed()
	{
		return MathF.PI / 180f * m_bulletMoveData.curAngularSpeed(m_bulletMoveData.curMoveLifeTime) * m_bulletMoveData.surroundRadius;
	}

	private float CalculateDisplacementAtTime(float time)
	{
		if (Mathf.Approximately(m_acceleration, 0f))
		{
			return m_startSpeed * time;
		}
		return m_startSpeed * time + 0.5f * m_acceleration * time * time;
	}

	private float FindTForDisplacement(float targetDisplacement, Vector3 start, Vector3 end)
	{
		targetDisplacement = Mathf.Clamp(targetDisplacement, 0f, m_curveLength);
		float num = m_lastT;
		float num2 = 1f;
		float num3 = (num + num2) / 2f;
		float result = num3;
		for (int i = 0; i < 10; i++)
		{
			float num4 = CalculateArcLength(0f, num3, 20, start, end);
			if (Mathf.Abs(num4 - targetDisplacement) < 0.001f * m_curveLength)
			{
				return num3;
			}
			if (num4 < targetDisplacement)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
			result = num3;
			num3 = (num + num2) / 2f;
		}
		return result;
	}

	private void UpdateApproach(float deltaTime)
	{
		if (m_bulletMoveData.surroundTargetType == BulletConfig.ESurroundTargetType.DynamicPoint && m_lastCenter != m_orbitCenter)
		{
			SelectEntryPoint();
			arcStartPosition = m_currentPosition;
			m_curveLength = CalculateArcLength(0f, 1f, 100, arcStartPosition, m_entryPoint);
			m_currentApproachTime = CalculateMotionParameters(m_curveLength);
			m_elapsedTime = 0f;
			m_lastT = 0f;
			CalculateOptimizedTangents();
		}
		Vector3 end = PredictEntryPoint();
		m_elapsedTime += deltaTime * m_bulletMoveData.surroundEnterTrackSpeed;
		float targetDisplacement = CalculateDisplacementAtTime(m_elapsedTime);
		float t = (m_lastT = FindTForDisplacement(targetDisplacement, arcStartPosition, end));
		Vector3 forward = CalculateArcTangent(t);
		Vector3 vector = CalculateArcPoint(arcStartPosition, end, t);
		m_currentVelocity = (vector - m_currentPosition) / deltaTime;
		m_currentPosition = vector;
		Quaternion b = Quaternion.LookRotation(forward, m_orbitNormal);
		m_currentRotation = Quaternion.Slerp(m_currentRotation, b, 10f * deltaTime);
		if (m_elapsedTime >= m_currentApproachTime)
		{
			m_isApproaching = false;
			m_isOrbiting = true;
			InitializeOrbitPosition();
		}
	}

	private void InitializeOrbitPosition()
	{
		Matrix4x4 inverse = m_targetLocalToWorldCenter.inverse;
		Vector3 normalized = (m_currentPosition - m_orbitCenter).normalized;
		m_localOrbitReferenceVector = inverse.MultiplyVector(normalized).normalized;
		currentOrbitAngle = 0f;
		UpdatePositionFromLocalReference();
	}

	private void UpdatePositionFromLocalReference()
	{
		Vector3 normalized = m_targetLocalToWorldCenter.MultiplyVector(m_localOrbitReferenceVector).normalized;
		m_currentPosition = m_orbitCenter + normalized * m_bulletMoveData.surroundRadius;
	}

	private Vector3 CalculatePositionAtAngle(float angle, float radius)
	{
		Vector3 normalized = m_targetLocalToWorldCenter.MultiplyVector(m_localOrbitReferenceVector).normalized;
		Vector3 vector = (m_clockwise ? Vector3.Cross(normalized, m_orbitNormal).normalized : Vector3.Cross(m_orbitNormal, normalized).normalized);
		return radius * (Mathf.Cos(angle) * normalized + Mathf.Sin(angle) * vector);
	}

	private void UpdateOrbit(float deltaTime)
	{
		float time = Mathf.Max(0f, m_bulletMoveData.curMoveLifeTime - m_currentApproachTime);
		float num = MathF.PI / 180f * m_bulletMoveData.curAngularSpeed(time) * deltaTime * (float)((!m_clockwise) ? 1 : (-1));
		currentOrbitAngle += num;
		Vector3 vector = CalculatePositionAtAngle(currentOrbitAngle, m_bulletMoveData.surroundRadius);
		Vector3 currentPosition = m_orbitCenter + vector;
		Vector3 normalized = vector.normalized;
		m_tangentDirection = (m_clockwise ? Vector3.Cross(normalized, m_orbitNormal).normalized : Vector3.Cross(m_orbitNormal, normalized).normalized);
		m_currentPosition = currentPosition;
		m_currentVelocity = m_tangentDirection * (MathF.PI / 180f * m_bulletMoveData.curAngularSpeed(time) * m_bulletMoveData.surroundRadius);
		if (m_currentVelocity.sqrMagnitude > 0.001f)
		{
			Vector3 normalized2 = m_currentVelocity.normalized;
			Vector3 vector2 = m_orbitNormal;
			if (Vector3.Dot(normalized2, vector2) > 0.99f)
			{
				vector2 = Vector3.Cross(Vector3.Cross(normalized2, Vector3.Cross(m_orbitNormal, normalized2)).normalized, normalized2);
			}
			m_currentRotation = Quaternion.LookRotation(normalized2, vector2);
		}
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		if (m_bulletMoveData.surroundTargetType == BulletConfig.ESurroundTargetType.DynamicPoint)
		{
			UpdateSurroundCenter();
		}
		moveResult = default;
		if (m_isApproaching)
		{
			UpdateApproach(deltaTime);
		}
		else if (m_isOrbiting)
		{
			UpdateOrbit(deltaTime);
		}
		moveResult.toTarget = m_currentPosition;
		moveResult.rotation = m_currentRotation;
		moveResult.toDir = m_currentRotation * Vector3.forward;
		m_lastCenter = m_orbitCenter;
	}

	private void UpdateSurroundCenter()
	{
		Matrix4x4 localToWorld;
		switch (m_bulletMoveData.surroundCenterType)
		{
		case BulletConfig.ESurroundCenterType.SkillOwner:
			if (m_bulletMoveData.GetOwnerBonePos(m_bulletMoveData.surroundBoneName, out localToWorld))
			{
				if (m_bulletMoveData.surroundRotationType == BulletConfig.ESurroundRotationType.Local)
				{
					m_targetLocalToWorldCenter = localToWorld * Matrix4x4.TRS(m_bulletMoveData.surroundOffset, Quaternion.identity, Vector3.one);
				}
				else
				{
					m_targetLocalToWorldCenter = Matrix4x4.TRS(localToWorld.GetPosition() + m_bulletMoveData.surroundOffset, Quaternion.identity, Vector3.one);
				}
			}
			m_orbitNormal = m_targetLocalToWorldCenter.MultiplyVector(m_bulletMoveData.curRotationAxis);
			m_orbitCenter = m_targetLocalToWorldCenter.GetPosition();
			break;
		case BulletConfig.ESurroundCenterType.Creator:
			if (m_bulletMoveData.GetShootOwnerBonePos(m_bulletMoveData.surroundBoneName, out localToWorld))
			{
				if (m_bulletMoveData.surroundRotationType == BulletConfig.ESurroundRotationType.Local)
				{
					m_targetLocalToWorldCenter = localToWorld * Matrix4x4.TRS(m_bulletMoveData.surroundOffset, Quaternion.identity, Vector3.one);
				}
				else
				{
					m_targetLocalToWorldCenter = Matrix4x4.TRS(localToWorld.GetPosition() + m_bulletMoveData.surroundOffset, Quaternion.identity, Vector3.one);
				}
			}
			m_orbitNormal = m_targetLocalToWorldCenter.MultiplyVector(m_bulletMoveData.curRotationAxis);
			m_orbitCenter = m_targetLocalToWorldCenter.GetPosition();
			break;
		case BulletConfig.ESurroundCenterType.Custom:
			m_bulletMoveAgent.GetTarget(out m_orbitCenter);
			m_targetLocalToWorldCenter = Matrix4x4.TRS(m_orbitCenter, Quaternion.identity, Vector3.one);
			m_orbitNormal = m_bulletMoveData.curRotationAxis;
			break;
		}
	}
}
