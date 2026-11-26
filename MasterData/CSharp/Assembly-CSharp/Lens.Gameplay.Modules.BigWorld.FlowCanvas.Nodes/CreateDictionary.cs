using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Variables/New")]
[Description("Create a Dictionary of <string, T> objects")]
[ContextDefinedInputs(new Type[]
{
	typeof(string),
	typeof(Wild)
})]
public class CreateDictionary<T> : FlowNode
{
	[SerializeField]
	[ExposeField]
	[MinValue(2)]
	[DelayedField]
	[GatherPortsCallback]
	private int _portCount = 4;

	protected override void RegisterPorts()
	{
		List<ValueInput<string>> keys = new List<ValueInput<string>>();
		List<ValueInput<T>> values = new List<ValueInput<T>>();
		for (int i = 0; i < _portCount; i++)
		{
			keys.Add(AddValueInput<string>("Key" + i));
			values.Add(AddValueInput<T>("Value" + i));
		}
		AddValueOutput("Dictionary", (ValueHandler<IDictionary<string, T>>)(() =>
		{
			List<string> k = keys.Select((ValueInput<string> x) => x.value).ToList();
			List<T> v = values.Select((ValueInput<T> x) => x.value).ToList();
			return k.ToDictionary((string x) => x, (string x) => v.get_Item(k.IndexOf(x)));
		}), "");
	}
}
