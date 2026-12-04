using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Name("On Start", 8)]
[Category("Events/Graph")]
[Description("Called only once and the first time the Graph is enabled.\nThis is called after all OnAwake events of all graphs and after OnEnable events of this graph.")]
[ExecutionPriority(8)]
public class StartEvent : EventNode
{
	private FlowOutput start;

	private bool called;

	public override void OnPostGraphStarted()
	{
		if (graphAgent is GraphOwner)
		{
			GraphOwner graphOwner = graphAgent as GraphOwner;
			if (graphOwner.updateMode == Graph.UpdateMode.Manual)
			{
				graphOwner.onManulTickStart += OnStartCallback;
				return;
			}
			if (!graphOwner.startCalled)
			{
				graphOwner.onMonoBehaviourStart += OnStartCallback;
				return;
			}
		}
		OnStartCallback();
	}

	private void OnStartCallback()
	{
		if (!called && flowGraph.isRunning)
		{
			called = true;
			start.Call(default);
		}
	}

	protected override void RegisterPorts()
	{
		start = AddFlowOutput("Once");
	}
}
