using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("Stops and cease execution of the FlowSript")]
public class Finish : FlowControlNode
{
	protected override void RegisterPorts()
	{
		ValueInput<bool> c = AddValueInput<bool>("Success");
		AddFlowInput("In", (Flow f) =>
		{
			graph.Stop(c.value);
		});
	}
}
