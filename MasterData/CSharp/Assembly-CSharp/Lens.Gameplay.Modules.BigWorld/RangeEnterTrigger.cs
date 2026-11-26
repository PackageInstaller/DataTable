using System;
using Lens.Framework;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RangeEnterTrigger : IClass
{
	private ICollider m_TriggerCollider;

	private EEntityType m_TriggerEntityType;

	private bool m_IsInRange;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event Action<bool> EventOnInRangeChange;

	public void OnReset()
	{
		RemoveListener();
		m_IsInRange = false;
		m_TriggerCollider = null;
		EventOnInRangeChange = null;
	}

	public void Init(EntityHandle handle, EEntityType triggerEntityType)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		m_TriggerCollider = entity.model as ICollider;
		m_TriggerEntityType = triggerEntityType;
		AddListener();
	}

	private void AddListener()
	{
		if (m_TriggerCollider != null)
		{
			m_TriggerCollider.AddTriggerEnterHandler(null, OnTriggerEnterCollider);
			m_TriggerCollider.AddTriggerExitHandler(null, OnTriggerExitCollider);
			m_TriggerCollider.AddTriggerStayHandler(null, OnTriggerStayCollider);
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(m_TriggerEntityType, logErrorWhenCantGet: true);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				m_TriggerCollider.AddCollisionProbeEnterHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeEnter);
				m_TriggerCollider.AddCollisionProbeExitHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeExit);
				m_TriggerCollider.AddCollisionProbeStayHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeStay);
			}
		}
	}

	private void RemoveListener()
	{
		if (m_TriggerCollider != null)
		{
			m_TriggerCollider.RemoveTriggerEnterHandler(null, OnTriggerEnterCollider);
			m_TriggerCollider.RemoveTriggerExitHandler(null, OnTriggerExitCollider);
			m_TriggerCollider.RemoveTriggerStayHandler(null, OnTriggerStayCollider);
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(m_TriggerEntityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				m_TriggerCollider.RemoveCollisionProbeEnterHandler(null, collisionLayerFromEntityType, OnCollisionProbeEnter);
				m_TriggerCollider.RemoveCollisionProbeExitHandler(null, collisionLayerFromEntityType, OnCollisionProbeExit);
				m_TriggerCollider.RemoveCollisionProbeStayHandler(null, collisionLayerFromEntityType, OnCollisionProbeStay);
			}
		}
	}

	private void OnTriggerEnterCollider(Collider collider)
	{
		OnTriggerCollider(collider, isEnter: true);
	}

	private void OnTriggerExitCollider(Collider collider)
	{
		OnTriggerCollider(collider, isEnter: false);
	}

	private void OnTriggerStayCollider(Collider collider)
	{
		OnTriggerCollider(collider, isEnter: true);
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		OnTriggerCollisionProbe(probe, isEnter: true);
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		OnTriggerCollisionProbe(probe, isEnter: false);
	}

	private void OnCollisionProbeStay(ICollisionProbe probe)
	{
		OnTriggerCollisionProbe(probe, isEnter: true);
	}

	private void OnTriggerCollider(Collider collider, bool isEnter)
	{
		OnTriggerEntity(CollisionManager.GetEntityFromCollider(collider).entityHandle, isEnter);
	}

	private void OnTriggerCollisionProbe(ICollisionProbe probe, bool isEnter)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe)
		{
			OnTriggerEntity(entityCollisionProbe.entityHandle, isEnter);
		}
	}

	private void OnTriggerEntity(EntityHandle handle, bool isEnter)
	{
		if (isEnter != m_IsInRange && handle != null && handle.entity.data != null && handle.entity.data.entityType == m_TriggerEntityType)
		{
			m_IsInRange = isEnter;
			EventOnInRangeChange?.Invoke(isEnter);
		}
	}
}
