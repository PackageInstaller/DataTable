using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveCollisionProbeSystem : ISystem, IClass, ITransmit, IUpdate, IEntityCollisionProbe, ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent
{
	public const float DEFAULT_CHECK_RADIUS = 0.3f;

	public const float DEFAULT_MOUNT_CHECK_RADIUS = 0.3f;

	private EntityHandle m_EntityHandle;

	private ECollisionMask m_Mask;

	private bool m_IsRegisterCollision;

	private float m_CollisionRadius;

	private float m_OriginCollisionRadius;

	private Vector3 m_ProbeLocalOffset;

	private LocalWeatherProbe m_LocalWeatherProbe = new LocalWeatherProbe();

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
			if (m_EntityHandle == null || !m_EntityHandle.IsValid())
			{
				return false;
			}
			Entity entity = m_EntityHandle.GetEntity<Entity>();
			if (entity == null || !entity.data.active || (entity is AliveEntity aliveEntity && aliveEntity.data.controlProperty.background))
			{
				return false;
			}
			return true;
		}
	}

	public void OnReset()
	{
		UnRegisterPetStateEvent();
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
		m_LocalWeatherProbe.Dispose();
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
				m_LocalWeatherProbe.Initialize(m_EntityHandle);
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
		case EEntityType.Pet:
			m_Mask = ECollisionMask.Pet;
			RegisterPetStateEvent();
			break;
		}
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
			if (data != null && data.entityType == EEntityType.Mount)
			{
				HeroEntity entity = m_EntityHandle.GetEntity<HeroEntity>();
				bool flag = mountEntity2.data.rider == m_EntityHandle;
				if ((m_IsRegisterCollision && entity != null) & flag)
				{
					m_CollisionRadius = GetCheckRadiusFromMountPetUnitCollider(mountEntity2);
				}
			}
			break;
		}
		case ETransmitType.SetControlEntity:
			if (m_EntityHandle.entity is HeroEntity && m_IsRegisterCollision)
			{
				m_CollisionRadius = m_OriginCollisionRadius;
				m_ProbeLocalOffset = new Vector3(0f, m_CollisionRadius, 0f);
			}
			break;
		case ETransmitType.UnsetControlEntity:
			if (m_IsRegisterCollision && m_EntityHandle.entity is HeroEntity && EntityManager.ControllingEntity?.entity is MountEntity mountEntity && mountEntity.data.entityType == EEntityType.Mount && mountEntity.data.rider?.entity == m_EntityHandle.entity)
			{
				m_CollisionRadius = GetCheckRadiusFromMountPetUnitCollider(mountEntity);
				m_ProbeLocalOffset = new Vector3(0f, 0f, 0f);
			}
			break;
		case ETransmitType.RegisterCollisionProbe:
			if (args is RegisterCollisionProbeArgs registerCollisionProbeArgs2)
			{
				if (registerCollisionProbeArgs2.mask == ECollisionMask.None)
				{
					MJLog.LogError("[AliveCollisionProbeSystem] 注册碰撞探针时发现对应mask不合法,注册失败", m_EntityHandle, ELogModule.Collider);
				}
				else if (!m_IsRegisterCollision)
				{
					m_Mask = registerCollisionProbeArgs2.mask;
					RegisterCollision(registerCollisionProbeArgs2.radius);
				}
			}
			break;
		case ETransmitType.UnRegisterCollisionProbe:
			UnRegisterCollision();
			break;
		case ETransmitType.UpdateCollisionProbeRadius:
			if (args is RegisterCollisionProbeArgs registerCollisionProbeArgs)
			{
				float collisionRadius = ((registerCollisionProbeArgs.radius > 0f) ? registerCollisionProbeArgs.radius : m_OriginCollisionRadius);
				m_CollisionRadius = collisionRadius;
				m_ProbeLocalOffset = new Vector3(0f, m_CollisionRadius, 0f);
			}
			break;
		case ETransmitType.UpdateCollisionProbeOffset:
			if (args is UpdateCollisionProbeOffsetArgs updateCollisionProbeOffsetArgs)
			{
				m_ProbeLocalOffset = updateCollisionProbeOffsetArgs.offset;
			}
			break;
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
	}

	private void RegisterPetStateEvent()
	{
		PetEntity petEntity = m_EntityHandle?.GetEntity<PetEntity>();
		if (petEntity != null)
		{
			petEntity.data.RegisterPetStateChangeEvent(OnPetStateChanged);
			OnPetStateChanged();
		}
	}

	private void UnRegisterPetStateEvent()
	{
		if ((m_Mask & ECollisionMask.Pet) != ECollisionMask.None)
		{
			(m_EntityHandle?.GetEntity<PetEntity>())?.data.RemovePetStateChangeEvent(OnPetStateChanged);
		}
	}

	private void OnPetStateChanged()
	{
		PetEntity petEntity = m_EntityHandle?.GetEntity<PetEntity>();
		if (petEntity == null)
		{
			return;
		}
		if (petEntity.data.petState == 1 || petEntity.data.petState == 3)
		{
			if (petEntity.data.active && !m_IsRegisterCollision)
			{
				m_Mask = ECollisionMask.Pet;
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

	private float GetCheckRadiusFromMountPetUnitCollider(AliveEntity entity)
	{
		if (entity.data.unitConfig == null)
		{
			return 0f;
		}
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(entity.data.unitConfig.id).colliderList;
		float a = 0f;
		if (colliderList != null && colliderList.Count == 4)
		{
			a = Mathf.Max(colliderList.get_Item(2), 0.5f * colliderList.get_Item(3));
		}
		return Mathf.Max(a, 0.3f);
	}

	private bool CheckIsMainControlHeroEntity(EntityHandle entityHandle)
	{
		return EntityManager.ControllingHeroEntity == entityHandle;
	}

	public override string ToString()
	{
		Entity entity = m_EntityHandle?.entity;
		if (entity != null)
		{
			return "AliveCollisionProbeSystem(" + entity.DebugName + ")";
		}
		return "AliveCollisionProbeSystem";
	}

	public float4 GetProbe()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			Vector3 vector = ((m_ProbeLocalOffset == Vector3.zero) ? m_EntityHandle.entity.transform.position : m_EntityHandle.entity.transform.TransformPoint(m_ProbeLocalOffset));
			return new float4(vector, m_CollisionRadius);
		}
		return float4.zero;
	}

	private void RegisterCollision(float initRadius)
	{
		if (!m_IsRegisterCollision)
		{
			m_CollisionRadius = initRadius;
			m_OriginCollisionRadius = m_CollisionRadius;
			m_ProbeLocalOffset = new Vector3(0f, m_CollisionRadius, 0f);
			this.Register();
			m_IsRegisterCollision = true;
		}
	}

	private void UnRegisterCollision()
	{
		if (m_IsRegisterCollision)
		{
			this.UnRegister();
			m_Mask = ECollisionMask.None;
			m_IsRegisterCollision = false;
			m_CollisionRadius = 0f;
			m_OriginCollisionRadius = 0f;
			m_ProbeLocalOffset = Vector3.zero;
			m_LocalWeatherProbe.Dispose();
		}
	}
}
