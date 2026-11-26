using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionRayCastTarget : BulletConditionBase
{
	public List<Collider> colliders = new List<Collider>();

	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			return false;
		}
		CollisionFilter filter = new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = m_bulletConditionInfo.skillCampTypeFilter
		};
		if (m_bulletConditionConfig.useHeightCheck)
		{
			int layer = 4097;
			if (PhysicalUtility.CheckPosIsValid(bulletData.GetPosition(), Vector3.down, m_bulletConditionConfig.rayCastDistance, layer, out var _hitPos))
			{
				float num = Vector3.Distance(_hitPos, bulletData.GetPosition());
				switch (m_bulletConditionConfig.heightDistanceType)
				{
				case BulletConditionObject.EValueConditionType.Normal:
					return num >= m_bulletConditionConfig.heightDistance;
				case BulletConditionObject.EValueConditionType.Range:
					if (num >= m_bulletConditionConfig.heightDistanceInfo.minDistance)
					{
						return num <= m_bulletConditionConfig.heightDistanceInfo.maxDistance;
					}
					return false;
				}
			}
			return false;
		}
		LineRaycast raycast = new LineRaycast
		{
			origin = bulletData.GetPosition(),
			dir = bulletData.GetRotation() * Vector3.forward,
			maxDistance = m_bulletConditionConfig.rayCastDistance
		};
		int num2 = int.MaxValue;
		colliders.Clear();
		List<CollisionInfo> list = CollisionManager.Raycast(raycast, filter, -1, colliders, drawDebug: true);
		if (list != null && list.Count > 0)
		{
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				AliveEntity entity = list.get_Item(i).entity.GetEntity<AliveEntity>();
				if (entity != null)
				{
					num2 = ((num2 != int.MaxValue) ? (num2 | entity.data.collisionType) : entity.data.collisionType);
				}
			}
		}
		if (colliders != null && colliders.Count > 0)
		{
			for (int j = 0; j < colliders.Count; j++)
			{
				Collider collider = colliders.get_Item(j);
				if (collider != null)
				{
					CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent(collider);
					if (soundTagComponent != null)
					{
						num2 = ((num2 != int.MaxValue) ? (num2 | (int)soundTagComponent.colliderType) : ((int)soundTagComponent.colliderType));
					}
				}
			}
		}
		if (num2 != int.MaxValue)
		{
			return CheckLayer(m_bulletConditionConfig.eCollisionLayer, num2);
		}
		return false;
	}
}
