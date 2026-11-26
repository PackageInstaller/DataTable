using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("解谜 物件触发器触发时", 0)]
[Color("ff78e5")]
[Category("世界/解谜")]
[Description("拿指定Entity(WorldItem)的触发盒并开启监控")]
public class PuzzleRangeTrigger : WorldFlowNode
{
	private FlowOutput m_OnTriggerEnter;

	private FlowOutput m_OnTriggerExit;

	private FlowOutput m_OnTriggerStay;

	private EntityHandle m_TriggeredEntity;

	private EntityInput<EntityHandle> m_EntityInput;

	[Name("指定检测者类型（优先生效）", 0)]
	public ECollisionMask detectorType;

	public EEntityType entityType;

	private ValueInput<bool> m_AutoUnregisterAfterTriggered;

	private ValueInput<string> m_TriggerNameInput;

	private bool m_HasRegistered;

	private ICollider m_RegisteredCollider;

	private string m_RegisteredTriggerName;

	private static int s_WeatherBugNextSequence;

	private bool m_WeatherBugEnabled;

	private int m_WeatherBugOwnerId;

	private int m_WeatherBugWorldMapId;

	private int m_WeatherBugSequence;

	private int m_WeatherBugEnterCount;

	private int m_WeatherBugExitCount;

	private bool m_WeatherBugLastDispatchEntering;

	private float m_WeatherBugLastEnterTime = -1f;

	private string m_WeatherBugUnregisterReason;

	private EntityHandle m_WeatherBugLastProbe;

	private HashSet<int> m_WeatherBugInsideIds;

	private Collider m_WeatherBugCollider;

	protected override void RegisterPorts()
	{
		m_OnTriggerEnter = AddFlowOutput("进入触发范围时");
		m_OnTriggerExit = AddFlowOutput("离开触发范围时");
		m_OnTriggerStay = AddFlowOutput("在触发范围内时");
		AddValueOutput("Entity", () => m_TriggeredEntity);
		AddValueOutput("Trigger Entity(触发器本身)", () => m_EntityInput.value);
		AddFlowInput("In", OnRegisterIn);
		AddFlowInput("停止触发", OnUnregisterIn);
		m_EntityInput = AddEntityInput<EntityHandle>("目标物件Entity");
		m_AutoUnregisterAfterTriggered = AddValueInput<bool>("触发一次进出范围后停止触发");
		m_TriggerNameInput = AddValueInput<string>("触发盒节点名");
	}

	protected override void OnStop()
	{
		m_WeatherBugUnregisterReason = "OnStop";
		TraceWeatherBug("OnStop", m_WeatherBugLastProbe);
		TraceWeatherBugGeometry();
		UnregisterCallbacks();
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
		m_WeatherBugUnregisterReason = "StopInput";
		TraceWeatherBug("StopInput", m_WeatherBugLastProbe);
		if (m_HasRegistered)
		{
			UnregisterCallbacks();
		}
	}

	private void RegisterCallbacks()
	{
		InitWeatherBugTrace();
		ICollider objICollider = GetObjICollider();
		if (objICollider == null)
		{
			TraceWeatherBug("RegisterNoCollider", null);
		}
		if (objICollider == null)
		{
			return;
		}
		string text = (string.IsNullOrEmpty(m_TriggerNameInput.value) ? null : m_TriggerNameInput.value);
		ECollisionMask eCollisionMask = GetDetectorType();
		bool flag = eCollisionMask != ECollisionMask.None;
		bool flag2 = false;
		if (m_OnTriggerEnter.isConnected)
		{
			objICollider.AddTriggerEnterHandler(text, OnTriggerColliderEnter);
			objICollider.AddTriggerStayHandler(text, OnTriggerColliderStay);
			flag2 = true;
			if (flag)
			{
				objICollider.AddCollisionProbeEnterHandler(text, isTrigger: true, eCollisionMask, OnCollisionProbeEnter);
			}
		}
		if (m_OnTriggerStay.isConnected)
		{
			if (!flag2)
			{
				objICollider.AddTriggerStayHandler(text, OnTriggerColliderStay);
			}
			if (flag)
			{
				objICollider.AddCollisionProbeStayHandler(text, isTrigger: true, eCollisionMask, OnCollisionProbeStay);
			}
		}
		if (m_OnTriggerExit.isConnected)
		{
			objICollider.AddTriggerExitHandler(text, OnTriggerColliderExit);
			if (flag)
			{
				objICollider.AddCollisionProbeExitHandler(text, isTrigger: true, eCollisionMask, OnCollisionProbeExit);
			}
		}
		m_RegisteredCollider = objICollider;
		m_RegisteredTriggerName = text;
		m_HasRegistered = true;
		if (m_WeatherBugEnabled)
		{
			m_WeatherBugCollider = ((text == null) ? objICollider.GetCollider(0) : objICollider.GetCollider(text));
			TraceWeatherBug("Registered", null);
			TraceWeatherBugGeometry();
		}
	}

