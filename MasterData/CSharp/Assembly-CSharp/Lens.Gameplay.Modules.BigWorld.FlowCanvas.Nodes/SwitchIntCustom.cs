using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Switch Integer", 0)]
[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on an integer value. The Default output is called when the Index value is out of range.")]
[ContextDefinedInputs(new Type[] { typeof(int) })]
[HasRefreshButton]
public class SwitchIntCustom : FlowControlNode
{
	[Name("Cases", 0)]
	public List<int> intCases = new List<int>();

	protected override void RegisterPorts()
	{
		ValueInput<int> selector = AddValueInput<int>("Value", "Index");
		FlowOutput[] cases = new FlowOutput[intCases.Count];
		for (int i = 0; i < cases.Length; i++)
		{
			cases[i] = AddFlowOutput(intCases.get_Item(i).ToString(), i.ToString());
		}
		FlowOutput defaultCase = AddFlowOutput("Default");
		AddFlowInput("In", (Flow f) =>
		{
			int value = selector.value;
			bool flag = false;
			for (int j = 0; j < intCases.Count; j++)
			{
				if (value == intCases.get_Item(j))
				{
					flag = true;
					cases[j].Call(f);
				}
			}
			if (!flag)
			{
				defaultCase.Call(f);
			}
		});
	}
}
