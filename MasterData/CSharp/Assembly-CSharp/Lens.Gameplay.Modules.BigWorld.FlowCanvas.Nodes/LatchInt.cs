using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Latch Integer", 0)]
[Category("Flow Controllers/Flow Convert")]
[Description("Convert a Flow signal to an integer value")]
[ContextDefinedOutputs(new Type[] { typeof(int) })]
public class LatchInt : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 4;

	private int latched;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		for (int i = 0; i < _portCount; i++)
		{
			int i2 = i;
			AddFlowInput(i2.ToString(), (Flow f) =>
			{
				latched = i2;
				o.Call(f);
			});
		}
		AddValueOutput("Value", () => latched);
	}
}
