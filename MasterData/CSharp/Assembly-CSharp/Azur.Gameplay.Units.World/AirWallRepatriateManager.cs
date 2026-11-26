using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class AirWallRepatriateManager : BasePlay
{
	private const float EPS = 0.001f;

	private HashSet<AirWallRepatriateComponent> m_Components = new HashSet<AirWallRepatriateComponent>();

	private AirWallRepatriateComponent m_ActiveComponent;

	private Collider[] m_OverlapResults = new Collider[10];

	private float m_MaxCheckDistance;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_Components.Clear();
		m_ActiveComponent = null;
	}

	public void Register(AirWallRepatriateComponent component)
	{
		m_Components.Add(component);
		RefreshMaxCheckDistance();
	}

	public void Unregister(AirWallRepatriateComponent component)
	{
		m_Components.Remove(component);
		if (m_ActiveComponent == component)
		{
			component.StopRepatriate();
			m_ActiveComponent = null;
		}
		RefreshMaxCheckDistance();
	}

	public void OnRepatriateFinished(AirWallRepatriateComponent component)
	{
		if (m_ActiveComponent == component)
		{
			m_ActiveComponent = null;
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_ActiveComponent != null)
		{
			m_ActiveComponent.UpdateRepatriate(deltaTime);
		}
		else
		{
			CheckCollision();
		}
	}

	private void CheckCollision()
	{
		if (m_Components.Count == 0 || EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid() || !(EntityManager.ControllingEntity.entity is AliveEntity { transform: not null } aliveEntity) || aliveEntity.characterMovement == null)
		{
			return;
		}
		Vector3 position = aliveEntity.transform.position;
		int num = Physics.OverlapSphereNonAlloc(position, m_MaxCheckDistance, m_OverlapResults, 1536);
		for (int i = 0; i < num; i++)
		{
			Collider collider = m_OverlapResults[i];
			if (collider == null)
			{
				continue;
			}
			foreach (AirWallRepatriateComponent component in m_Components)
			{
				Transform transform = component.m_WorldUnit?.worldInstance?.transform;
				if (transform == null || !collider.transform.IsChildOf(transform))
				{
					continue;
				}
				Vector3 vector = collider.bounds.center - position;
				vector.y = 0f;
				if (vector.sqrMagnitude < 0.001f)
				{
					vector = aliveEntity.transform.forward;
				}
				vector.Normalize();
				float checkDistance = component.m_CheckDistance;
				if (TryRaycastNormal(position, vector, transform, checkDistance, out var normal, out var dist, out var hitPoint) | TryRaycastNormal(position, -vector, transform, checkDistance, out var normal2, out var dist2, out var hitPoint2))
				{
					bool flag = dist <= dist2;
					Vector3 collisionNormal = (flag ? normal : normal2);
					Vector3 hitPoint3 = (flag ? hitPoint : hitPoint2);
					if (component.StartRepatriate(collisionNormal, hitPoint3))
					{
						m_ActiveComponent = component;
						return;
					}
				}
			}
		}
	}

	private bool TryRaycastNormal(Vector3 origin, Vector3 dir, Transform wallRoot, float checkDistance, out Vector3 normal, out float dist, out Vector3 hitPoint)
	{
		if (Physics.Raycast(origin, dir, out var hitInfo, checkDistance * 2f, 1024) && hitInfo.collider.transform.IsChildOf(wallRoot))
		{
			Vector3 normal2 = hitInfo.normal;
			normal2.y = 0f;
			if (normal2.sqrMagnitude > 0.001f)
			{
				normal = normal2.normalized;
				dist = hitInfo.distance;
				hitPoint = hitInfo.point;
				return true;
			}
		}
		normal = Vector3.zero;
		dist = float.MaxValue;
		hitPoint = Vector3.zero;
		return false;
	}

	private void RefreshMaxCheckDistance()
	{
		m_MaxCheckDistance = 0f;
		foreach (AirWallRepatriateComponent component in m_Components)
		{
			if (component.m_CheckDistance > m_MaxCheckDistance)
			{
				m_MaxCheckDistance = component.m_CheckDistance;
			}
		}
	}
}
