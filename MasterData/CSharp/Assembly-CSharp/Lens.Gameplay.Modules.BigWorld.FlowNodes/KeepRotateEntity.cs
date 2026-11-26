using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("持续旋转", 1)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("每帧将单位旋转一定角度, 终止条件为True时任务结束，调用Completed")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class KeepRotateEntity : FlowNode, IRunning, IGraphElement
{
	private FlowInput _input;

	private FlowInput _stop;

	private FlowOutput _output;

	private FlowOutput _update;

	private FlowOutput _finished;

	private ValueInput<Vector3> euAngle;

	private ValueInput<bool> finishCondition;

	private Flow flow;

	public bool isRunning { get; set; }

	protected override void RegisterPorts()
	{
		_input = AddFlowInput("In", StartFlow);
		_stop = AddFlowInput("Stop", StopFlow);
		_output = AddFlowOutput("Start");
		_update = AddFlowOutput("Update");
		_finished = AddFlowOutput("Completed");
		euAngle = AddValueInput<Vector3>("角度每秒", "angle");
		finishCondition = AddValueInput<bool>("终止条件", "finishCondition").SetDefaultAndSerializedValue(v: false);
	}

	public void Running()
	{
		if (finishCondition.value)
		{
			StopFlow(flow);
			return;
		}
		flowGraph.entity.GetEntity<AliveEntity>().Rotate(euAngle.value * flowGraph.deltaTime);
		_update.Call(flow);
	}

	public void StartFlow(Flow f)
	{
		flow = f;
		flowGraph.StartRunning(this);
		_output.Call(f);
	}

	public void StopFlow(Flow flow)
	{
		flowGraph.StopRunning(this);
		_finished.Call(flow);
	}
}
