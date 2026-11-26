using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("解谜 物件触发器触发时(多物件)", 0)]
[Color("ff78e5")]
[Category("世界/解谜")]
[Description("支持多次调用注册多个Entity的触发盒监控，每个物件独立注册/注销")]
public class PuzzleRangeTriggerMulti : WorldFlowNode
{
	private struct RegisteredEntry
	{
		public EntityHandle entityHandle;

		public ICollider collider;

		public string triggerName;

		public Action<Collider> triggerEnter;

		public Action<Collider> triggerStay;

		public Action<Collider> triggerExit;

		public Action<ICollisionProbe> probeEnter;

		public Action<ICollisionProbe> probeStay;

		public Action<ICollisionProbe> probeExit;
	}

	private FlowOutput m_OnTriggerEnter;

	private FlowOutput m_OnTriggerExit;

	private FlowOutput m_OnTriggerStay;

	private EntityHandle m_TriggeredEntity;

	private EntityHandle m_TriggerSourceEntity;

	private EntityInput<EntityHandle> m_EntityInput;

	[Name("指定检测者类型（优先生效）", 0)]
	public ECollisionMask detectorType;

	public EEntityType entityType;

	private ValueInput<bool> m_AutoUnregisterAfterTriggered;

	private ValueInput<string> m_TriggerNameInput;

	private readonly List<RegisteredEntry> m_RegisteredEntries = new List<RegisteredEntry>();

	private readonly Dictionary<int, HashSet<int>> m_TriggeredEntityIdsBySource = new Dictionary<int, HashSet<int>>();

	private bool m_SwitchHeroEventRegistered;

	protected override void RegisterPorts()
	{
		m_OnTriggerEnter = AddFlowOutput("进入触发范围时");
		m_OnTriggerExit = AddFlowOutput("离开触发范围时");
		m_OnTriggerStay = AddFlowOutput("在触发范围内时");
		AddValueOutput("Entity", () => m_TriggeredEntity);
		AddValueOutput("Trigger Entity(触发器本身)", () => m_TriggerSourceEntity);
		AddFlowInput("注册触发", OnRegisterIn);
		AddFlowInput("停止全部触发", OnUnregisterAllIn);
		AddFlowInput("停止单个触发", OnUnregisterSingleIn);
		m_EntityInput = AddEntityInput<EntityHandle>("目标物件Entity");
		m_AutoUnregisterAfterTriggered = AddValueInput<bool>("触发一次进出范围后停止该物件触发");
		m_TriggerNameInput = AddValueInput<string>("触发盒节点名");
	}

	protected override void OnStop()
	{
		UnregisterAll();
	}

	private void OnRegisterIn(Flow flow)
	{
		EntityHandle value = m_EntityInput.value;
		if (value == null)
		{
			value = entity;
		}
		if (value == null || !value.IsValid())
		{
			return;
		}
		for (int i = 0; i < m_RegisteredEntries.Count; i++)
		{
			if (m_RegisteredEntries.get_Item(i).entityHandle == value)
			{
				return;
			}
		}
		RegisterSingle(value);
	}

	private void OnUnregisterAllIn(Flow flow)
	{
		UnregisterAll();
	}

	private void OnUnregisterSingleIn(Flow flow)
	{
		EntityHandle value = m_EntityInput.value;
		if (value == null)
		{
			value = entity;
		}
		if (value == null)
		{
			return;
		}
		for (int num = m_RegisteredEntries.Count - 1; num >= 0; num--)
		{
			if (m_RegisteredEntries.get_Item(num).entityHandle == value)
			{
				UnregisterEntry(m_RegisteredEntries.get_Item(num));
				m_RegisteredEntries.RemoveAt(num);
				break;
			}
		}
	}

