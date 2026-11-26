using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Switch Random", 0)]
[Category("Flow Controllers/Switchers")]
[Description("Calls one random output each time In is called.")]
[ContextDefinedOutputs(new Type[]
{
	typeof(Flow),
	typeof(int)
})]
public class Random : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 4;

	private int current;

	protected override void RegisterPorts()
	{
		List<FlowOutput> outs = new List<FlowOutput>();
		for (int i = 0; i < _portCount; i++)
		{
			outs.Add(AddFlowOutput(i.ToString()));
		}
		AddFlowInput("In", (Flow f) =>
		{
			current = UnityEngine.Random.Range(0, _portCount);
			outs.get_Item(current).Call(f);
		});
		AddValueOutput("Current", () => current);
	}
}
