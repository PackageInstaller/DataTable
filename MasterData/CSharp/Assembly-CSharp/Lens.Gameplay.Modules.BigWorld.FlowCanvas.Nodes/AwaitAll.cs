using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Flow Controllers/Flow Merge")]
[Description("Await all flow inputs to be called within the max allowed await time.\n- If MaxAwaitTime is 0, then all inputs must be called at the same time.\n- If MaxAwaitTime is -1, then the await time is infinity.")]
[Obsolete("Use AND")]
public class AwaitAll : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[MinValue(2)]
	[DelayedField]
	[GatherPortsCallback]
	private int _portCount = 2;

	public float maxAwaitTime = -1f;

	private FlowOutput fOut;

	private float[] calls;

	private int lastFrameCall;

	public override void OnGraphStarted()
	{
		Reset();
	}

	protected override void RegisterPorts()
	{
		calls = new float[_portCount];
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

	private void Reset()
	{
		for (int i = 0; i < calls.Length; i++)
		{
			calls[i] = float.NegativeInfinity;
		}
	}

	private void Check(int index, Flow f)
	{
		float num = ((maxAwaitTime < 0f) ? 0f : Time.time);
		calls[index] = num;
		for (int i = 0; i < calls.Length; i++)
		{
			if (num - calls[i] > Mathf.Abs(maxAwaitTime))
			{
				return;
			}
		}
		if (Time.frameCount != lastFrameCall)
		{
			lastFrameCall = Time.frameCount;
			Reset();
			fOut.Call(f);
		}
	}
}
