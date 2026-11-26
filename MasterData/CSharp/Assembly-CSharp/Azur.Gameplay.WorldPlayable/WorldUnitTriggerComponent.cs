using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class WorldUnitTriggerComponent : AzurUnitComponentBase
{
	private Component m_ColliderComp;

	private TriggerCallback m_TriggerCallback;

	private Collider m_PreCollider;

	internal override void OnInit()
	{
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
			component.InternalOnInstanceCreated += OnInstanceCreated;
			component.InternalOnInstanceDestroy -= OnInstanceDestroy;
			component.InternalOnInstanceDestroy += OnInstanceDestroy;
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		RemoveAddedCustomTriggerCollider();
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
			component.InternalOnInstanceDestroy -= OnInstanceDestroy;
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		if (belongObject?.belongUnit != null && belongObject.Cfg.dynamicsPropertyType == EPlayableObjectDynamicsPropertyType.CustomTrigger && comp is WorldUnitInstanceComponent { entity: var entity } worldUnitInstanceComponent)
		{
			GameObject gameObject = entity?.GetTransform()?.gameObject;
			if (!gameObject)
			{
				gameObject = worldUnitInstanceComponent.worldInstance?.gameObject;
			}
			if ((bool)gameObject)
			{
				UpdateCustomTriggerCollider(belongObject.Cfg, gameObject);
			}
		}
	}

	private void OnInstanceDestroy(AzurUnitInstanceComponentBase comp)
	{
		if (belongObject?.belongUnit != null)
		{
			_ = belongObject.Cfg.dynamicsPropertyType;
			_ = 2;
		}
	}

	private void RemoveAddedCustomTriggerCollider()
	{
		if (m_ColliderComp != null)
		{
			UnityEngine.Object.Destroy(m_ColliderComp);
			m_ColliderComp = null;
		}
		if (m_TriggerCallback != null)
		{
			m_TriggerCallback.collider = m_PreCollider;
			m_TriggerCallback = null;
		}
		m_PreCollider = null;
	}

	private void UpdateCustomTriggerCollider(PlayableObjectConfig config, GameObject go)
	{
		if (go == null || config == null || config.dynamicsProperty == null || config.dynamicsPropertyType != EPlayableObjectDynamicsPropertyType.CustomTrigger)
		{
			return;
		}
		RemoveAddedCustomTriggerCollider();
		config.dynamicsProperty.GetConfigValue<int>("ColliderType", out var value);
		Type type = null;
		switch (value)
		{
		case 3:
			type = typeof(SphereCollider);
			break;
		case 2:
			type = typeof(BoxCollider);
			break;
		case 1:
			type = typeof(CapsuleCollider);
			break;
		}
		if (type == null)
		{
			return;
		}
		Collider[] componentsInChildren = go.GetComponentsInChildren<Collider>();
		foreach (Collider obj in componentsInChildren)
		{
			obj.enabled = false;
			obj.isTrigger = false;
		}
		m_ColliderComp = go.AddComponent(type);
		if (m_ColliderComp is Collider collider)
		{
			collider.enabled = true;
			collider.isTrigger = true;
			m_TriggerCallback = go.GetComponent<TriggerCallback>();
			if (m_TriggerCallback != null)
			{
				m_PreCollider = m_TriggerCallback.collider;
				m_TriggerCallback.collider = collider;
			}
		}
		if (m_ColliderComp is SphereCollider sphereCollider)
		{
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterX", out var value2);
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterY", out var value3);
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterZ", out var value4);
			config.dynamicsProperty.GetConfigValue<float>("ColliderRadius", out var value5);
			sphereCollider.center = new Vector3(value2, value3, value4);
			sphereCollider.radius = value5;
		}
		else if (m_ColliderComp is BoxCollider boxCollider)
		{
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterX", out var value6);
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterY", out var value7);
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterZ", out var value8);
			config.dynamicsProperty.GetConfigValue<float>("ColliderSizeX", out var value9);
			config.dynamicsProperty.GetConfigValue<float>("ColliderSizeY", out var value10);
			config.dynamicsProperty.GetConfigValue<float>("ColliderSizeZ", out var value11);
			boxCollider.center = new Vector3(value6, value7, value8);
			boxCollider.size = new Vector3(value9, value10, value11);
		}
		else if (m_ColliderComp is CapsuleCollider capsuleCollider)
		{
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterX", out var value12);
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterY", out var value13);
			config.dynamicsProperty.GetConfigValue<float>("ColliderCenterZ", out var value14);
			config.dynamicsProperty.GetConfigValue<float>("ColliderRadius", out var value15);
			config.dynamicsProperty.GetConfigValue<float>("ColliderHeight", out var value16);
			capsuleCollider.center = new Vector3(value12, value13, value14);
			capsuleCollider.radius = value15;
			capsuleCollider.height = value16;
		}
	}
}
