using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity的FSM状态发生变化时", 0)]
[Category("Events/Physics")]
[Description("当Entity的FSM状态发生变化时")]
public class OnEntityFSMStateChange : EventNode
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
		if (triggeredEntity != null)
		{
			triggeredEntity?.GetEntity<AliveEntity>().handler?.onFsmStateChange?.Remove(FSMStateChange);
		}
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		if (!(graph.entity.GetEntity<AliveEntity>().model is ICollider collider))
		{
			return;
		}
		collider.AddTriggerStayHandler(null, (Collider collider2) =>
		{
			PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider2);
			if (entityFromCollider.entityHandle != null && entityFromCollider.entityHandle.GetEntity<AliveEntity>().data != null && entityType == entityFromCollider.entityHandle.GetEntity<AliveEntity>().data.entityType)
			{
				triggeredEntity = entityFromCollider.entityHandle;
				triggeredEntity?.GetEntity<AliveEntity>().handler?.onFsmStateChange?.Add(FSMStateChange);
			}
		});
	}

	private void FSMStateChange(EFsmStateType outStateType, EFsmStateType inStateType)
	{
		o.Call(default);
	}
}
