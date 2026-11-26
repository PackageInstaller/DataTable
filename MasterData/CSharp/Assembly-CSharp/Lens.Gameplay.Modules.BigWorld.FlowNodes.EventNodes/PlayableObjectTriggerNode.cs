using System;
using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Serializable]
[Name("玩法子对象触发器触发时", 0)]
[Color("ff78e5")]
[Category("世界/玩法流程")]
[Description("玩法子对象触发器触发时进行一些行为,目前通过index指定")]
public class PlayableObjectTriggerNode : BasePlayableObjNode
{
	private FlowOutput m_OnTriggerEnter;

	private FlowOutput m_OnTriggerExit;

	private FlowOutput m_OnTriggerStay;

	private EntityHandle m_TriggeredEntity;

	[Name("指定检测者类型（优先生效）", 0)]
	public ECollisionMask detectorType;

	public EEntityType entityType;

	[Name("切角色保持范围占用", 0)]
	[Tooltip("仅用于主控角色的 Hero 触发范围。切角色时保持占用")]
	public bool keepRangeOnHeroSwitch;

	[Name("检查触发者是否是另一个子模块", 0)]
	public bool checkIsOtherSubObj;

	private ValueInput<bool> m_AutoUnregisterAfterTriggered;

	[SerializeField]
	private int m_OtherSubObjId;

	private bool m_HasRegistered;

	private HashSet<int> m_RangeEntityIds;

	private int m_RangeHeroEntityId;

	private bool m_HeroSwitchRangeRegistered;

	protected override void RegisterPorts()
	{
		m_OnTriggerEnter = AddFlowOutput("进入触发范围时");
		m_OnTriggerExit = AddFlowOutput("离开触发范围时");
		m_OnTriggerStay = AddFlowOutput("在触发范围内时");
		AddValueOutput("Entity", () => m_TriggeredEntity);
		AddFlowInput("In", OnRegisterIn);
		AddFlowInput("停止触发", OnUnregisterIn);
		m_AutoUnregisterAfterTriggered = AddValueInput<bool>("触发一次进出范围后停止触发");
	}

	protected override void OnStop()
	{
		UnregisterCallbacks();
	}

	private static bool IsSceneHiddenByUI()
	{
		if (UISceneManager.GetSceneActive())
		{
			return false;
		}
		return true;
	}

	private void RegisterCallbacks()
	{
		ICollider objICollider = GetObjICollider();
		if (objICollider == null)
		{
			return;
		}
		RegisterHeroSwitchRange();
		ECollisionMask eCollisionMask = GetDetectorType();
		bool flag = eCollisionMask != ECollisionMask.None;
		bool flag2 = false;
		if (m_OnTriggerEnter.isConnected)
		{
			objICollider.AddTriggerEnterHandler(null, OnTriggerColliderEnter);
			objICollider.AddTriggerStayHandler(null, OnTriggerColliderStay);
			flag2 = true;
			if (flag)
			{
				objICollider.AddCollisionProbeEnterHandler(null, isTrigger: true, eCollisionMask, OnCollisionProbeEnter);
			}
		}
		if (m_OnTriggerStay.isConnected)
		{
			if (!flag2)
			{
				objICollider.AddTriggerStayHandler(null, OnTriggerColliderStay);
			}
			if (flag)
			{
				objICollider.AddCollisionProbeStayHandler(null, isTrigger: true, eCollisionMask, OnCollisionProbeStay);
			}
		}
		if (m_OnTriggerExit.isConnected)
		{
			objICollider.AddTriggerExitHandler(null, OnTriggerColliderExit);
			if (flag)
			{
				objICollider.AddCollisionProbeExitHandler(null, isTrigger: true, eCollisionMask, OnCollisionProbeExit);
			}
		}
		PlayableObject subObject = GetSubObject();
		if (subObject != null)
		{
			subObject.OnEntityDestroy -= OnPlayableObjectEntityDestroy;
			subObject.OnEntityDestroy += OnPlayableObjectEntityDestroy;
		}
		GetPlayableObjectBase()?.RegisterInstanceDestroyCallback(OnPlayableObjectBaseInstanceDestroy);
		m_HasRegistered = true;
	}

