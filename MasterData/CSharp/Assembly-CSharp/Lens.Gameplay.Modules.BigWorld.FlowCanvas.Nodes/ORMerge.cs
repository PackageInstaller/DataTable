using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("OR", 0)]
[Category("Flow Controllers/Flow Merge")]
[Description("Calls Out when either input is called, but only once per frame regardless of how many inputs are called.")]
public class ORMerge : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[MinValue(2)]
	[DelayedField]
	[GatherPortsCallback]
	private int _portCount = 2;

	private FlowOutput fOut;

	private int lastFrameCall;

	protected override void RegisterPorts()
	{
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
		if (Time.frameCount != lastFrameCall)
		{
			lastFrameCall = Time.frameCount;
			fOut.Call(f);
		}
	}
}
