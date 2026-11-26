using System;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class StandardCircularPathSegment : BasePathSegment
{
	private Vector3 m_CircleCenter;

	private float m_CircleRadius;

	private Vector3 m_CircleUpward;

	private Vector3 m_CircleForward;

	private Quaternion m_CircleOrientation;

	private float m_TurnAngleRad;

	public StandardCircularPathSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, float startCoverage)
		: base(startPosition, startForward, endPosition, endForward, startCoverage)
	{
	}

	public override void Setup()
	{
		float magnitude = (m_EndPosition - m_StartPosition).magnitude;
		m_CircleUpward = Vector3.Cross(m_StartForward, m_EndForward).normalized;
		m_TurnAngleRad = Vector3.Angle(m_StartForward, m_EndForward) * (MathF.PI / 180f);
		m_CircleRadius = 0.5f * magnitude / Mathf.Sin(0.5f * m_TurnAngleRad);
		m_Length = m_CircleRadius * m_TurnAngleRad;
		m_EndPathCoverage = m_StartPathCoverage + m_Length;
		Vector3 normalized = Vector3.Cross(m_CircleUpward, m_StartForward).normalized;
		m_CircleCenter = m_StartPosition + m_CircleRadius * normalized;
		m_CircleForward = -normalized;
		m_CircleOrientation = Quaternion.LookRotation(m_CircleForward, m_CircleUpward);
	}

	public override void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction)
	{
		float f = Mathf.InverseLerp(m_StartPathCoverage, m_EndPathCoverage, pathCoverage) * m_TurnAngleRad;
		Vector3 vector = m_CircleOrientation * new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
		position = m_CircleCenter + m_CircleRadius * vector;
		direction = Vector3.Cross(m_CircleUpward, vector).normalized;
	}
}
