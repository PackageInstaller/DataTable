using System;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionTargetPosDistance : BulletConditionBase
{
	private Vector3 targetPos;

	public override void Init(BulletConditionHitInfo bulletConditionInfo, ConfigBulletConditionObject _bulletConditionObject)
	{
		base.Init(bulletConditionInfo, _bulletConditionObject);
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData != null && !m_bulletConditionConfig.useBulletTarget && !m_bulletConditionConfig.realTarget && bulletData.owner.IsValid())
		{
			AliveEntity entity = bulletData.owner.GetEntity<AliveEntity>();
			targetPos = entity.transform.localToWorldMatrix.MultiplyPoint3x4(m_bulletConditionConfig.offset);
		}
		if (bulletData != null && m_bulletConditionConfig.useBulletTarget)
		{
			targetPos = bulletData.bulletTargetPosition;
		}
	}

	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData != null && !m_bulletConditionConfig.useBulletTarget && m_bulletConditionConfig.realTarget && bulletData.lockTarget != null)
		{
			AliveEntity entity = bulletData.lockTarget.GetEntity<AliveEntity>();
			if (bulletData.catchKey != 0 && entity.data.entityType == EEntityType.Hero)
			{
				entity = EntityManager.ControllingHeroEntity.GetEntity<AliveEntity>();
			}
			if (entity.model != null)
			{
				Transform transform = entity.model.GetTransform("HitPoint");
				if (transform != null)
				{
					targetPos = transform.position;
				}
				else
				{
					targetPos = entity.transform.position;
				}
			}
			else
			{
				targetPos = entity.transform.position;
			}
		}
		if (bulletData != null && m_bulletConditionConfig.useBulletTarget)
		{
			targetPos = bulletData.bulletTargetPosition;
		}
		if (m_bulletConditionConfig.useBulletTarget && bulletData != null && bulletData.curBulletTargetType == EBulletTargetType.None)
		{
			return false;
		}
		switch (m_bulletConditionConfig.targePosDistanceType)
		{
		case BulletConditionObject.EValueConditionType.Normal:
			return Vector3.Distance(targetPos, bulletData.GetPosition()) <= m_bulletConditionConfig.targetPosDistance;
		case BulletConditionObject.EValueConditionType.Range:
			if (Vector3.Distance(targetPos, bulletData.GetPosition()) >= m_bulletConditionConfig.targePosDistanceInfo.minDistance)
			{
				return Vector3.Distance(targetPos, bulletData.GetPosition()) <= m_bulletConditionConfig.targePosDistanceInfo.maxDistance;
			}
			return false;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
