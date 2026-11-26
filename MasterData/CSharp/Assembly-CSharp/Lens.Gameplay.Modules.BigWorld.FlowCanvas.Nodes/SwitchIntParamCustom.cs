using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Switch Integer BBParameter", 0)]
[Category("Flow Controllers/Switchers")]
[Description("可以利用黑板值进行Switch Case处理")]
[ContextDefinedInputs(new Type[] { typeof(int) })]
[HasRefreshButton]
public class SwitchIntParamCustom : FlowControlNode
{
	[Name("Cases", 0)]
	public List<BBParameter<int>> intCases = new List<BBParameter<int>>();

	protected override void RegisterPorts()
	{
		ValueInput<int> selector = AddValueInput<int>("Value", "Index");
		FlowOutput[] cases = new FlowOutput[intCases.Count];
		for (int i = 0; i < cases.Length; i++)
		{
			cases[i] = AddFlowOutput($"Case {intCases.get_Item(i).name}", i.ToString());
		}
		FlowOutput defaultCase = AddFlowOutput("Default");
		AddFlowInput("In", (Flow f) =>
		{
			int value = selector.value;
			bool flag = false;
			for (int j = 0; j < intCases.Count; j++)
			{
				if (value == intCases.get_Item(j).value)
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
