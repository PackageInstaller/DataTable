using System;
using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("While True", 0)]
[Category("Flow Controllers/Iterators")]
[Description("Once called, will continuously call 'Do' while the input boolean condition is true. Once condition becomes or is false, 'Done' is called")]
[ContextDefinedInputs(new Type[] { typeof(bool) })]
public class While : FlowControlNode
{
	private IEnumerator coroutine;

	public override void OnGraphStarted()
	{
		coroutine = null;
	}

	public override void OnGraphStoped()
	{
		if (coroutine != null)
		{
			StopCoroutine(coroutine);
			coroutine = null;
		}
	}

	protected override void RegisterPorts()
	{
		ValueInput<bool> c = AddValueInput<bool>("Condition");
		FlowOutput fUpdate = AddFlowOutput("Do");
		FlowOutput fFinish = AddFlowOutput("Done");
		AddFlowInput("In", (Flow f) =>
		{
			if (coroutine == null)
			{
				coroutine = DoWhile(fUpdate, fFinish, f, c);
				StartCoroutine(coroutine);
			}
		});
	}

	private IEnumerator DoWhile(FlowOutput fUpdate, FlowOutput fFinish, Flow f, ValueInput<bool> condition)
	{
		bool active = true;
		f.BeginBreakBlock(() =>
		{
			active = false;
		});
		while (active && condition.value)
		{
			while (!graph.didUpdateLastFrame)
			{
				yield return null;
			}
			fUpdate.Call(f);
			yield return null;
		}
		coroutine = null;
		f.EndBreakBlock();
		fFinish.Call(f);
	}
}
