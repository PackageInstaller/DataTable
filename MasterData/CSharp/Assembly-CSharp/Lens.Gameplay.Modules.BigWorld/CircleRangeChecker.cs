using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CircleRangeChecker : BaseRangeChecker
{
	private float m_radiusSquare;

	private Vector3 m_centerPosition;

	public void Init(float radius)
	{
		m_radiusSquare = radius * radius;
	}

	public void Refresh(Vector3 centerPosition)
	{
		m_centerPosition = centerPosition;
	}

	public override bool IsInRange(Vector3 targetPosition)
	{
		return (targetPosition - m_centerPosition).sqrMagnitude <= m_radiusSquare;
	}
}
