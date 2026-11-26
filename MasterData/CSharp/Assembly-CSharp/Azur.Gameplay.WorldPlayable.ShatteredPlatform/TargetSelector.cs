using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class TargetSelector
{
	private readonly IReadOnlyList<Transform> m_Targets;

	private readonly HashSet<int> m_UnshootableTargets = new HashSet<int>();

	private int m_CurrentTargetIndex = -1;

	private Transform m_CurrentTarget;

	public Action<int> onTargetChanged;

	public int CurrentTargetIndex => m_CurrentTargetIndex;

	public Transform CurrentTarget => m_CurrentTarget;

	private float ValidScreenCirclePercent { get; }

	public TargetSelector(IReadOnlyList<Transform> targets, float validScreenCirclePercent)
	{
		m_Targets = targets;
		ValidScreenCirclePercent = validScreenCirclePercent;
	}

	public void Update()
	{
		Transform screenPointTarget = GetScreenPointTarget();
		if (screenPointTarget != m_CurrentTarget)
		{
			SetTarget(screenPointTarget);
		}
	}

	public void SetTargetByIndex(int index)
	{
		if (index < 0 || index >= m_Targets.Count)
		{
			SetTarget(null);
		}
		else
		{
			SetTarget(m_Targets.get_Item(index));
		}
	}

	public void MarkTargetUnshootable(int targetIndex)
	{
		m_UnshootableTargets.Add(targetIndex);
		if (m_CurrentTargetIndex == targetIndex)
		{
			Update();
		}
	}

	public void RestoreTarget(int targetIndex)
	{
		m_UnshootableTargets.Remove(targetIndex);
	}

	private bool TargetUnshootable(int targetIndex)
	{
		return m_UnshootableTargets.Contains(targetIndex);
	}

	public IReadOnlyList<Transform> GetAllTargets()
	{
		return m_Targets;
	}

	private void SetTarget(Transform target)
	{
		if (!(target == m_CurrentTarget))
		{
			m_CurrentTarget = target;
			m_CurrentTargetIndex = FindTargetIndex(target);
			onTargetChanged?.Invoke(m_CurrentTargetIndex);
		}
	}

	private int FindTargetIndex(Transform target)
	{
		if (!target)
		{
			return -1;
		}
		for (int i = 0; i < m_Targets.Count; i++)
		{
			if (m_Targets.get_Item(i) == target)
			{
				return i;
			}
		}
		return -1;
	}

	private Transform GetScreenPointTarget()
	{
		Transform result = null;
		Vector3 vector = new Vector3((float)Screen.width * 0.5f, (float)Screen.height * 0.5f, 0f);
		float num = ValidScreenCirclePercent * vector.y;
		float num2 = num * num;
		for (int i = 0; i < m_Targets.Count; i++)
		{
			Transform transform = m_Targets.get_Item(i);
			if (!transform || TargetUnshootable(i))
			{
				continue;
			}
			Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(transform.position);
			if (!(vector2.z < 0f))
			{
				vector2.z = 0f;
				float sqrMagnitude = (vector2 - vector).sqrMagnitude;
				if (sqrMagnitude < num2)
				{
					num2 = sqrMagnitude;
					result = transform;
				}
			}
		}
		return result;
	}
}
