using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

internal sealed class AITypedRoutePointFollower
{
	internal enum Result
	{
		Following,
		Arrived,
		Stuck
	}

	private readonly List<Vector3> m_points = new List<Vector3>();

	private int m_index;

	private Vector3 m_legStart;

	private Vector3 m_previousPosition;

	private Vector3 m_progressPosition;

	private float m_stuckTime;

	private float m_reachDistance;

	private bool m_ignoreY;

	public bool IsFollowing => m_index < m_points.Count;

	public void StartPath(IReadOnlyList<Vector3> points, Vector3 position, float reachDistance, bool ignoreY)
	{
		Cancel();
		m_points.AddRange(points);
		m_legStart = (m_previousPosition = (m_progressPosition = position));
		m_reachDistance = reachDistance;
		m_ignoreY = ignoreY;
	}

	public Result Update(Vector3 position, float deltaTime)
	{
		while (IsFollowing)
		{
			Vector3 vector = m_points.get_Item(m_index);
			Vector3 rhs = Flatten(vector - m_legStart);
			Vector3 lhs = Flatten(position - vector);
			float num = ((m_index == m_points.Count - 1) ? m_reachDistance : 0.3f);
			Vector3 vector2 = Flatten(m_previousPosition - vector);
			bool flag = rhs.sqrMagnitude > 1E-06f && Vector3.Dot(vector2, rhs) < 0f && Vector3.Dot(lhs, rhs) >= 0f;
			if (flag)
			{
				Vector3 vector3 = Flatten(position - m_previousPosition);
				float num2 = (0f - Vector3.Dot(vector2, rhs)) / Vector3.Dot(vector3, rhs);
				flag = (vector2 + vector3 * num2).sqrMagnitude <= num * num;
			}
			if (lhs.sqrMagnitude > num * num && !flag)
			{
				break;
			}
			m_legStart = vector;
			m_index++;
		}
		m_previousPosition = position;
		if (!IsFollowing)
		{
			return Result.Arrived;
		}
		if (Flatten(position - m_progressPosition).sqrMagnitude >= 0.0025000002f)
		{
			m_progressPosition = position;
			m_stuckTime = 0f;
		}
		else
		{
			m_stuckTime += Mathf.Max(0f, deltaTime);
		}
		if (!(m_stuckTime >= 1f))
		{
			return Result.Following;
		}
		return Result.Stuck;
	}

	public bool TryGetCurrentTarget(Vector3 position, out Vector3 target)
	{
		target = default;
		if (!IsFollowing)
		{
			return false;
		}
		target = m_points.get_Item(m_index);
		if (m_ignoreY)
		{
			target.y = position.y;
		}
		return true;
	}

	public void Cancel()
	{
		m_points.Clear();
		m_index = 0;
		m_stuckTime = 0f;
	}

	private Vector3 Flatten(Vector3 value)
	{
		if (m_ignoreY)
		{
			value.y = 0f;
		}
		return value;
	}
}
