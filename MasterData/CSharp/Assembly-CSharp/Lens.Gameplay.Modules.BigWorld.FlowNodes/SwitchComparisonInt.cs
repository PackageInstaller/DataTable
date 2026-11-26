using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on a comparison between two comparable objects")]
[Name("SwitchComparison(Int)", 0)]
[ContextDefinedInputs(new Type[] { typeof(int) })]
public class SwitchComparisonInt : FlowControlNode
{
	protected override void RegisterPorts()
	{
		FlowOutput equal = AddFlowOutput("A = B", "==");
		FlowOutput notEqual = AddFlowOutput("A ≠ B", "!=");
		FlowOutput greater = AddFlowOutput("A > B", ">");
		FlowOutput less = AddFlowOutput("A < B", "<");
		ValueInput<int> a = AddValueInput<int>("A");
		ValueInput<int> b = AddValueInput<int>("B");
		AddFlowInput("In", (Flow f) =>
		{
			int value = a.value;
			int value2 = b.value;
			int num = value2;
			if (value == num)
			{
				equal.Call(f);
			}
			else
			{
				notEqual.Call(f);
			}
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
