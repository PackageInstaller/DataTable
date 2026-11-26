using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Switch Integer (Legacy)", 0)]
[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on an integer value. The Default output is called when the Index value is out of range.")]
[ContextDefinedInputs(new Type[] { typeof(int) })]
[Obsolete("Use Switch Integer")]
public class SwitchInt : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 4;

	protected override void RegisterPorts()
	{
		ValueInput<int> selector = AddValueInput<int>("Value", "Index");
		FlowOutput[] cases = new FlowOutput[_portCount];
		for (int i = 0; i < cases.Length; i++)
		{
			cases[i] = AddFlowOutput(i.ToString());
		}
		FlowOutput defaultCase = AddFlowOutput("Default");
		AddFlowInput("In", (Flow f) =>
		{
			int value = selector.value;
			f.Call((value >= 0 && value < cases.Length) ? cases[value] : defaultCase);
		});
	}
}
