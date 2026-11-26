using System;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class StandardFullCirclePathSegment : BasePathSegment
{
	private Vector3 m_CircleCenter;

	private float m_CircleRadius;

	private Vector3 m_CircleUpward;

	private Vector3 m_CircleForward;

	private Quaternion m_CircleOrientation;

	public StandardFullCirclePathSegment(Vector3 startPosition, Vector3 startForward, Vector3 center, float radius, float startCoverage)
		: base(startPosition, startForward, startPosition, startForward, startCoverage)
	{
		m_CircleCenter = center;
		m_CircleRadius = radius;
	}

	public override void Setup()
	{
		Vector3 normalized = (m_CircleCenter - m_StartPosition).normalized;
		m_CircleUpward = Vector3.Cross(m_StartForward, normalized).normalized;
		m_CircleForward = -normalized;
		m_CircleOrientation = Quaternion.LookRotation(m_CircleForward, m_CircleUpward);
		m_Length = MathF.PI * 2f * m_CircleRadius;
		m_EndPathCoverage = m_StartPathCoverage + m_Length;
	}

	public override void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction)
	{
		float f = Mathf.InverseLerp(m_StartPathCoverage, m_EndPathCoverage, pathCoverage) * 2f * MathF.PI;
		Vector3 vector = m_CircleOrientation * new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
		position = m_CircleCenter + m_CircleRadius * vector;
		direction = Vector3.Cross(m_CircleUpward, vector).normalized;
	}
}
