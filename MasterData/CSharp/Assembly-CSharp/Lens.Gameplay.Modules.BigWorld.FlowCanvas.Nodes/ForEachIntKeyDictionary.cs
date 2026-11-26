using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("Enumerate a dictionary for each of it's key/value pairs")]
[Category("Flow Controllers/Iterators")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[ExposeAsDefinition]
public class ForEachIntKeyDictionary<T> : FlowControlNode
{
	private T currentObject;

	private int currentKey;

	private bool broken;

	protected override void RegisterPorts()
	{
		ValueInput<IDictionary<int, T>> dic = AddValueInput<IDictionary<int, T>>("Value");
		AddValueOutput("CurrentValue", () => currentObject);
		AddValueOutput("CurrentKey", () => currentKey);
		FlowOutput fCurrent = AddFlowOutput("Do");
		FlowOutput fFinish = AddFlowOutput("Done");
		AddFlowInput("In", (Flow f) =>
		{
			IDictionary<int, T> value = dic.value;
			if (value == null)
			{
				fFinish.Call(f);
			}
			else
			{
				broken = false;
				f.BeginBreakBlock(() =>
				{
					broken = true;
				});
				foreach (KeyValuePair<int, T> item in value)
				{
					if (broken)
					{
						break;
					}
					currentObject = item.Value;
					currentKey = item.Key;
					fCurrent.Call(f);
				}
				f.EndBreakBlock();
				fFinish.Call(f);
			}
		});
		AddFlowInput("Break", (Flow f) =>
		{
			broken = true;
		});
	}
}