	private void RegisterSingle(EntityHandle handle)
	{
		ICollider colliderFromHandle = GetColliderFromHandle(handle);
		if (colliderFromHandle == null)
		{
			return;
		}
		string triggerName = (string.IsNullOrEmpty(m_TriggerNameInput.value) ? null : m_TriggerNameInput.value);
		ECollisionMask eCollisionMask = GetDetectorType();
		bool flag = eCollisionMask != ECollisionMask.None;
		RegisteredEntry item = new RegisteredEntry
		{
			entityHandle = handle,
			collider = colliderFromHandle,
			triggerName = triggerName
		};
		EntityHandle capturedHandle = handle;
		bool flag2 = false;
		if (m_OnTriggerEnter.isConnected)
		{
			item.triggerEnter = (Collider collider) =>
			{
				OnTriggerColliderEnter(collider, capturedHandle);
			};
			colliderFromHandle.AddTriggerEnterHandler(triggerName, item.triggerEnter);
			item.triggerStay = (Collider collider) =>
			{
				OnTriggerColliderStay(collider, capturedHandle);
			};
			colliderFromHandle.AddTriggerStayHandler(triggerName, item.triggerStay);
			flag2 = true;
			if (flag)
			{
				item.probeEnter = (ICollisionProbe probe) =>
				{
					OnCollisionProbeEnter(probe, capturedHandle);
				};
				colliderFromHandle.AddCollisionProbeEnterHandler(triggerName, isTrigger: true, eCollisionMask, item.probeEnter);
			}
		}
		if (m_OnTriggerStay.isConnected)
		{
			if (!flag2)
			{
				item.triggerStay = (Collider collider) =>
				{
					OnTriggerColliderStay(collider, capturedHandle);
				};
				colliderFromHandle.AddTriggerStayHandler(triggerName, item.triggerStay);
			}
			if (flag)
			{
				item.probeStay = (ICollisionProbe probe) =>
				{
					OnCollisionProbeStay(probe, capturedHandle);
				};
				colliderFromHandle.AddCollisionProbeStayHandler(triggerName, isTrigger: true, eCollisionMask, item.probeStay);
			}
		}
		item.triggerExit = (Collider collider) =>
		{
			OnTriggerColliderExit(collider, capturedHandle);
		};
		colliderFromHandle.AddTriggerExitHandler(triggerName, item.triggerExit);
		if (flag)
		{
			item.probeExit = (ICollisionProbe probe) =>
			{
				OnCollisionProbeExit(probe, capturedHandle);
			};
			colliderFromHandle.AddCollisionProbeExitHandler(triggerName, isTrigger: true, eCollisionMask, item.probeExit);
		}
		m_RegisteredEntries.Add(item);
		RegisterSwitchHeroEvent();
	}

	private void UnregisterEntry(RegisteredEntry entry)
	{
		RemoveSwitchHeroTriggerRecord(entry.entityHandle);
		ICollider collider = entry.collider;
		if (collider == null)
		{
			return;
		}
		string triggerName = entry.triggerName;
		ECollisionMask eCollisionMask = GetDetectorType();
		bool flag = eCollisionMask != ECollisionMask.None;
		if (entry.triggerEnter != null)
		{
			collider.RemoveTriggerEnterHandler(triggerName, entry.triggerEnter);
		}
		if (entry.triggerStay != null)
		{
			collider.RemoveTriggerStayHandler(triggerName, entry.triggerStay);
		}
		if (entry.triggerExit != null)
		{
			collider.RemoveTriggerExitHandler(triggerName, entry.triggerExit);
		}
		if (flag)
		{
			if (entry.probeEnter != null)
			{
				collider.RemoveCollisionProbeEnterHandler(triggerName, eCollisionMask, entry.probeEnter);
			}
			if (entry.probeStay != null)
			{
				collider.RemoveCollisionProbeStayHandler(triggerName, eCollisionMask, entry.probeStay);
			}
			if (entry.probeExit != null)
			{
				collider.RemoveCollisionProbeExitHandler(triggerName, eCollisionMask, entry.probeExit);
			}
		}
	}

	private void UnregisterAll()
	{
		for (int i = 0; i < m_RegisteredEntries.Count; i++)
		{
			UnregisterEntry(m_RegisteredEntries.get_Item(i));
		}
		m_RegisteredEntries.Clear();
		ClearSwitchHeroTriggerRecords();
		UnregisterSwitchHeroEvent();
	}

	private void UnregisterByHandle(EntityHandle handle)
	{
		for (int num = m_RegisteredEntries.Count - 1; num >= 0; num--)
		{
			if (m_RegisteredEntries.get_Item(num).entityHandle == handle)
			{
				UnregisterEntry(m_RegisteredEntries.get_Item(num));
				m_RegisteredEntries.RemoveAt(num);
				break;
			}
		}
	}

