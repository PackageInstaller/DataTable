using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Identity", 100)]
[Description("Use for organization.")]
public class Dummy : FlowControlNode
{
	public override string name => null;

	protected override void RegisterPorts()
	{
		FlowOutput fOut = AddFlowOutput(" ", "Out");
		AddFlowInput(" ", "In", (Flow f) =>
		{
			fOut.Call(f);
		});
	}
}
