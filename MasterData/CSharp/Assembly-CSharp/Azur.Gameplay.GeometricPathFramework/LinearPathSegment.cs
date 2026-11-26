using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class LinearPathSegment : BasePathSegment
{
	private Quaternion m_StartRotation;

	private Quaternion m_EndRotation;

	public LinearPathSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, float startCoverage)
		: base(startPosition, startForward, endPosition, endForward, startCoverage)
	{
		m_StartRotation = Quaternion.LookRotation(m_StartForward);
		m_EndRotation = Quaternion.LookRotation(m_EndForward);
	}

	public override void Setup()
	{
		m_Length = Vector3.Distance(m_StartPosition, m_EndPosition);
		m_EndPathCoverage = m_StartPathCoverage + m_Length;
	}

	public override void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction)
	{
		float t = Mathf.InverseLerp(m_StartPathCoverage, m_EndPathCoverage, pathCoverage);
		position = Vector3.Lerp(m_StartPosition, m_EndPosition, t);
		Quaternion quaternion = Quaternion.Slerp(m_StartRotation, m_EndRotation, t);
		direction = quaternion * Vector3.forward;
	}
}
