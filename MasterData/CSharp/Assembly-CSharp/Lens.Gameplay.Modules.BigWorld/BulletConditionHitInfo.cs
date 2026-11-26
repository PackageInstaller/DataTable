using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletConditionHitInfo : IClass
{
	private IBulletLogicAgent m_bulletLogicAgent;

	private ECampTypeFilter m_skillCampTypeFilter;

	private const ulong collision_none = 1152921504606846976uL;

	private ulong m_collisionLayer = 1152921504606846976uL;

	private Dictionary<ETargetEntityType, int> m_collisionTargetEntityCount = new Dictionary<ETargetEntityType, int>(8);

	private Dictionary<int, float> m_collisionObstacleTime = new Dictionary<int, float>(8);

	private Dictionary<int, float> m_collisionTime = new Dictionary<int, float>();

	private Dictionary<int, int> m_collisionEntityCount = new Dictionary<int, int>();

	private Dictionary<int, EntityHandle> m_preEntity = new Dictionary<int, EntityHandle>();

	private List<EntityHandle> m_removePreEntity = new List<EntityHandle>();

	private bool m_preCollisionModified;

	private Dictionary<int, Dictionary<int, int>> m_elementInjectCount = new Dictionary<int, Dictionary<int, int>>();

	public List<CollisionInfo> collisionInfos = new List<CollisionInfo>();

	public List<Collider> colliders = new List<Collider>();

	public List<EntityHandle> customCheckTargetHandle = new List<EntityHandle>(16);

	public bool collisionTarget
	{
		get
		{
			if (m_collisionLayer == 1152921504606846976L)
			{
				return collisionEntityType != 0;
			}
			return true;
		}
	}

	public ulong collisionLayer => m_collisionLayer;

	public long collisionEntityType { get; private set; }

	public ECampTypeFilter skillCampTypeFilter => m_skillCampTypeFilter;

	public IBulletLogicAgent bulletLogicAgent => m_bulletLogicAgent;

	public BulletHitParameter bulletHitParameter { get; private set; }

	public BulletHitParameter preBulletHitParameter { get; private set; }

	public float repeatTime { get; private set; }

	public float repeatObstacleTime { get; private set; }

	public int collisionEntityMaxCount { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetRepeatTime(float _repeatTime)
	{
		repeatTime = _repeatTime;
	}

	public void SetRepeatObstacleTime(float _repeatObstacleTime)
	{
		repeatObstacleTime = _repeatObstacleTime;
	}

	public void SetCollisionEntityMaxCount(int _count)
	{
		collisionEntityMaxCount = _count;
	}

	public void Init(IBulletLogicAgent _bulletLogic, ECampTypeFilter _eTargetType)
	{
		m_skillCampTypeFilter = _eTargetType;
		m_bulletLogicAgent = _bulletLogic;
		m_preCollisionModified = false;
		if (m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data is LinkBulletData)
		{
			bulletHitParameter = ClassManager.Get<LinkBulletHitParameter>();
			bulletHitParameter.Init(_bulletLogic, skillCampTypeFilter);
			preBulletHitParameter = ClassManager.Get<LinkBulletHitParameter>();
			preBulletHitParameter.Init(_bulletLogic, skillCampTypeFilter);
		}
		else
		{
			bulletHitParameter = ClassManager.Get<BulletHitParameter>();
			bulletHitParameter.Init(_bulletLogic, skillCampTypeFilter);
			preBulletHitParameter = ClassManager.Get<BulletHitParameter>();
			preBulletHitParameter.Init(_bulletLogic, skillCampTypeFilter);
		}
	}

	public void UpdateCollision(float deltaTime)
	{
		if (preBulletHitParameter.collision)
		{
			preBulletHitParameter?.UpdateCollision(deltaTime);
		}
		if (bulletHitParameter.collision)
		{
			bulletHitParameter?.UpdateCollision(deltaTime);
		}
	}

	private bool HasEntity(List<CollisionInfo> collisions, int entityId)
	{
		for (int i = 0; i < collisions.Count; i++)
		{
			AliveEntity aliveEntity = collisions.get_Item(i).entity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.entityId == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public void MarkPreCollisionModified()
	{
		m_preCollisionModified = true;
	}

	public void PreCollisionHit(float deltaTime)
	{
		if (!preBulletHitParameter.collision)
		{
			return;
		}
		BulletEntity bulletEntity = m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
		BulletData bulletData = bulletEntity?.data;
		List<CollisionInfo> list = preBulletHitParameter.BeginOnceHitCheck(deltaTime, null);
		if (list != null && list.Count > 0)
		{
			foreach (EntityHandle value in m_preEntity.Values)
			{
				HeroEntity entity = value.GetEntity<HeroEntity>();
				if (entity != null && HasEntity(list, entity.data.entityId) && !m_preCollisionModified && m_collisionTime.ContainsKey(entity.data.entityId))
				{
					m_removePreEntity.Add(value);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				AliveEntity aliveEntity = list.get_Item(i).entity?.GetEntity<AliveEntity>();
				if (aliveEntity != null && (bulletData.bulletFilterType != EBulletFilterType.Self || aliveEntity.data.entityId == bulletEntity.data.ownerEntityId) && !m_preEntity.ContainsKey(aliveEntity.data.entityId) && (m_preCollisionModified || !m_collisionTime.ContainsKey(aliveEntity.data.entityId)) && aliveEntity is HeroEntity heroEntity && heroEntity.data.isMainControl)
				{
					heroEntity.data.SetInWitchTimeArea(_isInWitchArea: true);
					m_preEntity.Add(heroEntity.data.entityId, list.get_Item(i).entity);
				}
			}
		}
		else
		{
			foreach (EntityHandle value2 in m_preEntity.Values)
			{
				m_removePreEntity.Add(value2);
			}
		}
		ClearPreEntitys();
	}

	private void ClearPreEntitys()
	{
		for (int i = 0; i < m_removePreEntity.Count; i++)
		{
			HeroEntity entity = m_removePreEntity.get_Item(i).GetEntity<HeroEntity>();
			if (entity != null)
			{
				m_preEntity.Remove(entity.data.entityId);
				entity.data.SetInWitchTimeArea(_isInWitchArea: false);
			}
		}
		m_removePreEntity.Clear();
	}

	public void BeginOnceHitCheck(float deltaTime)
	{
		if (bulletHitParameter.collision)
		{
			collisionInfos.Clear();
			List<CollisionInfo> list = bulletHitParameter.BeginOnceHitCheck(deltaTime, colliders);
			if (list != null)
			{
				ParseColliderInfo(list);
			}
		}
	}

	private void ParseColliderInfo(List<CollisionInfo> _collisionInfos)
	{
		if (_collisionInfos != null && _collisionInfos.Count > 0)
		{
			BulletEntity bulletEntity = m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
			BulletData bulletData = bulletEntity?.data;
			if (bulletData == null)
			{
				MJLog.LogError("bullet condition info bullet data is null", ELogModule.Entity);
				return;
			}
			int count = _collisionInfos.Count;
			for (int i = 0; i < count; i++)
			{
				AliveEntity aliveEntity = _collisionInfos.get_Item(i).entity?.GetEntity<AliveEntity>();
				if (aliveEntity == null || (bulletData.bulletFilterType == EBulletFilterType.Self && aliveEntity.data.entityId != bulletEntity.data.ownerEntityId))
				{
					continue;
				}
				long num = 1L << (int)aliveEntity.data.entityType;
				if (BattleManager.IsInKiBoBattle())
				{
					long num2 = 17039428L;
					if ((num & 0x21044846) != 0L && (num & num2) == 0L)
					{
						continue;
					}
				}
				if (m_preEntity.ContainsKey(aliveEntity.data.entityId) && aliveEntity is HeroEntity && !m_preCollisionModified)
				{
					m_removePreEntity.Add(_collisionInfos.get_Item(i).entity);
				}
				AliveEntity entity = bulletData.owner.GetEntity<AliveEntity>();
				if ((entity == null || !(aliveEntity is PetEntity petEntity) || petEntity.data.IsFloatGunCanBeAttacked(entity.data.campType)) && (!GetCollisionTime(aliveEntity.data.entityId, out var time) || !((bulletData.lifeTime - time) * 1000f < repeatTime)) && CanCollisionEntity(aliveEntity.data.entityId))
				{
					collisionInfos.Add(_collisionInfos.get_Item(i));
					AddCollisionEntityCount(aliveEntity.data.entityId);
					collisionEntityType |= num;
					AddCollisionEntityCount(aliveEntity.data.entityType);
					AddCollisionTime(aliveEntity.data.entityId, bulletData.lifeTime);
				}
			}
		}
		if (colliders == null || colliders.Count <= 0)
		{
			return;
		}
		BulletData bulletData2 = (m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		for (int j = 0; j < colliders.Count; j++)
		{
			Collider collider = colliders.get_Item(j);
			if (!(collider != null) || collider.isTrigger)
			{
				continue;
			}
			CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent(collider);
			if (soundTagComponent != null)
			{
				uint num3 = 961u;
				if (((ulong)soundTagComponent.colliderType & (ulong)num3) != 0L)
				{
					if (GetObsCollisionTime((int)num3, out var time2) && (bulletData2.lifeTime - time2) * 1000f < repeatObstacleTime)
					{
						continue;
					}
					AddCollisionEntityCount(ETargetEntityType.WorldObstacle);
					if (m_collisionLayer == 1152921504606846976L)
					{
						m_collisionLayer = num3;
					}
					else
					{
						m_collisionLayer |= num3;
					}
					AddObsCollisionTime((int)num3, bulletData2.lifeTime);
				}
				uint num4 = 3149824u;
				if (((ulong)soundTagComponent.colliderType & (ulong)num4) != 0L)
				{
					if (GetObsCollisionTime((int)num4, out var time3) && (bulletData2.lifeTime - time3) * 1000f < repeatObstacleTime)
					{
						continue;
					}
					AddCollisionEntityCount(ETargetEntityType.AirWall);
					if (m_collisionLayer == 1152921504606846976L)
					{
						m_collisionLayer = num4;
					}
					else
					{
						m_collisionLayer |= num4;
					}
					AddObsCollisionTime((int)num4, bulletData2.lifeTime);
				}
			}
			if (collider.gameObject.layer != 10)
			{
				continue;
			}
			uint num5 = 3149824u;
			if (!GetObsCollisionTime((int)num5, out var time4) || !((bulletData2.lifeTime - time4) * 1000f < repeatObstacleTime))
			{
				AddCollisionEntityCount(ETargetEntityType.AirWall);
				if (m_collisionLayer == 1152921504606846976L)
				{
					m_collisionLayer = num5;
				}
				else
				{
					m_collisionLayer |= num5;
				}
				AddObsCollisionTime((int)num5, bulletData2.lifeTime);
			}
		}
	}

	private void AddCollisionEntityCount(EEntityType entityType, int count = 1)
	{
		long num = 1L << (int)entityType;
		if ((num & 0x21044846) != 0L)
		{
			AddCollisionEntityCount(ETargetEntityType.BattleType, count);
		}
		if ((num & 0xC000000) != 0L)
		{
			AddCollisionEntityCount(ETargetEntityType.KiBoTower, count);
		}
		if ((num & 0x700000000L) != 0L)
		{
			AddCollisionEntityCount(ETargetEntityType.WorldItem, count);
		}
	}

	private void AddCollisionEntityCount(ETargetEntityType targetEntityType, int count = 1)
	{
		if (m_collisionTargetEntityCount.TryGetValue(targetEntityType, out var value))
		{
			m_collisionTargetEntityCount.set_Item(targetEntityType, value + count);
		}
		else
		{
			m_collisionTargetEntityCount.Add(targetEntityType, count);
		}
	}

	private bool GetCollisionTime(int id, out float time)
	{
		return m_collisionTime.TryGetValue(id, out time);
	}

	private bool GetObsCollisionTime(int type, out float time)
	{
		return m_collisionObstacleTime.TryGetValue(type, out time);
	}

	private void AddCollisionEntityCount(int entityId)
	{
		if (m_collisionEntityCount.TryGetValue(entityId, out var value))
		{
			m_collisionEntityCount.set_Item(entityId, value + 1);
		}
		else
		{
			m_collisionEntityCount.set_Item(entityId, 1);
		}
	}

	private bool CanCollisionEntity(int entityId)
	{
		if (collisionEntityMaxCount <= 0)
		{
			return true;
		}
		if (m_collisionEntityCount.TryGetValue(entityId, out var value))
		{
			return value < collisionEntityMaxCount;
		}
		return true;
	}

	private void AddCollisionTime(int id, float time)
	{
		m_collisionTime.set_Item(id, time);
	}

	public void AddObsCollisionTime(int type, float time)
	{
		m_collisionObstacleTime.set_Item(type, time);
	}

	public void RemoveCollisionTime(int id)
	{
		if (m_collisionTime.ContainsKey(id))
		{
			m_collisionTime.Remove(id);
		}
	}

	public int GetCollisionEntityTypeCount(ETargetEntityType entityType)
	{
		if (m_collisionTargetEntityCount.TryGetValue(entityType, out var value))
		{
			return value;
		}
		return 0;
	}

	public void EndOnceHitCheck()
	{
		m_collisionLayer = 1152921504606846976uL;
		collisionEntityType = 0L;
		ClearPreEntitys();
		collisionEntityType = 0L;
		collisionInfos.Clear();
		colliders.Clear();
		customCheckTargetHandle.Clear();
	}

	public void OnReset()
	{
		m_elementInjectCount.Clear();
		m_collisionObstacleTime.Clear();
		ClearCollision();
		m_preCollisionModified = false;
		m_removePreEntity.Clear();
		ClassManager.Free(bulletHitParameter);
		bulletHitParameter = null;
		ClassManager.Free(preBulletHitParameter);
		preBulletHitParameter = null;
		customCheckTargetHandle.Clear();
		collisionEntityType = 0L;
		m_collisionLayer = 1152921504606846976uL;
	}

	public void ClearCollision()
	{
		ClearPreCollision();
		m_collisionTime.Clear();
		m_collisionObstacleTime.Clear();
		m_collisionLayer = 1152921504606846976uL;
		collisionInfos.Clear();
		collisionEntityType = 0L;
		colliders.Clear();
		m_collisionEntityCount.Clear();
		m_collisionTargetEntityCount.Clear();
	}

	public void AddElementInjectCount(int elementId, int entityId)
	{
		if (m_elementInjectCount.ContainsKey(elementId))
		{
			if (m_elementInjectCount.get_Item(elementId).ContainsKey(entityId))
			{
				m_elementInjectCount.get_Item(elementId).get_Item(entityId)++;
			}
			else
			{
				m_elementInjectCount.get_Item(elementId).Add(entityId, 1);
			}
		}
		else
		{
			m_elementInjectCount.Add(elementId, new Dictionary<int, int> { { entityId, 1 } });
		}
	}

	public int GetElementInjectCount(int elementId, bool sumInjectCount)
	{
		if (m_elementInjectCount.TryGetValue(elementId, out var value))
		{
			int num = 0;
			if (sumInjectCount)
			{
				foreach (int value2 in value.Values)
				{
					num += value2;
				}
				return num;
			}
			{
				foreach (int value3 in value.Values)
				{
					if (value3 > num)
					{
						num = value3;
					}
				}
				return num;
			}
		}
		return 0;
	}

	public void ClearPreCollision()
	{
		foreach (EntityHandle value in m_preEntity.Values)
		{
			HeroEntity entity = value.GetEntity<HeroEntity>();
			if (entity != null && entity.data.isMainControl)
			{
				entity.data.SetInWitchTimeArea(_isInWitchArea: false);
			}
		}
		m_preEntity.Clear();
	}
}
