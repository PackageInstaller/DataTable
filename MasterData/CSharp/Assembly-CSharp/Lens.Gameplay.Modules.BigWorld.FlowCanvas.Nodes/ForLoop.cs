using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("Perform a for loop")]
[Category("Flow Controllers/Iterators")]
[ContextDefinedInputs(new Type[] { typeof(int) })]
[ContextDefinedOutputs(new Type[] { typeof(int) })]
public class ForLoop : FlowControlNode
{
	[Tooltip("If true, loop will start from last and decrease by increment towards start")]
	public bool reverse;

	private int current;

	private bool broken;

	private ValueInput<int> first;

	private ValueInput<int> last;

	private ValueInput<int> step;

	protected override void RegisterPorts()
	{
		first = AddValueInput<int>("First");
		last = AddValueInput<int>("Last", "Loops");
		step = AddValueInput<int>("Step").SetDefaultAndSerializedValue(1);
		AddValueOutput("Index", () => current);
		FlowOutput fCurrent = AddFlowOutput("Do");
		FlowOutput fFinish = AddFlowOutput("Done");
		AddFlowInput("In", (Flow f) =>
		{
			current = 0;
			broken = false;
			f.BeginBreakBlock(() =>
			{
				broken = true;
			});
			int num = Mathf.Max(Mathf.Abs(step.value), 1);
			if (!reverse)
			{
				for (int num2 = first.value; num2 <= last.value; num2 += num)
				{
					if (broken)
					{
						break;
					}
					current = num2;
					fCurrent.Call(f);
				}
			}
			else
			{
				int num3 = last.value;
				while (num3 >= first.value && !broken)
				{
					current = num3;
					fCurrent.Call(f);
					num3 -= num;
				}
			}
			f.EndBreakBlock();
			fFinish.Call(f);
		});
		AddFlowInput("Break", (Flow f) =>
		{
			broken = true;
		});
	}
}
