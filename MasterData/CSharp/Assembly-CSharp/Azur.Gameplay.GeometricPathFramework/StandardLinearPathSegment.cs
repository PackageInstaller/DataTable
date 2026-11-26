using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class StandardLinearPathSegment : BasePathSegment
{
	public StandardLinearPathSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, float startCoverage)
		: base(startPosition, startForward, endPosition, endForward, startCoverage)
	{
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
		direction = m_EndForward;
	}
}