	private void UnregisterCallbacks()
	{
		UnregisterHeroSwitchRange();
		PlayableObject subObject = GetSubObject();
		if (subObject != null)
		{
			subObject.OnEntityDestroy -= OnPlayableObjectEntityDestroy;
		}
		GetPlayableObjectBase()?.UnregisterInstanceDestroyCallback(OnPlayableObjectBaseInstanceDestroy);
		ICollider objICollider = GetObjICollider();
		if (objICollider != null)
		{
			ECollisionMask eCollisionMask = GetDetectorType();
			bool flag = eCollisionMask != ECollisionMask.None;
			if (m_OnTriggerEnter.isConnected)
			{
				objICollider.RemoveTriggerEnterHandler(null, OnTriggerColliderEnter);
				objICollider.RemoveTriggerStayHandler(null, OnTriggerColliderStay);
				if (flag)
				{
					objICollider.RemoveCollisionProbeEnterHandler(null, eCollisionMask, OnCollisionProbeEnter);
				}
			}
			if (m_OnTriggerStay.isConnected)
			{
				objICollider.RemoveTriggerStayHandler(null, OnTriggerColliderStay);
				if (flag)
				{
					objICollider.RemoveCollisionProbeStayHandler(null, eCollisionMask, OnCollisionProbeStay);
				}
			}
			if (m_OnTriggerExit.isConnected)
			{
				objICollider.RemoveTriggerExitHandler(null, OnTriggerColliderExit);
				if (flag)
				{
					objICollider.RemoveCollisionProbeExitHandler(null, eCollisionMask, OnCollisionProbeExit);
				}
			}
		}
		m_HasRegistered = false;
	}

	private void OnPlayableObjectEntityDestroy(PlayableObject obj, int id)
	{
		UnregisterCallbacks();
	}

	private void OnPlayableObjectBaseInstanceDestroy(AzurUnitInstanceComponentBase comp)
	{
		UnregisterCallbacks();
	}

