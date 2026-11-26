using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.World.AreaTriggerBuff;

public class AreaTriggerBuffSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_EntityHandle;

	private HashSet<int> m_TriggeredEntities;

	private HashSet<int> m_TempEntitiesNeedCheck;

	public string className { get; set; } = "AreaTriggerBuffSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			MJLog.LogError("AreaTriggerBuffSystem初始化失败, 传入了一个InvalidEntityHandle", ELogModule.AreaTriggerBuff);
			return;
		}
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			MJLog.LogError("AreaTriggerBuffSystem初始化失败, 并非WorldItemEntity", ELogModule.AreaTriggerBuff);
			return;
		}
		m_TriggeredEntities = AzurCollectionPool<HashSet<int>, int>.Get();
		m_TempEntitiesNeedCheck = AzurCollectionPool<HashSet<int>, int>.Get();
		if (worldItemEntity.model is ICollider collider)
		{
			collider.AddTriggerEnterHandler(null, OnEnter);
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, OnCollisionProbeEnter);
			collider.AddTriggerExitHandler(null, OnExit);
			collider.AddCollisionProbeExitHandler(null, isTrigger: true, ECollisionMask.Hero, OnCollisionProbeExit);
		}
		worldItemEntity.handler.AddOnColliderActiveChangeHandler(OnCollidersActive);
	}

	public void OnReset()
	{
		if (TryGetWorldItemEntity(out var worldItemEntity))
		{
			worldItemEntity.handler.RemoveOnColliderActiveChangeHandler(OnCollidersActive);
			if (worldItemEntity.model is ICollider collider)
			{
				collider.RemoveTriggerEnterHandler(null, OnEnter);
				collider.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, OnCollisionProbeEnter);
				collider.RemoveTriggerExitHandler(null, OnExit);
				collider.RemoveCollisionProbeExitHandler(null, ECollisionMask.Hero, OnCollisionProbeExit);
			}
		}
		RemoveAllTriggeredBuff();
		AzurCollectionPool<HashSet<int>, int>.Release(m_TriggeredEntities);
		m_TriggeredEntities = null;
		if (m_TempEntitiesNeedCheck != null)
		{
			AzurCollectionPool<HashSet<int>, int>.Release(m_TempEntitiesNeedCheck);
			m_TempEntitiesNeedCheck = null;
		}
	}

	private void OnEnter(Collider collider)
	{
		if (TryGetColliderEntityId(collider, out var entityId))
		{
			if (!IsWorldReady())
			{
				AddCachedEntity(entityId);
			}
			else
			{
				CheckMainPlayerTrigger(entityId, isAdd: true);
			}
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) != ECollisionMask.None && probe is IEntityCollisionProbe entityCollisionProbe)
		{
			int entityId = entityCollisionProbe.entityHandle.entity.data.entityId;
			if (!IsWorldReady())
			{
				AddCachedEntity(entityId);
			}
			else
			{
				CheckMainPlayerTrigger(entityId, isAdd: true);
			}
		}
	}

	private void OnExit(Collider collider)
	{
		if (TryGetColliderEntityId(collider, out var entityId))
		{
			if (!IsWorldReady())
			{
				RemoveCachedEntity(entityId);
			}
			else
			{
				CheckMainPlayerTrigger(entityId, isAdd: false);
			}
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) != ECollisionMask.None && probe is IEntityCollisionProbe entityCollisionProbe)
		{
			int entityId = entityCollisionProbe.entityHandle.entity.data.entityId;
			if (!IsWorldReady())
			{
				RemoveCachedEntity(entityId);
			}
			else
			{
				CheckMainPlayerTrigger(entityId, isAdd: false);
			}
		}
	}

	private void OnCollidersActive(bool active)
	{
		if (!active)
		{
			RemoveAllTriggeredBuff();
		}
	}

	private void RemoveAllTriggeredBuff()
	{
		foreach (int triggeredEntity in m_TriggeredEntities)
		{
			if (!EntityManager.IsEntityDead(triggeredEntity) && TryGetWorldItemEntity(out var worldItemEntity))
			{
				AzurWorld.AreaTriggerBuffMgr.TryTriggerRemoveBuff(worldItemEntity.data.entityId, triggeredEntity, worldItemEntity.data.worldMapId);
			}
		}
		m_TriggeredEntities.Clear();
	}

	private void CheckMainPlayerTrigger(int entityId, bool isAdd)
	{
		if (entityId != EntityManager.ControllingHeroEntity.entity.data.entityId || !(EntityManager.ControllingHeroEntity.entity.data is HeroData { isPhotoHero: false }))
		{
			return;
		}
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			MJLog.LogError("AreaTriggerBuffSystem 触发Buff失败, 获取不到自身Entity", ELogModule.AreaTriggerBuff);
		}
		else if (isAdd)
		{
			if (!m_TriggeredEntities.Contains(entityId))
			{
				AzurWorld.AreaTriggerBuffMgr.TryTriggerAddBuff(worldItemEntity.data.entityId, entityId, worldItemEntity.data.worldMapId);
				m_TriggeredEntities.Add(entityId);
			}
		}
		else if (m_TriggeredEntities.Contains(entityId))
		{
			AzurWorld.AreaTriggerBuffMgr.TryTriggerRemoveBuff(worldItemEntity.data.entityId, entityId, worldItemEntity.data.worldMapId);
			m_TriggeredEntities.Remove(entityId);
		}
	}

	private bool TryGetColliderEntityId(Collider collider, out int entityId)
	{
		entityId = 0;
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle == null || entityFromCollider.entityHandle.entity.data == null)
		{
			return false;
		}
		entityId = entityFromCollider.entityHandle.entity.data.entityId;
		return true;
	}

	private bool IsWorldReady()
	{
		return EntityManager.ControllingHeroEntity != null;
	}

	private void AddCachedEntity(int entityId)
	{
		m_TempEntitiesNeedCheck.Add(entityId);
	}

	private void RemoveCachedEntity(int entityId)
	{
		m_TempEntitiesNeedCheck.Remove(entityId);
	}

	private void CheckCachedEntities()
	{
		if (m_TempEntitiesNeedCheck == null || !IsWorldReady())
		{
			return;
		}
		foreach (int item in m_TempEntitiesNeedCheck)
		{
			CheckMainPlayerTrigger(item, isAdd: true);
		}
		AzurCollectionPool<HashSet<int>, int>.Release(m_TempEntitiesNeedCheck);
		m_TempEntitiesNeedCheck = null;
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		CheckCachedEntities();
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.AreaTriggerBuffRemoveTargetEntity && args is AreaTriggerBuffRemoveTargetEntityArgs areaTriggerBuffRemoveTargetEntityArgs && m_TriggeredEntities.Contains(areaTriggerBuffRemoveTargetEntityArgs.TargetEntityId))
		{
			m_TriggeredEntities.Remove(areaTriggerBuffRemoveTargetEntityArgs.TargetEntityId);
		}
	}

	private bool TryGetWorldItemEntity(out WorldItemEntity worldItemEntity)
	{
		worldItemEntity = null;
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return false;
		}
		worldItemEntity = m_EntityHandle.GetEntity<WorldItemEntity>();
		return worldItemEntity != null;
	}
}
