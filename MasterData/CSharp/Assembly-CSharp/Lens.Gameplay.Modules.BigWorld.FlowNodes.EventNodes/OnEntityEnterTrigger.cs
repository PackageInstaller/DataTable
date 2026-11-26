using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity进入Trigger", 0)]
[Category("Events/Physics")]
[Description("当Entity首次进入Trigger时")]
public class OnEntityEnterTrigger : EventNode
{
	[Name("仅进入一次", 0)]
	public BBParameter<bool> autoUnregisterAfterTriggered;

	private FlowOutput o;

	private EntityHandle triggeredEntity;

	public EEntityType entityType;

	[GatherPortsCallback]
	public bool manualRegister;

	private bool m_HasRegistered;

	protected override void RegisterPorts()
	{
		o = AddFlowOutput(" ");
		AddValueOutput("Entity", () => triggeredEntity);
		if (manualRegister)
		{
			AddFlowInput("注册回调", OnRegisterIn);
		}
	}

	public override void OnGraphStoped()
	{
		UnregisterCallbacks();
		base.OnGraphStoped();
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		if (!manualRegister)
		{
			RegisterCallbacks();
		}
	}

	private void OnTriggerCollider(Collider collider)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle != null && entityFromCollider.entityHandle.entity.data != null && entityType == entityFromCollider.entityHandle.entity.data.entityType)
		{
			triggeredEntity = entityFromCollider.entityHandle;
			o.Call(default);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && entityType == entityCollisionProbe.entityHandle.entity.data.entityType)
		{
			triggeredEntity = entityCollisionProbe.entityHandle;
			o.Call(default);
			BBParameter<bool> bBParameter = autoUnregisterAfterTriggered;
			if (bBParameter != null && bBParameter.value)
			{
				UnregisterCallbacks();
			}
		}
	}

	private void OnTriggerStayCollider(Collider collider)
	{
		if (graph.entity?.GetEntity<AliveEntity>().model is ICollider collider2)
		{
			collider2.RemoveTriggerStayHandler(null, OnTriggerStayCollider);
		}
		if (triggeredEntity == null)
		{
			OnTriggerCollider(collider);
		}
	}

	private void OnRegisterIn(Flow flow)
	{
		if (manualRegister && !m_HasRegistered)
		{
			RegisterCallbacks();
		}
	}

	private void RegisterCallbacks()
	{
		if (graph.entity?.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.AddTriggerEnterHandler(null, OnTriggerCollider);
			collider.AddTriggerStayHandler(null, OnTriggerStayCollider);
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(entityType, logErrorWhenCantGet: true);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				collider.AddCollisionProbeEnterHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeEnter);
			}
		}
		m_HasRegistered = true;
	}

	private void UnregisterCallbacks()
	{
		if (graph.entity?.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.RemoveTriggerEnterHandler(null, OnTriggerCollider);
			collider.RemoveTriggerStayHandler(null, OnTriggerStayCollider);
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(entityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				collider.RemoveCollisionProbeEnterHandler(null, collisionLayerFromEntityType, OnCollisionProbeEnter);
			}
		}
		m_HasRegistered = false;
	}
}
