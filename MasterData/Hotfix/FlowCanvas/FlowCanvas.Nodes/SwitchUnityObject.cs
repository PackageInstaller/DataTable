using System;
using System.Collections.Generic;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on a Unity Object value. The Default output is called if there is no other matching output same as the input value")]
[ContextDefinedInputs(new Type[] { typeof(UnityEngine.Object) })]
[HasRefreshButton]
[ExposeAsDefinition]
public class SwitchUnityObject<T> : FlowControlNode where T : UnityEngine.Object
{
	[Name("Cases", 0)]
	public List<T> objectCases = new List<T>();

	protected override void RegisterPorts()
	{
		ValueInput<T> selector = AddValueInput<T>("Value");
		FlowOutput[] cases = new FlowOutput[objectCases.Count];
		for (int i = 0; i < cases.Length; i++)
		{
			cases[i] = AddFlowOutput((objectCases.get_Item(i) != null) ? objectCases.get_Item(i).name : "null", i.ToString());
		}
		FlowOutput defaultCase = AddFlowOutput("Default");
		AddValueOutput("Value", () => selector.value);
		AddFlowInput("In", (Flow f) =>
		{
			T value = selector.value;
			bool flag = false;
			if (value != null)
			{
				for (int j = 0; j < objectCases.Count; j++)
				{
					if (object.Equals(value, objectCases.get_Item(j)))
					{
						flag = true;
						cases[j].Call(f);
					}
				}
			}
			if (!flag)
			{
				defaultCase.Call(f);
			}
		});
	}
}
