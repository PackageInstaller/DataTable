using System;
using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Flow Controllers/Filters")]
[Description("Filters the flow execution so that it can't be called very frequently")]
[ContextDefinedInputs(new Type[] { typeof(float) })]
[ContextDefinedOutputs(new Type[] { typeof(float) })]
public class Cooldown : FlowControlNode
{
	private IEnumerator coroutine;

	private float remaining;

	private float remainingNormalized;

	private FlowOutput start;

	private FlowOutput finish;

	private FlowOutput update;

	private ValueInput<float> time;

	public override string name => base.name + string.Format(" [{0}]", remaining.ToString("0.0"));

	public override void OnGraphStarted()
	{
		remaining = 0f;
		remainingNormalized = 0f;
		coroutine = null;
	}

	public override void OnGraphStoped()
	{
		if (coroutine != null)
		{
			StopCoroutine(coroutine);
			coroutine = null;
			remaining = 0f;
			remainingNormalized = 0f;
		}
	}

	protected override void RegisterPorts()
	{
		start = AddFlowOutput("Start", "Out");
		update = AddFlowOutput("Update");
		finish = AddFlowOutput("Finish", "Ready");
		time = AddValueInput<float>("Time").SetDefaultAndSerializedValue(1f);
		AddValueOutput("Time Left", "Current", () => Mathf.Max(remaining, 0f));
		AddValueOutput("Normalized", () => Mathf.Clamp01(remainingNormalized));
		AddFlowInput("In", Begin);
		AddFlowInput("Cancel", Cancel);
	}

	private void Begin(Flow f)
	{
		if (remaining <= 0f && coroutine == null)
		{
			coroutine = CountDown(f);
			StartCoroutine(coroutine);
		}
	}

	private void Cancel(Flow f)
	{
		if (coroutine != null)
		{
			StopCoroutine(coroutine);
			coroutine = null;
			remaining = 0f;
			remainingNormalized = 0f;
		}
	}

	private IEnumerator CountDown(Flow f)
	{
		SetStatus(Status.Running);
		float total = (remaining = time.value);
		start.Call(f);
		while (remaining > 0f)
		{
			while (!graph.didUpdateLastFrame)
			{
				yield return null;
			}
			remaining = total - elapsedTime;
			remainingNormalized = remaining / total;
			update.Call(f);
			yield return null;
		}
		coroutine = null;
		finish.Call(f);
		SetStatus(Status.Resting);
	}
}
