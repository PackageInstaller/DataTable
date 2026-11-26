using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on a comparison between two comparable objects")]
[Name("SwitchComparison(Float)", 0)]
[ContextDefinedInputs(new Type[] { typeof(int) })]
public class SwitchComparisonFloat : FlowControlNode
{
	protected override void RegisterPorts()
	{
		FlowOutput greater = AddFlowOutput("A > B", ">");
		FlowOutput less = AddFlowOutput("A < B", "<");
		ValueInput<float> a = AddValueInput<float>("A");
		ValueInput<float> b = AddValueInput<float>("B");
		AddFlowInput("In", (Flow f) =>
		{
			float value = a.value;
			float value2 = b.value;
			float num = value2;
			if (value > num)
			{
				greater.Call(f);
			}
			if (value < num)
			{
				less.Call(f);
			}
		});
	}
}
