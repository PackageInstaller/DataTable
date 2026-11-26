using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("00EAFF")]
[Name("监听Entity指定子节点Trigger", 0)]
[Category("世界/通用/entity")]
[Description("根据名称监听目标Entity子节点Trigger的进入、停留和离开事件")]
public class EntityChildTriggerCallback : WorldFlowNode
{
	private FlowOutput m_triggerEnter;

	private FlowOutput m_triggerStay;

	private FlowOutput m_triggerExit;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<string> m_objectName;

	private EntityHandle m_triggeredEntity;

	private ICollider m_registeredCollider;

	private bool m_enterRegistered;

	private bool m_stayRegistered;

	private bool m_exitRegistered;

	private string m_triggerName;

	protected override void RegisterPorts()
	{
		AddFlowInput("添加监听", OnAddCallback);
		AddFlowInput("移除监听", OnRemoveCallback);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_objectName = AddValueInput<string>("Child Name");
		m_success = AddFlowOutput("添加成功");
		m_failure = AddFlowOutput("添加失败");
		m_triggerEnter = AddFlowOutput("OnEnter");
		m_triggerStay = AddFlowOutput("OnStay");
		m_triggerExit = AddFlowOutput("OnExit");
		AddValueOutput("Entity", () => m_triggeredEntity);
	}

	protected override void OnStop()
	{
		UnregisterCallbacks();
	}

	private void OnAddCallback(Flow flow)
	{
		if (!m_triggerEnter.isConnected && !m_triggerStay.isConnected && !m_triggerExit.isConnected)
		{
			m_failure.Call(flow);
			return;
		}
		if (!TryGetTargetTrigger(out var modelCollider, out var triggerName))
		{
			m_failure.Call(flow);
			return;
		}
		UnregisterCallbacks();
		m_registeredCollider = modelCollider;
		m_triggerName = triggerName;
		if (m_triggerEnter.isConnected)
		{
			modelCollider.AddCollisionProbeEnterHandler(m_triggerName, isTrigger: true, ECollisionMask.Hero, OnTriggerEnter);
			m_enterRegistered = true;
		}
		if (m_triggerStay.isConnected)
		{
			modelCollider.AddCollisionProbeStayHandler(m_triggerName, isTrigger: true, ECollisionMask.Hero, OnTriggerStay);
			m_stayRegistered = true;
		}
		if (m_triggerExit.isConnected)
		{
			modelCollider.AddCollisionProbeExitHandler(m_triggerName, isTrigger: true, ECollisionMask.Hero, OnTriggerExit);
			m_exitRegistered = true;
		}
		m_success.Call(flow);
	}

	private void OnRemoveCallback(Flow flow)
	{
		if (m_registeredCollider == null)
		{
			m_failure.Call(flow);
			return;
		}
		UnregisterCallbacks();
		m_success.Call(flow);
	}

	private bool TryGetTargetTrigger(out ICollider modelCollider, out string triggerName)
	{
		modelCollider = null;
		triggerName = m_objectName.value;
		if (string.IsNullOrWhiteSpace(triggerName))
		{
			return false;
		}
		EntityHandle value = m_EntityInput.value;
		if (value == null)
		{
			value = entity;
		}
		if (value == null || !value.IsValid())
		{
			return false;
		}
		AliveEntity aliveEntity = value.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		modelCollider = aliveEntity.model as ICollider;
		if (modelCollider == null)
		{
			return false;
		}
		Collider collider = modelCollider.GetCollider(triggerName);
		if (collider == null || !collider.isTrigger)
		{
			modelCollider = null;
			return false;
		}
		return true;
	}

	private void UnregisterCallbacks()
	{
		if (m_registeredCollider != null)
		{
			if (m_enterRegistered)
			{
				m_registeredCollider.RemoveCollisionProbeEnterHandler(m_triggerName, ECollisionMask.Hero, OnTriggerEnter);
			}
			if (m_stayRegistered)
			{
				m_registeredCollider.RemoveCollisionProbeStayHandler(m_triggerName, ECollisionMask.Hero, OnTriggerStay);
			}
			if (m_exitRegistered)
			{
				m_registeredCollider.RemoveCollisionProbeExitHandler(m_triggerName, ECollisionMask.Hero, OnTriggerExit);
			}
			m_registeredCollider = null;
			m_enterRegistered = false;
			m_stayRegistered = false;
			m_exitRegistered = false;
			m_triggerName = null;
		}
	}

	private void OnTriggerEnter(ICollisionProbe colliderProbe)
	{
		m_triggerEnter.Call(default);
	}

	private void OnTriggerStay(ICollisionProbe colliderProbe)
	{
		m_triggerStay.Call(default);
	}

	private void OnTriggerExit(ICollisionProbe colliderProbe)
	{
		m_triggerExit.Call(default);
	}

	private void UpdateTriggeredEntity(Collider collider)
	{
		m_triggeredEntity = CollisionManager.GetEntityFromCollider(collider).entityHandle;
	}
}
