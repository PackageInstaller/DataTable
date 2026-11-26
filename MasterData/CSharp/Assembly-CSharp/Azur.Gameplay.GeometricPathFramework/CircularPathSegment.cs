using System;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class CircularPathSegment : BasePathSegment
{
	private Vector3 m_StartForwardOffTangentComponent;

	private float m_StartForwardTangentFactor;

	private Vector3 m_EndForwardOffTangentComponent;

	private float m_EndForwardTangentFactor;

	private Vector3 m_CircleCenter;

	private float m_CircleRadius;

	private Vector3 m_CircleUpward;

	private Vector3 m_CircleForward;

	private Quaternion m_CircleOrientation;

	private float m_TurnAngleRad;

	public CircularPathSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, float startCoverage)
		: base(startPosition, startForward, endPosition, endForward, startCoverage)
	{
	}

	public override void Setup()
	{
		Vector3 rhs = m_EndPosition - m_StartPosition;
		float magnitude = rhs.magnitude;
		Vector3 normalized = rhs.normalized;
		m_CircleUpward = Vector3.Cross(m_StartForward - m_EndForward, rhs).normalized;
		Vector3 vector = Vector3.Dot(m_StartForward, m_CircleUpward) * m_CircleUpward;
		Vector3 vector2 = m_StartForward - vector;
		Vector3 vector3 = Vector3.Dot(m_EndForward, m_CircleUpward) * m_CircleUpward;
		Vector3 to = m_EndForward - vector3;
		float num = Vector3.SignedAngle(vector2, to, m_CircleUpward);
		m_TurnAngleRad = Mathf.Abs(num) * (MathF.PI / 180f);
		m_CircleRadius = 0.5f * magnitude / Mathf.Sin(0.5f * m_TurnAngleRad);
		m_Length = m_CircleRadius * m_TurnAngleRad;
		m_EndPathCoverage = m_StartPathCoverage + m_Length;
		Vector3 vector4 = Quaternion.AngleAxis(-0.5f * num, m_CircleUpward) * normalized;
		m_StartForwardTangentFactor = Vector3.Dot(m_StartForward, vector4);
		m_StartForwardOffTangentComponent = m_StartForward - m_StartForwardTangentFactor * vector4;
		Vector3 vector5 = Quaternion.AngleAxis(0.5f * num, m_CircleUpward) * normalized;
		m_EndForwardTangentFactor = Vector3.Dot(m_EndForward, vector5);
		m_EndForwardOffTangentComponent = m_EndForward - m_EndForwardTangentFactor * vector5;
		Vector3 normalized2 = Vector3.Cross(m_CircleUpward, vector4).normalized;
		m_CircleCenter = m_StartPosition + m_CircleRadius * normalized2;
		m_CircleForward = -normalized2;
		m_CircleOrientation = Quaternion.LookRotation(m_CircleForward, m_CircleUpward);
	}

	public override void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction)
	{
		float num = Mathf.InverseLerp(m_StartPathCoverage, m_EndPathCoverage, pathCoverage);
		float f = num * m_TurnAngleRad;
		Vector3 vector = m_CircleOrientation * new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
		position = m_CircleCenter + m_CircleRadius * vector;
		direction = (Mathf.Lerp(m_StartForwardTangentFactor, m_EndForwardTangentFactor, num) * Vector3.Cross(m_CircleUpward, vector) + Vector3.Lerp(m_StartForwardOffTangentComponent, m_EndForwardOffTangentComponent, num)).normalized;
	}
}