	private void UnregisterCallbacks()
	{
		if (m_WeatherBugUnregisterReason == null)
		{
			m_WeatherBugUnregisterReason = (m_WeatherBugLastDispatchEntering ? "AutoAfterEnter" : "AutoAfterExit");
		}
		TraceWeatherBug("UnregisterBegin", m_WeatherBugLastProbe);
		ICollider registeredCollider = m_RegisteredCollider;
		if (registeredCollider != null)
		{
			string registeredTriggerName = m_RegisteredTriggerName;
			ECollisionMask eCollisionMask = GetDetectorType();
			bool flag = eCollisionMask != ECollisionMask.None;
			if (m_OnTriggerEnter.isConnected)
			{
				registeredCollider.RemoveTriggerEnterHandler(registeredTriggerName, OnTriggerColliderEnter);
				registeredCollider.RemoveTriggerStayHandler(registeredTriggerName, OnTriggerColliderStay);
				if (flag)
				{
					registeredCollider.RemoveCollisionProbeEnterHandler(registeredTriggerName, eCollisionMask, OnCollisionProbeEnter);
				}
			}
			if (m_OnTriggerStay.isConnected)
			{
				registeredCollider.RemoveTriggerStayHandler(registeredTriggerName, OnTriggerColliderStay);
				if (flag)
				{
					registeredCollider.RemoveCollisionProbeStayHandler(registeredTriggerName, eCollisionMask, OnCollisionProbeStay);
				}
			}
			if (m_OnTriggerExit.isConnected)
			{
				registeredCollider.RemoveTriggerExitHandler(registeredTriggerName, OnTriggerColliderExit);
				if (flag)
				{
					registeredCollider.RemoveCollisionProbeExitHandler(registeredTriggerName, eCollisionMask, OnCollisionProbeExit);
				}
			}
		}
		m_RegisteredCollider = null;
		m_RegisteredTriggerName = null;
		m_HasRegistered = false;
		TraceWeatherBug("UnregisterEnd", m_WeatherBugLastProbe);
		m_WeatherBugCollider = null;
		m_WeatherBugLastProbe = null;
		m_WeatherBugInsideIds?.Clear();
		m_WeatherBugUnregisterReason = null;
	}

	private void OnTriggerColliderEnter(Collider collider)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		TraceWeatherBug("ColliderEnterCallback", entityFromCollider.entityHandle);
		if (FilterEntity(entityFromCollider.entityHandle))
		{
			TraceWeatherBugDispatch("ColliderEnterFlow", entityFromCollider.entityHandle, entering: true);
			m_OnTriggerEnter.Call(default);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		TraceWeatherBugProbe("ProbeEnterCallback", probe);
		if (probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntity(entityCollisionProbe.entityHandle))
		{
			TraceWeatherBugDispatch("ProbeEnterFlow", entityCollisionProbe.entityHandle, entering: true);
			m_OnTriggerEnter.Call(default);
			if (m_AutoUnregisterAfterTriggered.value)
			{
				UnregisterCallbacks();
			}
		}
	}

	private void OnTriggerColliderStay(Collider collider)
	{
		ICollider registeredCollider = m_RegisteredCollider;
		if (registeredCollider != null && !m_OnTriggerStay.isConnected)
		{
			registeredCollider.RemoveTriggerStayHandler(m_RegisteredTriggerName, OnTriggerColliderStay);
		}
		if (m_OnTriggerEnter.isConnected && m_TriggeredEntity == null)
		{
			OnTriggerColliderEnter(collider);
		}
		if (m_OnTriggerStay.isConnected && FilterEntity(CollisionManager.GetEntityFromCollider(collider).entityHandle))
		{
			m_OnTriggerStay.Call(default);
		}
	}

