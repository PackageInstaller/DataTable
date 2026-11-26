using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionRayCastTargetEntityType : BulletConditionBase
{
	private List<Collider> colliders = new List<Collider>();

	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			return false;
		}
		ETargetType campType = m_bulletConditionConfig.campType;
		CollisionFilter filter = new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = LockUtility.GetTargetCampType(bulletData.owner.entity.data.campType, campType)
		};
		CapsuleRaycast raycast = new CapsuleRaycast
		{
			point1 = bulletData.GetPosition() + bulletData.GetRotation() * Vector3.forward * m_bulletConditionConfig.rayCastDistance * 0.75f,
			point2 = bulletData.GetPosition() + bulletData.GetRotation() * Vector3.forward * m_bulletConditionConfig.rayCastDistance * 0.25f,
			center = bulletData.GetPosition() + bulletData.GetRotation() * Vector3.forward * m_bulletConditionConfig.rayCastDistance * 0.5f,
			radius = m_bulletConditionConfig.rayCastDistance * 0.25f
		};
		long num = 0L;
		int num2 = int.MaxValue;
		colliders.Clear();
		List<CollisionInfo> list = CollisionManager.CapsuleOverlap(raycast, filter, -1, colliders);
		if (list != null && list.Count > 0)
		{
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				EntityHandle entity = list.get_Item(i).entity;
				if (entity != null)
				{
					if (campType == ETargetType.Self && entity == bulletData.owner)
					{
						return true;
					}
					long num3 = 1L << (int)entity.entity.data.entityType;
					num |= num3;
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
		if (num != 0L)
		{
			if ((m_bulletConditionConfig.collisionEntityType & 1) != 0 && (num & 0x21044846) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 2) != 0 && (num & 0xC000000) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 4) != 0 && (num & 0x700000000L) != 0L)
			{
				return true;
			}
			return false;
		}
		if (num2 != int.MaxValue)
		{
			if ((m_bulletConditionConfig.collisionEntityType & 8) != 0 && (num2 & 0x3C1) != 0)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 0x10) != 0 && (num2 & 0x301000) != 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
