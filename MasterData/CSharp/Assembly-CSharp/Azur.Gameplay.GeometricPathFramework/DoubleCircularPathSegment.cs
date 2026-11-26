using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class DoubleCircularPathSegment : BasePathSegment
{
	private BasePathSegment m_SegmentA;

	private BasePathSegment m_SegmentB;

	public DoubleCircularPathSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, float startCoverage)
		: base(startPosition, startForward, endPosition, endForward, startCoverage)
	{
	}

	public override void Setup()
	{
		Vector3 vector = m_EndPosition - m_StartPosition;
		Vector3 normalized = vector.normalized;
		Vector3 vector2 = m_StartForward + m_EndForward;
		float num = Vector3.Dot(vector2, normalized);
		Vector3 vector3 = vector2 - num * normalized;
		Vector3 vector4 = -0.5f * vector3;
		Vector3 vector5 = Mathf.Sqrt(Mathf.Max(1f - vector4.sqrMagnitude, 0f)) * normalized + vector4;
		Vector3 vector6 = m_StartForward + vector5;
		Vector3 vector7 = vector5 + m_EndForward;
		float num2 = Mathf.Sqrt(vector.sqrMagnitude / (vector6 + vector7).sqrMagnitude);
		Vector3 vector8 = m_StartPosition + num2 * vector6;
		m_EndPathCoverage = m_StartPathCoverage;
		m_SegmentA = GeometricPath.StandardCircularSegmentCreationHelper(m_StartPosition, m_StartForward, vector8, vector5, ref m_EndPathCoverage);
		m_SegmentB = GeometricPath.StandardCircularSegmentCreationHelper(vector8, vector5, m_EndPosition, m_EndForward, ref m_EndPathCoverage);
		m_Length = m_EndPathCoverage - m_StartPathCoverage;
	}

	public override void UpdateSegmentCoverage(ref float startCoverage)
	{
		float startCoverage2 = startCoverage;
		base.UpdateSegmentCoverage(ref startCoverage);
		m_SegmentA.UpdateSegmentCoverage(ref startCoverage2);
		m_SegmentB.UpdateSegmentCoverage(ref startCoverage2);
	}

	public override void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction)
	{
		if (pathCoverage <= m_SegmentA.endPathCoverage)
		{
			m_SegmentA.ComputePositionAndRotation(pathCoverage, out position, out direction);
		}
		else
		{
			m_SegmentB.ComputePositionAndRotation(pathCoverage, out position, out direction);
		}
	}
}
