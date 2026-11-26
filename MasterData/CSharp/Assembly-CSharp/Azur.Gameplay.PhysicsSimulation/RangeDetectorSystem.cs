using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

[Obsolete("使用CollisionDispatch代替")]
public class RangeDetectorSystem : ISystem, IClass, ITransmit, IUpdate, IEntityCollisionProbe, ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent
{
	public const float DEFAULT_CHECK_RADIUS = 0.3f;

	public const float DEFAULT_MOUNT_CHECK_RADIUS = 0.3f;

	private EntityHandle m_EntityHandle;

	private ECollisionMask m_Mask;

	private bool m_IsRegisterCollision;

	private float m_InitRadius;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "RangeDetectorSystem";

	public bool isUpdateFrameAble => true;

	public EntityHandle entityHandle => m_EntityHandle;

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public HashSet<ICollisionField> m_TriggeredFields { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public ECollisionMask kMask => m_Mask;

	public bool Enabled
	{
		get
		{
			if (m_EntityHandle != null)
			{
				return m_EntityHandle.IsValid();
			}
			return false;
		}
	}

	public void OnReset()
	{
		UnRegisterCollision();
		m_EntityHandle = null;
	}

	public async UniTask Initialize(EntityHandle handle)
	{
		if (!handle.IsValid())
		{
			return;
		}
		Entity entity = handle.entity;
		if (!(entity is AliveEntity aliveEntity))
		{
			return;
		}
		m_EntityHandle = handle;
		switch (entity.data.entityType)
		{
		case EEntityType.Hero:
			if (aliveEntity.data.isMainControl && entity is HeroEntity heroEntity && !heroEntity.data.IsAIControl)
			{
				_ = EntityManager.ControllingHeroEntity;
				_ = m_EntityHandle;
				float initRadius = GetCheckRadiusFromUnitCollider();
				m_Mask = ECollisionMask.Hero;
				RegisterCollision(initRadius);
			}
			break;
		case EEntityType.ControllableEntity:
			if (aliveEntity.data.isMainControl)
			{
				CheckIsMainControlHeroEntity(m_EntityHandle);
				float initRadius = GetCheckRadiusFromUnitCollider();
				m_Mask = ECollisionMask.ControllableEntity;
				RegisterCollision(initRadius);
			}
			break;
		case EEntityType.NPC:
		{
			float initRadius = GetCheckRadiusFromUnitCollider() * 2f;
			m_Mask = ECollisionMask.NPC;
			RegisterCollision(initRadius);
			break;
		}
		}
	}

	private void OnHeroTriggerEnter(IRangeItem obj)
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return;
		}
		switch (type)
		{
		case ETransmitType.SwitchHeroComplete:
		{
			if (m_EntityHandle.entity.data.entityType != EEntityType.Hero)
			{
				break;
			}
			MountEntity mountEntity2 = EntityManager.ControllingEntity?.GetEntity<MountEntity>();
			if (mountEntity2 == null)
			{
				break;
			}
			MountData data = mountEntity2.data;
			if (data == null || data.entityType != EEntityType.Mount)
			{
				break;
			}
			HeroEntity entity = m_EntityHandle.GetEntity<HeroEntity>();
			bool flag = mountEntity2.data.rider == m_EntityHandle;
			if (m_IsRegisterCollision)
			{
				float radius2 = -1f;
				if (entity != null && flag)
				{
					radius2 = GetCheckRadiusFromMountPetUnitCollider(mountEntity2);
				}
				UpdateCollisionRadius(radius2);
			}
			break;
		}
		case ETransmitType.SetControlEntity:
			if (m_IsRegisterCollision)
			{
				UpdateCollisionRadius();
			}
			break;
		case ETransmitType.UnsetControlEntity:
		{
			float radius = -1f;
			if (m_EntityHandle.entity is HeroEntity && EntityManager.ControllingEntity?.entity is MountEntity mountEntity && mountEntity.data.entityType == EEntityType.Mount && mountEntity.data.rider?.entity == m_EntityHandle.entity)
			{
				radius = GetCheckRadiusFromMountPetUnitCollider(mountEntity);
			}
			if (m_IsRegisterCollision)
			{
				UpdateCollisionRadius(radius);
			}
			break;
		}
		}
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		OnUpdateInternal(deltaTime);
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnLateUpdate()
	{
	}

	protected void OnUpdateInternal(float deltaTime)
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			CheckPetState();
		}
	}

	private void CheckPetState()
	{
		PetEntity entity = m_EntityHandle.GetEntity<PetEntity>();
		if (entity == null)
		{
			return;
		}
		if (entity.data.petState == 1 || entity.data.petState == 3)
		{
			if (entity.data.active && !m_IsRegisterCollision)
			{
				RegisterCollision(0f);
			}
		}
		else if (m_IsRegisterCollision)
		{
			UnRegisterCollision();
		}
	}

	private float GetCheckRadiusFromUnitCollider()
	{
		EntityHandle entityHandle = m_EntityHandle;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return 0f;
		}
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity.data.unitConfig == null)
		{
			return 0f;
		}
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(entity.data.unitConfig.id).colliderList;
		if (colliderList != null && colliderList.Count == 4)
		{
			return Mathf.Min(colliderList.get_Item(2), colliderList.get_Item(3));
		}
		return 0.3f;
	}

	private float GetCheckRadiusFromMountPetUnitCollider(MountEntity petEntity)
	{
		if (petEntity.data.unitConfig == null)
		{
			return 0f;
		}
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(petEntity.data.unitConfig.id).colliderList;
		float a = 0f;
		if (colliderList != null && colliderList.Count == 4)
		{
			a = Mathf.Max(colliderList.get_Item(2), colliderList.get_Item(3));
		}
		return Mathf.Max(a, 0.3f);
	}

	private bool CheckIsMainControlHeroEntity(EntityHandle entityHandle)
	{
		return EntityManager.ControllingHeroEntity == entityHandle;
	}

	public float4 GetProbe()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			return new float4(m_EntityHandle.entity.transform.position, 0.4f);
		}
		return float4.zero;
	}

	private void RegisterCollision(float initRadius)
	{
		if (!m_IsRegisterCollision)
		{
			m_InitRadius = initRadius;
			this.Register();
			m_IsRegisterCollision = true;
		}
	}

	private void UnRegisterCollision()
	{
		if (m_IsRegisterCollision)
		{
			this.UnRegister();
			m_IsRegisterCollision = false;
			m_InitRadius = 0f;
		}
	}

	private void UpdateCollisionRadius(float radius = -1f)
	{
		_ = m_IsRegisterCollision;
	}
}
