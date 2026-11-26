using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class FullCirclePathSegment : BasePathSegment
{
	private BasePathSegment m_ConnectSegement;

	private BasePathSegment m_CircleSegement;

	private Vector3 m_CircleCenter;

	private float m_CircleRadius;

	private Vector3 m_CircleUpward;

	public FullCirclePathSegment(Vector3 startPosition, Vector3 startForward, Vector3 center, float radius, Vector3 circleUp, float startCoverage)
		: base(startPosition, startForward, startPosition, startForward, startCoverage)
	{
		m_CircleCenter = center;
		m_CircleRadius = radius;
		m_CircleUpward = circleUp;
	}

	public override void Setup()
	{
		MathHelper.GetClosestPointOnCircleToRayApprox(m_StartPosition, m_StartForward, m_CircleCenter, m_CircleRadius, m_CircleUpward, out m_EndPosition, out m_EndForward);
		m_EndPathCoverage = m_StartPathCoverage;
		m_ConnectSegement = GeometricPath.DoubleCircularSegmentCreationHelper(m_StartPosition, m_StartForward, m_EndPosition, m_EndForward, ref m_EndPathCoverage);
		m_CircleSegement = GeometricPath.StandardFullCirclePathSegmentCreationHelper(m_EndPosition, m_EndForward, m_CircleCenter, m_CircleRadius, ref m_EndPathCoverage);
		m_Length = m_EndPathCoverage - m_StartPathCoverage;
	}

	public override void UpdateSegmentCoverage(ref float startCoverage)
	{
		float startCoverage2 = startCoverage;
		base.UpdateSegmentCoverage(ref startCoverage);
		m_ConnectSegement.UpdateSegmentCoverage(ref startCoverage2);
		m_CircleSegement.UpdateSegmentCoverage(ref startCoverage2);
	}

	public override void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction)
	{
		if (pathCoverage <= m_ConnectSegement.endPathCoverage)
		{
			m_ConnectSegement.ComputePositionAndRotation(pathCoverage, out position, out direction);
		}
		else
		{
			m_CircleSegement.ComputePositionAndRotation(pathCoverage, out position, out direction);
		}
	}
}
