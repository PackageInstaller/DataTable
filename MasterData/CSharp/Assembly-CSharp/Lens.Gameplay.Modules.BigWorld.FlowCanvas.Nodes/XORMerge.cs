using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("XOR", 0)]
[Category("Flow Controllers/Flow Merge")]
[Description("Calls Out when either single Input is called, but no other is in the same frame.")]
[Obsolete]
public class XORMerge : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 2;

	private FlowOutput fOut;

	private int[] calls;

	private int lastFrameCall;

	protected override void RegisterPorts()
	{
		calls = new int[_portCount];
		fOut = AddFlowOutput("Out");
		for (int i = 0; i < _portCount; i++)
		{
			int i2 = i;
			AddFlowInput(i2.ToString(), (Flow f) =>
			{
				Check(i2, f);
			});
		}
	}

	private void Check(int index, Flow f)
	{
		calls[index] = Time.frameCount;
		for (int i = 0; i < calls.Length; i++)
		{
			if (i != index && calls[i] == lastFrameCall)
			{
				return;
			}
		}
		fOut.Call(f);
		lastFrameCall = Time.frameCount;
	}
}
