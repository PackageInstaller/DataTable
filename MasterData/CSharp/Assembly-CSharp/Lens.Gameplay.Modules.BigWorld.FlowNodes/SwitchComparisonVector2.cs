using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on a comparison between two comparable objects")]
[Name("SwitchComparison(Vector2)", 0)]
[ContextDefinedInputs(new Type[] { typeof(Vector2) })]
public class SwitchComparisonVector2 : FlowControlNode
{
	protected override void RegisterPorts()
	{
		FlowOutput equal = AddFlowOutput("A == B", "==");
		FlowOutput notEqual = AddFlowOutput("A != B", "!=");
		ValueInput<Vector2> a = AddValueInput<Vector2>("A");
		ValueInput<Vector2> b = AddValueInput<Vector2>("B");
		AddFlowInput("In", (Flow f) =>
		{
			Vector2 value = a.value;
			Vector2 value2 = b.value;
			Vector2 vector = value;
			Vector2 vector2 = value2;
			if (vector == vector2)
			{
				equal.Call(f);
			}
			else
			{
				notEqual.Call(f);
			}
		});
	}
}
