using System;
using Azur.Gameplay.GeometricPathFramework;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class InfiniteCirclePathMoveBehavior : GeometricPathMoveBehavior
{
	private const float COVERAGE_CHECK_PRECISION = 0.001f;

	private float m_CircleLength;

	private float m_CircleStartCoverage;

	public void SetupPath(Vector3 center, float radius, Vector3 circleUp)
	{
		Vector3 position = m_entity.entity.transform.position;
		Vector3 forward = m_entity.entity.transform.forward;
		BasePathSegment segment = GeometricPath.FullCircleSegmentCreationHelper(position, forward, center, radius, circleUp, ref m_PathLength);
		m_Path = ClassManager.Get<GeometricPath>();
		m_Path.Initialize(segment);
		m_CircleLength = MathF.PI * 2f * radius;
		m_CircleStartCoverage = m_PathLength - m_CircleLength;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_CircleLength = 0f;
		m_CircleStartCoverage = 0f;
	}

	public override bool IsPathFinished()
	{
		return false;
	}

	public bool IsInCirclePart()
	{
		return m_CircleStartCoverage - m_Coverage < 0.001f;
	}

	protected override void UpdateCoverage(float deltaTime)
	{
		base.UpdateCoverage(deltaTime);
		float num = m_Coverage - m_PathLength;
		if (num > 0f)
		{
			m_Coverage -= Mathf.Ceil(num / m_CircleLength) * m_CircleLength;
		}
	}
}