	private void OnTriggerColliderEnter(Collider collider)
	{
		if (!IsSceneHiddenByUI() && FilterEntityOnEnter(CollisionManager.GetEntityFromCollider(collider).entityHandle))
		{
			m_OnTriggerEnter.Call(default);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if (!IsSceneHiddenByUI() && probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntityOnEnter(entityCollisionProbe.entityHandle))
		{
			m_OnTriggerEnter.Call(default);
			if (m_AutoUnregisterAfterTriggered.value)
			{
				UnregisterCallbacks();
			}
		}
	}

	private void OnTriggerColliderStay(Collider collider)
	{
		if (!IsSceneHiddenByUI())
		{
			ICollider objICollider = GetObjICollider();
			if (objICollider != null && !m_OnTriggerStay.isConnected)
			{
				objICollider.RemoveTriggerStayHandler(null, OnTriggerColliderStay);
			}
			if (m_OnTriggerEnter.isConnected && m_TriggeredEntity == null)
			{
				OnTriggerColliderEnter(collider);
			}
			if (m_OnTriggerStay.isConnected && FilterEntityOnStay(CollisionManager.GetEntityFromCollider(collider).entityHandle))
			{
				m_OnTriggerStay.Call(default);
			}
		}
	}

	private void OnCollisionProbeStay(ICollisionProbe probe)
	{
		if (!IsSceneHiddenByUI() && probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntityOnStay(entityCollisionProbe.entityHandle))
		{
			m_OnTriggerStay.Call(default);
		}
	}

	private void OnTriggerColliderExit(Collider collider)
	{
		if (!IsSceneHiddenByUI() && FilterEntityOnExit(CollisionManager.GetEntityFromCollider(collider).entityHandle))
		{
			m_OnTriggerExit.Call(default);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		if (!IsSceneHiddenByUI() && probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntityOnExit(entityCollisionProbe.entityHandle))
		{
			m_OnTriggerExit.Call(default);
			if (m_AutoUnregisterAfterTriggered.value)
			{
				UnregisterCallbacks();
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

	private ICollider GetObjICollider()
	{
		ICollider collider = null;
		PlayableObject subObject = GetSubObject();
		if (subObject != null)
		{
			collider = subObject.entityHandle?.GetEntity<AliveEntity>()?.model as ICollider;
		}
		else if (GetPlayableObjectBase() is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			WorldUnitInstanceComponent worldUnitInstanceComponent = sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
			if (worldUnitInstanceComponent != null)
			{
				collider = worldUnitInstanceComponent.entityHandle?.GetEntity<AliveEntity>()?.model as ICollider;
				if (collider == null)
				{
					collider = worldUnitInstanceComponent.worldInstance?.GetComponent<ICollider>();
				}
			}
		}
		return collider;
	}

	private void OnRegisterIn(Flow flow)
	{
		if (!m_HasRegistered)
		{
			RegisterCallbacks();
		}
	}

	private void OnUnregisterIn(Flow flow)
	{
		if (m_HasRegistered)
		{
			UnregisterCallbacks();
		}
	}

	private bool FilterEntity(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		if (selectMode == EObjectSelectMode.Id && m_OtherSubObjId == subObjectId.value)
		{
			return false;
		}
		if (checkIsOtherSubObj && (!(Playable?.FindIPlayableObject(m_OtherSubObjId)).TryGetWorldEntity(out var entityHandle2) || entityHandle2 != entityHandle))
		{
			return false;
		}
		m_TriggeredEntity = entityHandle;
		return true;
	}

	private void RegisterHeroSwitchRange()
	{
		if (keepRangeOnHeroSwitch && !checkIsOtherSubObj && GetDetectorType() == ECollisionMask.Hero)
		{
			if (m_RangeEntityIds == null)
			{
				m_RangeEntityIds = new HashSet<int>(1);
			}
			m_RangeEntityIds.Clear();
			m_TriggeredEntity = null;
			TryGetRangeEntityId(EntityManager.ControllingEntity, out m_RangeHeroEntityId);
			EventManager.AddEvent(EEventType.SwitchHeroEntityStart, OnRangeHeroSwitch);
			m_HeroSwitchRangeRegistered = true;
		}
	}

	private void UnregisterHeroSwitchRange()
	{
		if (m_HeroSwitchRangeRegistered)
		{
			EventManager.RemoveEvent(EEventType.SwitchHeroEntityStart, OnRangeHeroSwitch);
			m_HeroSwitchRangeRegistered = false;
			m_RangeEntityIds.Clear();
			m_RangeHeroEntityId = 0;
			m_TriggeredEntity = null;
		}
	}

	private bool FilterEntityOnEnter(EntityHandle entityHandle)
	{
		if (!m_HeroSwitchRangeRegistered)
		{
			return FilterEntity(entityHandle);
		}
		RefreshRangeHeroEntityId();
		if (!TryGetRangeEntityId(entityHandle, out var entityId) || entityId != m_RangeHeroEntityId || m_RangeEntityIds.Contains(entityId) || !FilterEntity(entityHandle))
		{
			return false;
		}
		return m_RangeEntityIds.Add(entityId);
	}

	private bool FilterEntityOnStay(EntityHandle entityHandle)
	{
		if (!m_HeroSwitchRangeRegistered)
		{
			return FilterEntity(entityHandle);
		}
		RefreshRangeHeroEntityId();
		if (TryGetRangeEntityId(entityHandle, out var entityId) && entityId == m_RangeHeroEntityId)
		{
			return FilterEntity(entityHandle);
		}
		return false;
	}

	private bool FilterEntityOnExit(EntityHandle entityHandle)
	{
		if (!m_HeroSwitchRangeRegistered)
		{
			return FilterEntity(entityHandle);
		}
		if (!TryGetRangeEntityId(entityHandle, out var entityId) || !m_RangeEntityIds.Contains(entityId) || !FilterEntity(entityHandle))
		{
			return false;
		}
		return m_RangeEntityIds.Remove(entityId);
	}

	private void OnRangeHeroSwitch(EEventType eventType, BaseEventArgs args)
	{
		if (!m_HeroSwitchRangeRegistered || !(args is CommonTwoIntEventArgs e))
		{
			return;
		}
		RefreshRangeHeroEntityId();
		if (e.int1Arg == m_RangeHeroEntityId && e.int2Arg > 0 && e.int1Arg != e.int2Arg)
		{
			m_RangeHeroEntityId = e.int2Arg;
			if (m_RangeEntityIds.Remove(e.int1Arg))
			{
				m_RangeEntityIds.Add(e.int2Arg);
			}
		}
	}

	private void RefreshRangeHeroEntityId()
	{
		if (m_RangeHeroEntityId == 0)
		{
			TryGetRangeEntityId(EntityManager.ControllingEntity, out m_RangeHeroEntityId);
		}
	}

	private static bool TryGetRangeEntityId(EntityHandle entityHandle, out int entityId)
	{
		entityId = 0;
		if (entityHandle == null || entityHandle.entity == null || entityHandle.entity.data == null)
		{
			return false;
		}
		entityId = entityHandle.entity.data.entityId;
		return entityId > 0;
	}
}
