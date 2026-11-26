using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletRangeCheckTarget : BulletConditionBase
{
	private Dictionary<int, float> checkTargetTime = new Dictionary<int, float>();

	private Dictionary<int, int> checkTargetCount = new Dictionary<int, int>();

	public override void Init(BulletConditionHitInfo bulletConditionInfo, ConfigBulletConditionObject _bulletConditionObject)
	{
		base.Init(bulletConditionInfo, _bulletConditionObject);
		checkTargetCount.Clear();
		checkTargetTime.Clear();
	}

	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			return false;
		}
		Quaternion quaternion = bulletData.GetRotation() * Quaternion.Euler(m_bulletConditionConfig.eulerOffset);
		Vector3 vector = bulletData.GetPosition() + quaternion * m_bulletConditionConfig.offset;
		Vector3 vector2 = quaternion * Vector3.forward;
		if (Macro.displayCollisionCheckBox)
		{
			VisualizeDebugManager.DrawCylinder(vector - vector2 * m_bulletConditionConfig.heightDistance / 2f, vector + vector2 * m_bulletConditionConfig.heightDistance / 2f, m_bulletConditionConfig.radius, 24, Color.green, 2f);
		}
		List<EntityHandle> allEntitiesByCampMask = EntityManager.GetAllEntitiesByCampMask(LockUtility.GetTargetCampType(bulletData.campType, m_bulletConditionConfig.campType));
		if (allEntitiesByCampMask.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < allEntitiesByCampMask.Count; i++)
		{
			if (allEntitiesByCampMask.get_Item(i).entity.data is AliveData { entityType: var entityType } aliveData && (entityType == EEntityType.Hero || entityType == EEntityType.Monster || entityType == EEntityType.Pet || entityType == EEntityType.KiBo || entityType == EEntityType.KiBoMonster) && aliveData.aliveState == EEntityAliveState.Alive && !(aliveData.aliveProperty.hp <= 0f) && aliveData.banishProperty.canBeSelected && aliveData.active && aliveData.controlProperty.show && IsPointInside(aliveData.transform.position, vector, vector2) && (!GetCheckTargetCount(aliveData.entityId, out var count) || (count < m_bulletConditionConfig.injectCount && (!GetCheckTargetTime(aliveData.entityId, out var time) || !(bulletData.lifeTime * 1000f - time * 1000f < m_bulletConditionConfig.intervalTime)))))
			{
				AddCheckTargetTime(aliveData.entityId, bulletData.lifeTime);
				AddCheckTargetCount(aliveData.entityId);
				if (!m_bulletConditionInfo.customCheckTargetHandle.Contains(allEntitiesByCampMask.get_Item(i)))
				{
					m_bulletConditionInfo.customCheckTargetHandle.Add(allEntitiesByCampMask.get_Item(i));
				}
			}
		}
		return m_bulletConditionInfo.customCheckTargetHandle.Count > 0;
	}

	public bool GetCheckTargetTime(int id, out float time)
	{
		return checkTargetTime.TryGetValue(id, out time);
	}

	public void AddCheckTargetTime(int id, float time)
	{
		checkTargetTime.set_Item(id, time);
	}

	public bool GetCheckTargetCount(int id, out int count)
	{
		return checkTargetCount.TryGetValue(id, out count);
	}

	public void AddCheckTargetCount(int id)
	{
		if (checkTargetCount.TryGetValue(id, out var value))
		{
			checkTargetCount.set_Item(id, value + 1);
		}
		else
		{
			checkTargetCount.set_Item(id, 1);
		}
	}

	public bool IsPointInside(Vector3 point, Vector3 center, Vector3 axis)
	{
		Vector3 vector = point - center;
		float num = Vector3.Dot(vector, axis);
		if (Mathf.Abs(num) > m_bulletConditionConfig.heightDistance / 2f)
		{
			return false;
		}
		return (vector - num * axis).magnitude <= m_bulletConditionConfig.radius;
	}
}
