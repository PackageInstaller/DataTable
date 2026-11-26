using System.Globalization;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementCastSystem : ISystem, IClass, IUpdate, IEvent, ITransmit
{
	private const float C_DEFAULT_CHECK_TIME = 0.5f;

	private const int C_DEFAULT_ELEMENT_ID = 0;

	private EntityHandle m_EntityHandle;

	private float m_CheckTime;

	private int m_ElementId;

	private float m_StayTimer;

	private bool m_IsPlayerInRange;

	private bool m_IsActive = true;

	private TriggerCallback m_RegisteredTriggerCallback;

	private Collider m_TriggerCollider;

	public string className { get; set; } = "ElementCastSystem";

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		LoadExpandParams(entity);
		RegisterDetector();
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_IsActive || !m_IsPlayerInRange || m_ElementId <= 0 || m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return;
		}
		m_StayTimer += deltaTime;
		if (!(m_StayTimer < m_CheckTime))
		{
			m_StayTimer -= m_CheckTime;
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && controllingHeroEntity.GetEntity<AliveEntity>() != null)
			{
				AliveElementSystem.InjectElement(m_ElementId, 0, m_EntityHandle.entity.data.entityId, controllingHeroEntity.entity.data.entityId, AddElementStruct.DEFAULT, CustomBattleVerifyInfo.s_null, null, 0, null, 0, 0uL);
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnEvent(EEventType type, BaseEventArgs args)
	{
		if (type == EEventType.WorldItemSwitchGroupStateChange && args is WorldItemSwitchGroupStateChangeArgs worldItemSwitchGroupStateChangeArgs)
		{
			m_IsActive = worldItemSwitchGroupStateChangeArgs.isOn;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnReset()
	{
		UnregisterDetector();
		m_EntityHandle = null;
		m_IsPlayerInRange = false;
		m_IsActive = true;
		m_StayTimer = 0f;
		m_CheckTime = 0.5f;
		m_ElementId = 0;
	}

	private void RegisterDetector()
	{
		WorldItemEntity entity = m_EntityHandle.GetEntity<WorldItemEntity>();
		if (entity == null)
		{
			return;
		}
		ItemModelControl itemModelControl = entity.model as ItemModelControl;
		if (itemModelControl == null)
		{
			return;
		}
		foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
		{
			if (!(triggerCallback == null) && !(triggerCallback.collider == null) && triggerCallback.collider.isTrigger)
			{
				m_RegisteredTriggerCallback = triggerCallback;
				m_TriggerCollider = triggerCallback.collider;
				triggerCallback.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, OnHeroEnterRange);
				triggerCallback.AddCollisionProbeExit(ECollisionMask.Hero, isTrigger: true, OnHeroExitRange);
				break;
			}
		}
	}

	private void UnregisterDetector()
	{
		if (m_RegisteredTriggerCallback != null)
		{
			m_RegisteredTriggerCallback.RemoveCollisionProbeEnter(ECollisionMask.Hero, OnHeroEnterRange);
			m_RegisteredTriggerCallback.RemoveCollisionProbeExit(ECollisionMask.Hero, OnHeroExitRange);
			m_RegisteredTriggerCallback = null;
		}
	}

	private void OnHeroEnterRange(ICollisionProbe probe)
	{
		if (m_IsActive && (probe.kMask & ECollisionMask.Hero) != ECollisionMask.None && probe is IEntityCollisionProbe entityCollisionProbe)
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && entityCollisionProbe.entityHandle.entity.data.entityId == controllingHeroEntity.entity.data.entityId)
			{
				m_IsPlayerInRange = true;
				m_StayTimer = m_CheckTime;
			}
		}
	}

	private void OnHeroExitRange(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) != ECollisionMask.None && probe is IEntityCollisionProbe entityCollisionProbe)
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && entityCollisionProbe.entityHandle.entity.data.entityId == controllingHeroEntity.entity.data.entityId)
			{
				m_IsPlayerInRange = false;
				m_StayTimer = 0f;
			}
		}
	}

	private void LoadExpandParams(EntityHandle entity)
	{
		m_CheckTime = 0.5f;
		m_ElementId = 0;
		WorldItemEntity entity2 = entity.GetEntity<WorldItemEntity>();
		if (entity2 == null)
		{
			return;
		}
		WorldItemData data = entity2.data;
		if (data.worldMapId > 0)
		{
			TDWorldmap data2 = TDWorldmapTable.GetData(data.worldMapId, data.worldId);
			if (!(data2 == null))
			{
				TryOverrideFloat(data2, "checkTime", ref m_CheckTime);
				TryOverrideInt(data2, "elementId", ref m_ElementId);
			}
		}
	}

	private static void TryOverrideFloat(TDWorldmap config, string key, ref float field)
	{
		string expandParam = config.GetExpandParam(key);
		if (!string.IsNullOrEmpty(expandParam) && float.TryParse(expandParam, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var result))
		{
			field = result;
		}
	}

	private static void TryOverrideInt(TDWorldmap config, string key, ref int field)
	{
		string expandParam = config.GetExpandParam(key);
		if (!string.IsNullOrEmpty(expandParam) && int.TryParse(expandParam, out var result))
		{
			field = result;
		}
	}
}
