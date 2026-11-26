using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableEntityTriggerComponent : PlayableObjectComponent
{
	private ICollider m_ModelCollider;

	private HashSet<EEntityType> m_EnterEntityTypes = new HashSet<EEntityType>();

	private HashSet<EEntityType> m_ExitEntityTypes = new HashSet<EEntityType>();

	private HashSet<EEntityType> m_EnterTriggeredEntityTypes = new HashSet<EEntityType>();

	private Action<EEntityType> m_OnEnterTrigger;

	private Action<EEntityType> m_OnExitTrigger;

	private List<EEntityType> m_CachedEnterEntityTypes;

	private List<EEntityType> m_CachedExitEntityTypes;

	private bool m_InstanceCallbackRegistered;

	protected override void OnCreate()
	{
		if (m_EnterEntityTypes == null)
		{
			m_EnterEntityTypes = new HashSet<EEntityType>();
		}
		m_EnterEntityTypes.Clear();
		if (m_ExitEntityTypes == null)
		{
			m_ExitEntityTypes = new HashSet<EEntityType>();
		}
		m_ExitEntityTypes.Clear();
		if (m_EnterTriggeredEntityTypes == null)
		{
			m_EnterTriggeredEntityTypes = new HashSet<EEntityType>();
		}
		m_EnterTriggeredEntityTypes.Clear();
		m_CachedEnterEntityTypes = null;
		m_CachedExitEntityTypes = null;
		m_InstanceCallbackRegistered = false;
	}

	protected override void OnDispose()
	{
		InternalUnregisterEnterTrigger();
		InternalUnregisterExitTrigger();
		UnregisterInstanceCreateCallback();
		m_ModelCollider = null;
		m_EnterEntityTypes.Clear();
		m_EnterTriggeredEntityTypes.Clear();
		m_ExitEntityTypes.Clear();
		m_OnEnterTrigger = null;
		m_OnExitTrigger = null;
		m_CachedEnterEntityTypes = null;
		m_CachedExitEntityTypes = null;
	}

	public void RegisterEnterTrigger(List<EEntityType> entityTypes, Action<EEntityType> onEnterTrigger)
	{
		m_OnEnterTrigger = onEnterTrigger;
		m_CachedEnterEntityTypes = new List<EEntityType>(entityTypes);
		EnsureCollider();
		InternalRegisterEnterTrigger(entityTypes);
		EnsureInstanceCreateCallback();
	}

	public void RegisterExitTrigger(List<EEntityType> entityTypes, Action<EEntityType> onExitTrigger)
	{
		m_OnExitTrigger = onExitTrigger;
		m_CachedExitEntityTypes = new List<EEntityType>(entityTypes);
		EnsureCollider();
		InternalRegisterExitTrigger(entityTypes);
		EnsureInstanceCreateCallback();
	}

	private void EnsureCollider()
	{
		if (playableObjectBase.TryGetWorldEntity(out var entityHandle))
		{
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (entity != null)
			{
				m_ModelCollider = entity.model as ICollider;
			}
		}
	}

	private void EnsureInstanceCreateCallback()
	{
		if (!m_InstanceCallbackRegistered)
		{
			playableObjectBase.RegisterInstanceCreateCallback(OnInstanceRecreated);
			m_InstanceCallbackRegistered = true;
		}
	}

	private void UnregisterInstanceCreateCallback()
	{
		if (m_InstanceCallbackRegistered)
		{
			playableObjectBase.UnregisterInstanceCreateCallback(OnInstanceRecreated);
			m_InstanceCallbackRegistered = false;
		}
	}

	private void OnInstanceRecreated(AzurUnitInstanceComponentBase comp)
	{
		EnsureCollider();
		if (m_CachedEnterEntityTypes != null)
		{
			InternalRegisterEnterTrigger(m_CachedEnterEntityTypes);
		}
		if (m_CachedExitEntityTypes != null)
		{
			InternalRegisterExitTrigger(m_CachedExitEntityTypes);
		}
	}

	private void InternalRegisterEnterTrigger(List<EEntityType> entityTypes)
	{
		InternalUnregisterEnterTrigger();
		m_EnterEntityTypes.Clear();
		m_EnterTriggeredEntityTypes.Clear();
		if (m_ModelCollider == null)
		{
			return;
		}
		foreach (EEntityType entityType in entityTypes)
		{
			m_EnterEntityTypes.Add(entityType);
		}
		m_ModelCollider.AddTriggerEnterHandler(null, OnTriggerEnterTrigger);
		m_ModelCollider.AddTriggerStayHandler(null, OnTriggerStayCollider);
		foreach (EEntityType enterEntityType in m_EnterEntityTypes)
		{
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(enterEntityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				m_ModelCollider.AddCollisionProbeEnterHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeEnter);
			}
		}
	}

	private void InternalUnregisterEnterTrigger()
	{
		m_ModelCollider?.RemoveTriggerEnterHandler(null, OnTriggerEnterTrigger);
		m_ModelCollider?.RemoveTriggerStayHandler(null, OnTriggerStayCollider);
		foreach (EEntityType enterEntityType in m_EnterEntityTypes)
		{
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(enterEntityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				m_ModelCollider?.RemoveCollisionProbeEnterHandler(null, collisionLayerFromEntityType, OnCollisionProbeEnter);
			}
		}
	}

	private void OnTriggerEnterTrigger(Collider collider)
	{
		TriggerEnterAct(CollisionManager.GetEntityFromCollider(collider).entityHandle);
	}

	private void OnTriggerStayCollider(Collider collider)
	{
		if (m_EnterTriggeredEntityTypes.Count == m_EnterEntityTypes.Count)
		{
			m_ModelCollider.RemoveTriggerStayHandler(null, OnTriggerStayCollider);
			return;
		}
		EntityHandle entityHandle = CollisionManager.GetEntityFromCollider(collider).entityHandle;
		if (entityHandle != null && entityHandle.IsValid() && !m_EnterTriggeredEntityTypes.Contains(entityHandle.entity.data.entityType))
		{
			TriggerEnterAct(entityHandle);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe)
		{
			TriggerEnterAct(entityCollisionProbe.entityHandle);
		}
	}

	private void TriggerEnterAct(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			EEntityType entityType = entityHandle.entity.data.entityType;
			if (m_EnterEntityTypes.Contains(entityType))
			{
				m_EnterTriggeredEntityTypes.Add(entityType);
				m_OnEnterTrigger?.Invoke(entityType);
			}
		}
	}

	private void InternalRegisterExitTrigger(List<EEntityType> entityTypes)
	{
		InternalUnregisterExitTrigger();
		m_ExitEntityTypes.Clear();
		if (m_ModelCollider == null)
		{
			return;
		}
		foreach (EEntityType entityType in entityTypes)
		{
			m_ExitEntityTypes.Add(entityType);
		}
		m_ModelCollider.AddTriggerExitHandler(null, OnTriggerExitTrigger);
		foreach (EEntityType exitEntityType in m_ExitEntityTypes)
		{
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(exitEntityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				m_ModelCollider.AddCollisionProbeExitHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeExit);
			}
		}
	}

	private void InternalUnregisterExitTrigger()
	{
		m_ModelCollider?.RemoveTriggerExitHandler(null, OnTriggerExitTrigger);
		foreach (EEntityType exitEntityType in m_ExitEntityTypes)
		{
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(exitEntityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				m_ModelCollider?.RemoveCollisionProbeExitHandler(null, collisionLayerFromEntityType, OnCollisionProbeExit);
			}
		}
	}

	private void OnTriggerExitTrigger(Collider collider)
	{
		TriggerExitAct(CollisionManager.GetEntityFromCollider(collider).entityHandle);
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe)
		{
			TriggerExitAct(entityCollisionProbe.entityHandle);
		}
	}

	private void TriggerExitAct(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			EEntityType entityType = entityHandle.entity.data.entityType;
			if (m_ExitEntityTypes.Contains(entityType))
			{
				m_OnExitTrigger?.Invoke(entityType);
			}
		}
	}
}
