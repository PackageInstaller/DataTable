using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using Lens.Gameplay.Modules.BigWorld.RenderEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LinkBulletHitParameter : BulletHitParameter
{
	private List<CollisionInfo> m_collisionResult = new List<CollisionInfo>(16);

	private List<Collider> m_collisionCollidersResult = new List<Collider>(16);

	private List<Collider> m_tempColliders = new List<Collider>(8);

	private HashSet<int> m_entitys = new HashSet<int>(16);

	public LinkBulletInfo.ELinkBulletCollisionType linkBulletCollisionType { get; private set; }

	public void SetLinkBulletCollisionType(LinkBulletInfo.ELinkBulletCollisionType _linkBulletCollisionType)
	{
		linkBulletCollisionType = _linkBulletCollisionType;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_tempColliders.Clear();
		m_collisionCollidersResult.Clear();
		m_collisionResult.Clear();
		m_entitys.Clear();
	}

	public override List<CollisionInfo> BeginOnceHitCheck(float deltaTime, List<Collider> colliders)
	{
		m_entitys.Clear();
		LinkBulletData linkBulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<LinkBulletEntity>())?.data;
		if (linkBulletData == null || linkBulletCollisionType == LinkBulletInfo.ELinkBulletCollisionType.None)
		{
			return null;
		}
		m_collisionCollidersResult.Clear();
		m_collisionResult.Clear();
		LinkNode startNode = linkBulletData.startNode;
		if (linkBulletData.targetNodes == null)
		{
			return m_collisionResult;
		}
		for (int i = 0; i < linkBulletData.targetNodes.Count; i++)
		{
			m_tempColliders.Clear();
			LinkNode linkNode = linkBulletData.targetNodes.get_Item(i);
			if (!linkNode.isLinked)
			{
				break;
			}
			if (linkBulletData.linkBulletInfo.linkType == LinkBulletInfo.ELinkType.ParallelConnection)
			{
				List<CollisionInfo> targets = BeginOnceHitCheck(startNode, linkNode, m_tempColliders);
				AddTarget(m_collisionResult, targets);
				m_collisionCollidersResult.AddRange(m_tempColliders);
			}
			else
			{
				if (linkBulletData.linkBulletInfo.linkType != LinkBulletInfo.ELinkType.LineConnection)
				{
					continue;
				}
				if (i == 0)
				{
					List<CollisionInfo> targets2 = BeginOnceHitCheck(startNode, linkNode, m_tempColliders);
					AddTarget(m_collisionResult, targets2);
					m_collisionCollidersResult.AddRange(m_tempColliders);
					continue;
				}
				List<CollisionInfo> targets3 = BeginOnceHitCheck(linkBulletData.targetNodes.get_Item(i - 1), linkNode, m_tempColliders);
				AddTarget(m_collisionResult, targets3);
				m_collisionCollidersResult.AddRange(m_tempColliders);
				if (i == linkBulletData.targetCount - 1 && linkBulletData.close)
				{
					m_tempColliders.Clear();
					BeginOnceHitCheck(linkBulletData.targetNodes.get_Item(i), startNode, m_tempColliders);
					AddTarget(m_collisionResult, targets3);
					m_collisionCollidersResult.AddRange(m_tempColliders);
				}
			}
		}
		return m_collisionResult;
	}

	private void AddTarget(List<CollisionInfo> results, List<CollisionInfo> targets)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			CollisionInfo item = targets.get_Item(i);
			int entityId = item.entity.entity.data.entityId;
			if (!m_entitys.Contains(entityId))
			{
				results.Add(item);
				m_entitys.Add(entityId);
			}
		}
	}

	private List<CollisionInfo> BeginOnceHitCheck(LinkNode firstNode, LinkNode secondNode, List<Collider> colliders)
	{
		LinkBulletData linkBulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<LinkBulletEntity>())?.data;
		if (linkBulletData == null)
		{
			return null;
		}
		List<CollisionInfo> result = null;
		Vector3 vector = firstNode.GetLinkPos() + firstNode.GetRotation() * colliderOffset;
		Vector3 vector2 = secondNode.GetLinkPos() + firstNode.GetRotation() * colliderOffset;
		if (linkBulletCollisionType == LinkBulletInfo.ELinkBulletCollisionType.Box)
		{
			BoxRaycast startBox = new BoxRaycast
			{
				center = vector,
				rot = Quaternion.LookRotation((vector2 - vector).normalized),
				halfExtents = collisionSize / 2f
			};
			startBox = BulletUtility.CalculateSweptBoxWithMoveAxis(startBox, vector2, startBox.rot);
			result = CollisionManager.BoxOverlap(startBox, m_filter, colliders, linkBulletData.collisionLayer);
		}
		else if (linkBulletCollisionType == LinkBulletInfo.ELinkBulletCollisionType.Capsule)
		{
			Quaternion quaternion = Quaternion.LookRotation((vector2 - vector).normalized);
			Vector3 vector3 = (vector + vector2) / 2f;
			result = CollisionManager.CapsuleOverlap(new CapsuleRaycast
			{
				point1 = vector3 - quaternion * new Vector3(0f, height / 2f - radius, 0f),
				point2 = vector3 + quaternion * new Vector3(0f, height / 2f - radius, 0f),
				radius = radius,
				center = vector3
			}, m_filter, colliders);
		}
		else if (linkBulletCollisionType == LinkBulletInfo.ELinkBulletCollisionType.PhyCast)
		{
			result = CollisionManager.Raycast(new LineRaycast
			{
				origin = vector,
				dir = (vector2 - vector).normalized,
				maxDistance = (vector2 - vector).magnitude
			}, m_filter, linkBulletData.collisionLayer, colliders);
		}
		return result;
	}
}
