using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[ExposeAsDefinition]
[ContextDefinedInputs(new Type[]
{
	typeof(Wild),
	typeof(string)
})]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[Category("Flow Controllers/Selectors")]
[Description("Select a Result value out of the input cases provided, based on a String")]
[HasRefreshButton]
public class SelectOnString<T> : FlowControlNode
{
	[Name("Cases", 0)]
	public List<string> stringCases = new List<string>();

	protected override void RegisterPorts()
	{
		ValueInput<string> selector = AddValueInput<string>("Value");
		ValueInput<T>[] cases = new ValueInput<T>[stringCases.Count];
		for (int i = 0; i < stringCases.Count; i++)
		{
			if (stringCases.get_Item(i) != null)
			{
				cases[i] = AddValueInput<T>($"Is \"{stringCases.get_Item(i).ToString()}\"", i.ToString());
			}
		}
		ValueInput<T> defaultCase = AddValueInput<T>("Default");
		AddValueOutput("Result", "Value", () =>
		{
			string value = selector.value;
			if (value != null)
			{
				for (int j = 0; j < cases.Length; j++)
				{
					if (value.Equals(stringCases.get_Item(j), StringComparison.OrdinalIgnoreCase))
					{
						return cases[j].value;
					}
				}
			}
			return defaultCase.value;
		});
	}
}
