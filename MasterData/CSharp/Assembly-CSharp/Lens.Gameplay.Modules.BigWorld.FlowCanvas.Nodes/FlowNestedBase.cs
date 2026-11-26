using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("Encapsulates a SubGraph able to control independently.")]
public abstract class FlowNestedBase<T> : FlowNodeNested<T>, IDropedReferenceNode, IGraphElement, IUpdatable where T : Graph
{
	public BBParameter<T> _subGraph;

	private ValueInput<Component> targetAgent;

	private FlowOutput onStart;

	private FlowOutput onUpdate;

	private FlowOutput onFinish;

	private bool paused;

	private bool endResult;

	public override T subGraph
	{
		get
		{
			return _subGraph.value;
		}
		set
		{
			_subGraph.value = value;
		}
	}

	public override BBParameter subGraphParameter => _subGraph;

	public override Alignment2x2 iconAlignment => Alignment2x2.Bottom;

	void IDropedReferenceNode.SetTarget(Object target)
	{
		_subGraph.value = target as T;
	}

	protected override void RegisterPorts()
	{
		targetAgent = AddValueInput<Component>("Agent");
		AddFlowInput("Start", Start);
		AddFlowInput("Stop", Stop);
		AddFlowInput("Pause", Pause);
		AddFlowInput("Resume", Resume);
		onStart = AddFlowOutput("Start");
		onUpdate = AddFlowOutput("Update");
		onFinish = AddFlowOutput("Finish");
		AddValueOutput("Runtime", () => currentInstance.elapsedTime);
		AddValueOutput("Result", () => endResult);
	}

	private void Start(Flow f)
	{
		paused = false;
		status = Status.Running;
		this.TryStartSubGraph(targetAgent.value, (bool result) =>
		{
			endResult = result;
			OnStop(f);
		});
		f.Call(onStart);
	}

	private void Stop(Flow f)
	{
		this.TryStopSubGraph();
	}

	private void OnStop(Flow f)
	{
		status = Status.Resting;
		f.Call(onFinish);
	}

	private void Pause(Flow f)
	{
		paused = true;
		this.TryPauseSubGraph();
	}

	private void Resume(Flow f)
	{
		paused = false;
		this.TryResumeSubGraph();
	}

	void IUpdatable.Update()
	{
		if (!paused && this.TryUpdateSubGraph() && currentInstance.isRunning)
		{
			onUpdate.Call(default);
		}
	}
}