	private void OnCollisionProbeStay(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntity(entityCollisionProbe.entityHandle))
		{
			m_OnTriggerStay.Call(default);
		}
	}

	private void OnTriggerColliderExit(Collider collider)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		TraceWeatherBug("ColliderExitCallback", entityFromCollider.entityHandle);
		if (FilterEntity(entityFromCollider.entityHandle))
		{
			TraceWeatherBugDispatch("ColliderExitFlow", entityFromCollider.entityHandle, entering: false);
			m_OnTriggerExit.Call(default);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		TraceWeatherBugProbe("ProbeExitCallback", probe);
		if (probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && (entityCollisionProbe.kMask & GetDetectorType()) != 0 && FilterEntity(entityCollisionProbe.entityHandle))
		{
			TraceWeatherBugDispatch("ProbeExitFlow", entityCollisionProbe.entityHandle, entering: false);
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
		EntityHandle value = m_EntityInput.value;
		if (value == null)
		{
			value = entity;
		}
		if (value == null || !value.IsValid())
		{
			return null;
		}
		AliveEntity aliveEntity = value.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return null;
		}
		return aliveEntity.model as ICollider;
	}

	private bool FilterEntity(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		m_TriggeredEntity = entityHandle;
		return true;
	}

	private void InitWeatherBugTrace()
	{
		m_WeatherBugEnabled = false;
		WorldEntity worldEntity = (m_EntityInput.value ?? entity)?.entity as WorldEntity;
		if (worldEntity?.worldData != null && worldEntity.worldData.spawnerId == 6041230)
		{
			m_WeatherBugEnabled = true;
			m_WeatherBugOwnerId = worldEntity.data.entityId;
			m_WeatherBugWorldMapId = worldEntity.worldData.worldMapId;
			m_WeatherBugSequence = 0;
			m_WeatherBugEnterCount = 0;
			m_WeatherBugExitCount = 0;
			m_WeatherBugLastDispatchEntering = false;
			m_WeatherBugLastEnterTime = -1f;
			m_WeatherBugUnregisterReason = null;
			m_WeatherBugLastProbe = null;
			m_WeatherBugCollider = null;
			if (m_WeatherBugInsideIds == null)
			{
				m_WeatherBugInsideIds = new HashSet<int>(1);
			}
			m_WeatherBugInsideIds.Clear();
			TraceWeatherBug("RegisterBegin", null);
		}
	}

	private void TraceWeatherBug(string stage, EntityHandle probe)
	{
		if (m_WeatherBugEnabled)
		{
			(probe?.entity?.data?.entityId).GetValueOrDefault();
			m_WeatherBugSequence = ++s_WeatherBugNextSequence;
		}
	}

	private void TraceWeatherBugProbe(string stage, ICollisionProbe probe)
	{
		if (m_WeatherBugEnabled)
		{
			TraceWeatherBug(stage, (probe as IEntityCollisionProbe)?.entityHandle);
		}
	}

	private void TraceWeatherBugDispatch(string stage, EntityHandle probe, bool entering)
	{
		if (m_WeatherBugEnabled)
		{
			m_WeatherBugLastProbe = probe;
			m_WeatherBugLastDispatchEntering = entering;
			int valueOrDefault = (probe?.entity?.data?.entityId).GetValueOrDefault();
			if (entering)
			{
				m_WeatherBugEnterCount++;
				m_WeatherBugLastEnterTime = Time.realtimeSinceStartup;
				m_WeatherBugInsideIds.Add(valueOrDefault);
			}
			else
			{
				m_WeatherBugExitCount++;
				m_WeatherBugInsideIds.Remove(valueOrDefault);
			}
			TraceWeatherBug(stage, probe);
			TraceWeatherBugGeometry();
		}
	}

	private void TraceWeatherBugGeometry()
	{
		if (m_WeatherBugEnabled)
		{
			BoxCollider boxCollider = m_WeatherBugCollider as BoxCollider;
			EntityHandle entityHandle = m_WeatherBugLastProbe ?? EntityManager.ControllingEntity;
			bool flag = entityHandle != null && entityHandle.IsValid() && entityHandle.entity.transform != null;
			if (!(boxCollider == null) && flag)
			{
				Vector3 vector = entityHandle.entity.transform.position;
				Vector3 vector2 = boxCollider.transform.InverseTransformPoint(vector) - boxCollider.center;
				Vector3 vector3 = boxCollider.size * 0.5f;
				if (Mathf.Abs(vector2.x) <= vector3.x && Mathf.Abs(vector2.y) <= vector3.y)
				{
					_ = Mathf.Abs(vector2.z) <= vector3.z;
				}
				else
					_ = 0;
			}
		}
	}
}
