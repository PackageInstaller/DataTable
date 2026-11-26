using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Variables/New")]
[Description("Create a collection of <T> objects")]
[ContextDefinedInputs(new Type[] { typeof(Wild) })]
[ContextDefinedOutputs(new Type[] { typeof(List<>) })]
public class CreateCollection<T> : FlowNode
{
	[SerializeField]
	[ExposeField]
	[MinValue(2)]
	[DelayedField]
	[GatherPortsCallback]
	private int _portCount = 4;

	protected override void RegisterPorts()
	{
		List<ValueInput<T>> ins = new List<ValueInput<T>>();
		for (int i = 0; i < _portCount; i++)
		{
			ins.Add(AddValueInput<T>("Element" + i));
		}
		AddValueOutput("Collection", () => ins.Select((ValueInput<T> p) => p.value).ToArray());
	}
}