	private void OnTriggerColliderEnter(Collider collider, EntityHandle sourceEntity)
	{
		if (FilterEntityOnEnter(CollisionManager.GetEntityFromCollider(collider).entityHandle, sourceEntity))
		{
			m_OnTriggerEnter.Call(default);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe, EntityHandle sourceEntity)
	{
		if (probe is IEntityCollisionProbe { entityHandle: { entity: not null } entityHandle } entityCollisionProbe && entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntityOnEnter(entityHandle, sourceEntity))
		{
			m_OnTriggerEnter.Call(default);
			if (m_AutoUnregisterAfterTriggered.value)
			{
				UnregisterByHandle(sourceEntity);
			}
		}
	}

	private void OnTriggerColliderStay(Collider collider, EntityHandle sourceEntity)
	{
		if (m_OnTriggerEnter.isConnected && m_TriggeredEntity == null)
		{
			OnTriggerColliderEnter(collider, sourceEntity);
		}
		if (m_OnTriggerStay.isConnected && FilterEntity(CollisionManager.GetEntityFromCollider(collider).entityHandle, sourceEntity))
		{
			m_OnTriggerStay.Call(default);
		}
	}

	private void OnCollisionProbeStay(ICollisionProbe probe, EntityHandle sourceEntity)
	{
		if (probe is IEntityCollisionProbe { entityHandle: { entity: not null } entityHandle } entityCollisionProbe && entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntity(entityHandle, sourceEntity))
		{
			m_OnTriggerStay.Call(default);
		}
	}

	private void OnTriggerColliderExit(Collider collider, EntityHandle sourceEntity)
	{
		if (FilterEntityOnExit(CollisionManager.GetEntityFromCollider(collider).entityHandle, sourceEntity))
		{
			m_OnTriggerExit.Call(default);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe, EntityHandle sourceEntity)
	{
		if (probe is IEntityCollisionProbe { entityHandle: { entity: not null } entityHandle } entityCollisionProbe && entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntityOnExit(entityHandle, sourceEntity))
		{
			m_OnTriggerExit.Call(default);
			if (m_AutoUnregisterAfterTriggered.value)
			{
				UnregisterByHandle(sourceEntity);
			}
		}
	}

	private ECollisionMask GetDetectorType()
	{
		ECollisionMask collisionLayerFromEntityType = detectorType;
		if (collisionLayerFromEntityType == ECollisionMask.None)
		{
			collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(entityType, logErrorWhenCantGet: true);
		}
		return collisionLayerFromEntityType;
	}

	private ICollider GetColliderFromHandle(EntityHandle handle)
	{
		if (handle == null || !handle.IsValid())
		{
			return null;
		}
		AliveEntity aliveEntity = handle.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return null;
		}
		return aliveEntity.model as ICollider;
	}

	private bool FilterEntity(EntityHandle entityHandle, EntityHandle sourceEntity)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		m_TriggeredEntity = entityHandle;
		m_TriggerSourceEntity = sourceEntity;
		return true;
	}

	private void RegisterSwitchHeroEvent()
	{
		if (!m_SwitchHeroEventRegistered)
		{
			EventManager.AddEvent(EEventType.SwitchHeroEntityStart, OnSwitchHeroEntityStart);
			m_SwitchHeroEventRegistered = true;
		}
	}

	private void UnregisterSwitchHeroEvent()
	{
		if (m_SwitchHeroEventRegistered)
		{
			EventManager.RemoveEvent(EEventType.SwitchHeroEntityStart, OnSwitchHeroEntityStart);
			m_SwitchHeroEventRegistered = false;
		}
	}

	private bool FilterEntityOnEnter(EntityHandle entityHandle, EntityHandle sourceEntity)
	{
		if (!FilterEntity(entityHandle, sourceEntity) || !TryGetEntityId(sourceEntity, out var entityId) || !TryGetEntityId(entityHandle, out var entityId2))
		{
			return false;
		}
		if (!m_TriggeredEntityIdsBySource.TryGetValue(entityId, out var value))
		{
			value = new HashSet<int>();
			m_TriggeredEntityIdsBySource.Add(entityId, value);
		}
		return value.Add(entityId2);
	}

	private bool FilterEntityOnExit(EntityHandle entityHandle, EntityHandle sourceEntity)
	{
		if (!FilterEntity(entityHandle, sourceEntity) || !TryGetEntityId(sourceEntity, out var entityId) || !TryGetEntityId(entityHandle, out var entityId2) || !m_TriggeredEntityIdsBySource.TryGetValue(entityId, out var value))
		{
			return false;
		}
		if (!value.Remove(entityId2))
		{
			return false;
		}
		if (value.Count == 0)
		{
			m_TriggeredEntityIdsBySource.Remove(entityId);
		}
		return true;
	}

	private void OnSwitchHeroEntityStart(EEventType eventType, BaseEventArgs args)
	{
		if (!(args is CommonTwoIntEventArgs { int1Arg: var int1Arg, int2Arg: var int2Arg }) || int1Arg == int2Arg)
		{
			return;
		}
		foreach (HashSet<int> value in m_TriggeredEntityIdsBySource.Values)
		{
			if (value.Remove(int1Arg))
			{
				value.Add(int2Arg);
			}
		}
	}

	private void RemoveSwitchHeroTriggerRecord(EntityHandle sourceEntity)
	{
		if (TryGetEntityId(sourceEntity, out var entityId))
		{
			m_TriggeredEntityIdsBySource.Remove(entityId);
		}
	}

	private void ClearSwitchHeroTriggerRecords()
	{
		m_TriggeredEntityIdsBySource.Clear();
	}

	private bool TryGetEntityId(EntityHandle entityHandle, out int entityId)
	{
		entityId = 0;
		if (entityHandle == null || entityHandle.entity == null || entityHandle.entity.data == null)
		{
			return false;
		}
		entityId = entityHandle.entity.data.entityId;
		return true;
	}
}
