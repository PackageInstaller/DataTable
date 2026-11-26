using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;

namespace Azur.Gameplay.World.AreaTrigger;

public class AreaTriggerSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_EntityHandle;

	private HashSet<int> m_TriggeredEntities;

	private HashSet<int> m_TempEntitiesNeedCheck;

	public string className { get; set; } = "AreaTriggerSystem";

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
			MJLog.LogError("AreaTriggerSystem初始化失败, 传入了一个InvalidEntityHandle", ELogModule.AreaTriggerAct);
			return;
		}
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			MJLog.LogError("AreaTriggerBuffSystem初始化失败, 并非WorldItemEntity", ELogModule.AreaTriggerAct);
			return;
		}
		m_TriggeredEntities = AzurCollectionPool<HashSet<int>, int>.Get();
		m_TempEntitiesNeedCheck = AzurCollectionPool<HashSet<int>, int>.Get();
		if (worldItemEntity.model is ICollider collider)
		{
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, OnCollisionProbeEnter);
			collider.AddCollisionProbeExitHandler(null, isTrigger: true, ECollisionMask.Hero, OnCollisionProbeExit);
		}
		worldItemEntity.handler.AddOnColliderActiveChangeHandler(OnCollidersActive);
		AzurWorld.AreaTriggerActionMgr.AddAreaTrigger(worldItemEntity.data.worldMapId, worldItemEntity.data.entityId);
		EventManager.AddEvent(EEventType.SwitchHeroEntityStart, OnPlayerChangeCharacter);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EFormationAllDying, OnPlayerCharacterAllDied);
	}

	public void OnReset()
	{
		RemoveAllTriggered();
		if (TryGetWorldItemEntity(out var worldItemEntity))
		{
			worldItemEntity.handler.RemoveOnColliderActiveChangeHandler(OnCollidersActive);
			if (worldItemEntity.model is ICollider collider)
			{
				collider.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, OnCollisionProbeEnter);
				collider.RemoveCollisionProbeExitHandler(null, ECollisionMask.Hero, OnCollisionProbeExit);
			}
			AzurWorld.AreaTriggerActionMgr.RemoveAreaTrigger(worldItemEntity.data.worldMapId);
		}
		EventManager.RemoveEvent(EEventType.SwitchHeroEntityStart, OnPlayerChangeCharacter);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EFormationAllDying, OnPlayerCharacterAllDied);
		AzurCollectionPool<HashSet<int>, int>.Release(m_TriggeredEntities);
		m_TriggeredEntities = null;
		if (m_TempEntitiesNeedCheck != null)
		{
			AzurCollectionPool<HashSet<int>, int>.Release(m_TempEntitiesNeedCheck);
			m_TempEntitiesNeedCheck = null;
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
			RemoveAllTriggered();
		}
	}

	private void RemoveAllTriggered()
	{
		SetAllTriggerEntityOut();
		m_TriggeredEntities.Clear();
	}

	private void SetAllTriggerEntityOut()
	{
		if (!TryGetWorldItemEntity(out var worldItemEntity) || m_TriggeredEntities == null)
		{
			return;
		}
		foreach (int triggeredEntity in m_TriggeredEntities)
		{
			if (!EntityManager.IsEntityDead(triggeredEntity))
			{
				AzurWorld.AreaTriggerActionMgr.UpdateAreaTrigger(worldItemEntity.data.worldMapId, triggeredEntity, AreaUnitDiffState.Out, isPlayerChangeFire: false);
			}
		}
	}

	private void CheckMainPlayerTrigger(int entityId, bool isAdd)
	{
		if (entityId == EntityManager.ControllingHeroEntity.entity.data.entityId && EntityManager.ControllingHeroEntity.entity.data is Lens.Gameplay.Modules.BigWorld.HeroData { isPhotoHero: false })
		{
			TryFireTrigger(entityId, isAdd);
		}
	}

	private void TryFireTrigger(int entityId, bool isAdd, bool isPlayerChange = false)
	{
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			MJLog.LogError("AreaTriggerBuffSystem 触发Buff失败, 获取不到自身Entity", ELogModule.AreaTriggerAct);
		}
		else if (isAdd)
		{
			if (!m_TriggeredEntities.Contains(entityId))
			{
				m_TriggeredEntities.Add(entityId);
				AzurWorld.AreaTriggerActionMgr.UpdateAreaTrigger(worldItemEntity.data.worldMapId, entityId, AreaUnitDiffState.In, isPlayerChange);
			}
		}
		else if (m_TriggeredEntities.Contains(entityId))
		{
			m_TriggeredEntities.Remove(entityId);
			AzurWorld.AreaTriggerActionMgr.UpdateAreaTrigger(worldItemEntity.data.worldMapId, entityId, AreaUnitDiffState.Out, isPlayerChange);
		}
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

	public void OnUpdate()
	{
		CheckCachedEntities();
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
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

	private void OnPlayerChangeCharacter(EEventType eventType, BaseEventArgs args)
	{
		if (args is CommonTwoIntEventArgs { int1Arg: var int1Arg, int2Arg: var int2Arg } && m_TriggeredEntities.Contains(int1Arg))
		{
			TryFireTrigger(int1Arg, isAdd: false, isPlayerChange: true);
			if (!m_TriggeredEntities.Contains(int2Arg))
			{
				TryFireTrigger(int2Arg, isAdd: true, isPlayerChange: true);
			}
		}
	}

	private void OnPlayerCharacterAllDied(EPlayerEvent eventId, VarList args)
	{
		HeroEntity entity = EntityManager.ControllingHeroEntity.GetEntity<HeroEntity>();
		if (entity != null)
		{
			TryFireTrigger(entity.data.entityId, isAdd: false);
		}
	}
}
