using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("Enumerate a dictionary for each of it's key/value pairs")]
[Category("Flow Controllers/Iterators")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[ExposeAsDefinition]
public class ForEachDictionary<T> : FlowControlNode
{
	private T currentObject;

	private string currentKey;

	private bool broken;

	protected override void RegisterPorts()
	{
		ValueInput<IDictionary<string, T>> dic = AddValueInput<IDictionary<string, T>>("Value");
		AddValueOutput("CurrentValue", () => currentObject);
		AddValueOutput("CurrentKey", () => currentKey);
		FlowOutput fCurrent = AddFlowOutput("Do");
		FlowOutput fFinish = AddFlowOutput("Done");
		AddFlowInput("In", (Flow f) =>
		{
			IDictionary<string, T> value = dic.value;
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
				foreach (KeyValuePair<string, T> item in value)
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
