using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("On Resume", 9)]
[Category("Events/Graph")]
[Description("Called whenever the Graph is Resume.")]
[ExecutionPriority(9)]
public class ResumeEvent : EventNode
{
	private FlowOutput enable;

	public override void OnGraphUnpaused()
	{
		enable.Call(default);
	}

	protected override void RegisterPorts()
	{
		enable = AddFlowOutput("Out");
	}
}
