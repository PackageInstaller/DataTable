using System.Collections;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Name("Coroutine", 0)]
[Category("Flow Controllers/Iterators")]
[Description("Start a Coroutine that will repeat until Break is signaled")]
public class CoroutineState : FlowControlNode
{
	private bool active;

	private Coroutine coroutine;

	public override void OnGraphStoped()
	{
		if (coroutine != null)
		{
			StopCoroutine(coroutine);
			active = false;
		}
	}

	protected override void RegisterPorts()
	{
		FlowOutput fStart = AddFlowOutput("Start");
		FlowOutput fUpdate = AddFlowOutput("Update");
		FlowOutput fFinish = AddFlowOutput("Finish");
		AddFlowInput("Start", (Flow f) =>
		{
			if (!active)
			{
				active = true;
				coroutine = StartCoroutine(DoRepeat(fStart, fUpdate, fFinish, f));
			}
		});
		AddFlowInput("Break", (Flow f) =>
		{
			active = false;
		});
	}

	private IEnumerator DoRepeat(FlowOutput fStart, FlowOutput fUpdate, FlowOutput fFinish, Flow f)
	{
		fStart.Call(f);
		f.BeginBreakBlock(() =>
		{
			active = false;
		});
		while (active)
		{
			while (!graph.didUpdateLastFrame)
			{
				yield return null;
			}
			fUpdate.Call(f);
			yield return null;
		}
		f.EndBreakBlock();
		fFinish.Call(f);
	}
}
