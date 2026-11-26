using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("On Graph Enable", 9)]
[Category("Events/Graph")]
[Description("Called whenever the Graph is Resume.")]
[ExecutionPriority(9)]
public class ObjectEnableEvent : EventNode
{
	private FlowOutput enable;

	protected override void RegisterPorts()
	{
		enable = AddFlowOutput("Out");
	}
}
