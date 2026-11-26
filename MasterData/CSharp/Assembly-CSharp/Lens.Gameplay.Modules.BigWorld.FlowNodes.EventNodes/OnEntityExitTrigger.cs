using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity离开Trigger", 0)]
[Category("Events/Physics")]
[Description("当Entity首次离开Trigger时")]
public class OnEntityExitTrigger : EventNode
{
	private FlowOutput o;

	private EntityHandle triggeredEntity;

	public EEntityType entityType;

	protected override void RegisterPorts()
	{
		o = AddFlowOutput(" ");
		AddValueOutput("Entity", () => triggeredEntity);
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		RegisterCallbacks();
	}

	public override void OnGraphStoped()
	{
		UnregisterCallbacks();
		base.OnGraphStoped();
	}

	private void OnTriggerCollider(Collider collider)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle != null && entityFromCollider.entityHandle.GetEntity<AliveEntity>().data != null && entityType == entityFromCollider.entityHandle.GetEntity<AliveEntity>().data.entityType)
		{
			triggeredEntity = entityFromCollider.entityHandle;
			o.Call(default);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe && entityCollisionProbe.entityHandle.entity != null && entityCollisionProbe.entityHandle.entity.data != null && entityType == entityCollisionProbe.entityHandle.entity.data.entityType)
		{
			triggeredEntity = entityCollisionProbe.entityHandle;
			o.Call(default);
		}
	}

	private void RegisterCallbacks()
	{
		if (graph.entity?.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.AddTriggerExitHandler(null, OnTriggerCollider);
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(entityType, logErrorWhenCantGet: true);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				collider.AddCollisionProbeExitHandler(null, isTrigger: true, collisionLayerFromEntityType, OnCollisionProbeExit);
			}
		}
	}

	private void UnregisterCallbacks()
	{
		if (graph.entity?.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.RemoveTriggerExitHandler(null, OnTriggerCollider);
			ECollisionMask collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(entityType);
			if (collisionLayerFromEntityType != ECollisionMask.None)
			{
				collider.RemoveCollisionProbeExitHandler(null, collisionLayerFromEntityType, OnCollisionProbeExit);
			}
		}
	}
}
