using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity呆在Trigger", 0)]
[Category("WorldNodes/WorldEvents/Physics")]
[Description("当Entity产生Trigger时")]
public class OnEntityStayTrigger : EventNode
{
	private FlowOutput o;

	private EntityHandle triggeredEntity;

	public EEntityType entityType;

	protected override void RegisterPorts()
	{
		o = AddFlowOutput(" ");
		AddValueOutput("Entity", () => triggeredEntity);
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		if (graph.entity.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.RemoveTriggerStayHandler(null, OnTriggerCollider);
		}
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		if (graph.entity.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.AddTriggerStayHandler(null, OnTriggerCollider);
		}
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
}
