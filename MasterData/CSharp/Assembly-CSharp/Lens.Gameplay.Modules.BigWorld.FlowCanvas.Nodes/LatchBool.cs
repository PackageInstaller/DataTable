using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Latch Condition", 0)]
[Category("Flow Controllers/Flow Convert")]
[Description("Convert a Flow signal to boolean value")]
[ContextDefinedOutputs(new Type[] { typeof(bool) })]
[DeserializeFrom("FlowCanvas.Nodes.Latch")]
public class LatchBool : FlowControlNode
{
	private bool latched;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("True", (Flow f) =>
		{
			latched = true;
			o.Call(f);
		});
		AddFlowInput("False", (Flow f) =>
		{
			latched = false;
			o.Call(f);
		});
		AddValueOutput("Value", () => latched);
	}
}
