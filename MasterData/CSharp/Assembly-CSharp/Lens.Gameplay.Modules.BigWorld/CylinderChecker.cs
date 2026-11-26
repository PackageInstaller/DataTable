using System;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CylinderChecker : HelperChecker
{
	private float m_sqrRadius;

	private float m_halfHeight;

	private float m_halfAngle;

	public void Init(Vector3 center, float radius, float height, Quaternion rotation)
	{
		CreateHelper();
		m_center = center;
		m_rotation = rotation;
		m_sqrRadius = radius * radius;
		m_halfHeight = height / 2f;
		m_halfAngle = MathF.PI;
	}

	public void Init(Vector3 center, float radius, float degreeAngle, float height, Quaternion rotation)
	{
		CreateHelper();
		m_center = center;
		m_rotation = rotation;
		m_sqrRadius = radius * radius;
		m_halfHeight = height / 2f;
		m_halfAngle = math.radians(degreeAngle / 2f);
	}

	public override bool IsInRange(Vector3 targetPosition)
	{
		RefreshHelper();
		Vector3 vector = HelperChecker.m_helper.InverseTransformPoint(targetPosition);
		if (math.abs(vector.y) < m_halfHeight)
		{
			vector.y = 0f;
			_ = vector.sqrMagnitude;
			if (vector.sqrMagnitude < m_sqrRadius)
			{
				if (m_halfAngle == MathF.PI)
				{
					return true;
				}
				return Vector3.Dot(Vector3.forward, vector.normalized) >= math.cos(m_halfAngle);
			}
		}
		return false;
	}
}
