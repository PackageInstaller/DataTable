using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BoxRangeChecker : HelperChecker
{
	private float m_xHalfLength;

	private float m_yHalfLength;

	private float m_zHalfLength;

	public void Init(Vector3 center, float xLength, float yLength, float zLength, Quaternion rotation)
	{
		CreateHelper();
		m_center = center;
		m_rotation = rotation;
		m_xHalfLength = xLength / 2f;
		m_yHalfLength = yLength / 2f;
		m_zHalfLength = zLength / 2f;
	}

	public override bool IsInRange(Vector3 targetPosition)
	{
		RefreshHelper();
		Vector3 vector = HelperChecker.m_helper.InverseTransformPoint(targetPosition);
		if (math.abs(vector.x) < m_xHalfLength && math.abs(vector.y) < m_yHalfLength && math.abs(vector.z) < m_zHalfLength)
		{
			return true;
		}
		return false;
	}
}
