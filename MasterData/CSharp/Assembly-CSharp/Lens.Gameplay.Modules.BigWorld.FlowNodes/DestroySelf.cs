using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("摧毁自身", 0)]
[Description("摧毁蓝图所在的实体")]
public class DestroySelf : FlowControlNode
{
	public override string name => "<size=20> 湮灭！</size>";

	protected override void RegisterPorts()
	{
		AddFlowInput("In", (Flow f) =>
		{
			flowGraph.Stop();
			if (graph.entity.entity is ItemEntity itemEntity)
			{
				EntityManager.OnEntityDead(itemEntity.data.entityId, triggerDyingHandler: false);
			}
			else
			{
				Error($"无法摧毁实体 {graph.entity}");
			}
		});
	}
}
