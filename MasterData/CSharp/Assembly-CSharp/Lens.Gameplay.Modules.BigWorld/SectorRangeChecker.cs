using System;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SectorRangeChecker : BaseRangeChecker
{
	private float m_radiusSquare;

	private float m_cosValueEdge;

	private float m_HalfHeight;

	private Vector3 m_centerPosition;

	private Vector3 m_planeForward;

	public void Init(float radius, float fovAngle, float height = -1f)
	{
		m_radiusSquare = radius * radius;
		m_cosValueEdge = Mathf.Cos((float)((double)(fovAngle * 0.5f) * Math.PI / 180.0));
		m_HalfHeight = height / 2f;
	}

	public void Refresh(Vector3 centerPosition, Vector3 forward)
	{
		forward.y = 0f;
		forward.Normalize();
		RefreshWithNormalizedForward(centerPosition, forward);
	}

	internal void RefreshWithNormalizedForward(Vector3 centerPosition, Vector3 normalizedForward)
	{
		m_centerPosition = centerPosition;
		m_planeForward = normalizedForward;
	}

	public override bool IsInRange(Vector3 targetPosition)
	{
		Vector3 lhs = targetPosition - m_centerPosition;
		if (lhs.sqrMagnitude > m_radiusSquare)
		{
			return false;
		}
		if (m_HalfHeight > 0f && math.abs(m_centerPosition.y - targetPosition.y) > m_HalfHeight)
		{
			return false;
		}
		lhs.y = 0f;
		lhs.Normalize();
		return Vector3.Dot(lhs, m_planeForward) >= m_cosValueEdge;
	}
}
