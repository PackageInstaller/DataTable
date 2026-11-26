using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableCollisionProbeComponent : PlayableObjectComponent
{
	public struct CollisionData
	{
		public ECollisionMask collisionMask;

		public EColliderDefinitionType collisionType;
	}

	private CollisionData m_CollisionData;

	private Action<int, ICollisionProbe> m_OnCollision;

	private WorldUnitInstanceComponent m_ActiveWuc;

	public void Setup(CollisionData data, Action<int, ICollisionProbe> onCollision)
	{
		m_CollisionData = data;
		m_OnCollision = onCollision;
		playableObjectBase.UnregisterInstanceCreateCallback(OnInstanceCreated);
		playableObjectBase.UnregisterInstanceDestroyCallback(OnInstanceDestroyed);
		playableObjectBase.RegisterInstanceCreateCallback(OnInstanceCreated, invokeCallbackIfCreated: true);
		playableObjectBase.RegisterInstanceDestroyCallback(OnInstanceDestroyed, invokeCallbackIfDestroyed: true);
	}

	public void ClearProbe()
	{
		playableObjectBase.UnregisterInstanceCreateCallback(OnInstanceCreated);
		playableObjectBase.UnregisterInstanceDestroyCallback(OnInstanceDestroyed);
		m_CollisionData = default;
		if (m_ActiveWuc != null)
		{
			UnregisterProbe(m_ActiveWuc);
		}
		m_ActiveWuc = null;
		m_OnCollision = null;
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (comp is WorldUnitInstanceComponent { entity: not null } worldUnitInstanceComponent && worldUnitInstanceComponent.entity.IsValid())
		{
			m_ActiveWuc = worldUnitInstanceComponent;
			RegisterProbe(worldUnitInstanceComponent);
		}
	}

	private void OnInstanceDestroyed(AzurUnitInstanceComponentBase comp)
	{
		if (comp is WorldUnitInstanceComponent { entity: not null } worldUnitInstanceComponent && worldUnitInstanceComponent.entity.IsValid())
		{
			UnregisterProbe(worldUnitInstanceComponent);
		}
		m_ActiveWuc = null;
	}

	private void RegisterProbe(WorldUnitInstanceComponent wuc)
	{
		wuc.entity.data.SetCollisionType((int)m_CollisionData.collisionType);
		List<TriggerCallback> triggerCallbacks = GetTriggerCallbacks(wuc);
		if (triggerCallbacks == null)
		{
			return;
		}
		foreach (TriggerCallback item in triggerCallbacks)
		{
			if ((bool)item)
			{
				item.RemoveCollisionProbeEnter(m_CollisionData.collisionMask, ProbeCallback);
				item.AddCollisionProbeEnter(m_CollisionData.collisionMask, item.collider.isTrigger, ProbeCallback);
			}
		}
	}

	private void ProbeCallback(ICollisionProbe probe)
	{
		m_OnCollision?.Invoke(playableObjectBase.id, probe);
	}

	private void UnregisterProbe(WorldUnitInstanceComponent wuc)
	{
		List<TriggerCallback> triggerCallbacks = GetTriggerCallbacks(wuc);
		if (triggerCallbacks == null)
		{
			return;
		}
		foreach (TriggerCallback item in triggerCallbacks)
		{
			if ((bool)item)
			{
				item.RemoveCollisionProbeEnter(m_CollisionData.collisionMask, ProbeCallback);
			}
		}
	}

	private List<TriggerCallback> GetTriggerCallbacks(WorldUnitInstanceComponent wuc)
	{
		IModel model = wuc.entity.model;
		if (model is ItemModelControl itemModelControl)
		{
			return itemModelControl.triggerCallbacks;
		}
		if (model is ModelControl modelControl)
		{
			return modelControl.triggerCallbacks;
		}
		return null;
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		ClearProbe();
	}
}
