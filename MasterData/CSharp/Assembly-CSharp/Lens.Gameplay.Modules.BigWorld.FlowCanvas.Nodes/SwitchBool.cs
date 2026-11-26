using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Switch Condition", 0)]
[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on a conditional boolean value")]
[ContextDefinedInputs(new Type[] { typeof(bool) })]
public class SwitchBool : FlowControlNode
{
	protected override void RegisterPorts()
	{
		ValueInput<bool> selector = AddValueInput<bool>("Condition");
		FlowOutput caseTrue = AddFlowOutput("True");
		FlowOutput caseFalse = AddFlowOutput("False");
		FlowOutput caseThen = AddFlowOutput("Then");
		AddFlowInput("In", (Flow f) =>
		{
			f.Call(selector.value ? caseTrue : caseFalse);
			f.Call(caseThen);
		});
	}
}
