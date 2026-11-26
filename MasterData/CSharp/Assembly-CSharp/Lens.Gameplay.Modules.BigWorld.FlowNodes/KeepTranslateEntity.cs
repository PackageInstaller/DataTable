using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("持续移动", 1)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("每帧将单位向目标方向移动, 终止条件为True时任务结束，调用Completed")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class KeepTranslateEntity : FlowNode, IRunning, IGraphElement
{
	private FlowInput _input;

	private FlowInput _interrupt;

	private FlowOutput _output;

	private FlowOutput _update;

	private FlowOutput _finished;

	private ValueInput<Vector3> direction;

	private ValueInput<bool> _isOnGround;

	private ValueInput<float> _onGroundOffset;

	private Flow flow;

	public bool isRunning { get; set; }

	protected override void RegisterPorts()
	{
		_input = AddFlowInput(" ", (Flow f) =>
		{
			flow = f;
			flowGraph.StartRunning(this);
			_output.Call(f);
		});
		_output = AddFlowOutput(" ");
		_update = AddFlowOutput("Update");
		_finished = AddFlowOutput("Completed");
		direction = AddValueInput<Vector3>("方向(m/s)", "direction");
		_isOnGround = AddValueInput<bool>("是否贴地", "isOnGround");
		_onGroundOffset = AddValueInput<float>("高度", "onGroundOffset ");
		_interrupt = AddFlowInput("Interrupt", (Flow f) =>
		{
			flowGraph.StopRunning(this);
			_finished.Call(flow);
		});
	}

	public void Running()
	{
		EntityHandle entityHandle = flowGraph.entity;
		if (entityHandle.GetEntity<AliveEntity>().data != null && entityHandle.GetEntity<AliveEntity>().data is ItemData itemData)
		{
			itemData.IsOnGround = _isOnGround.value;
			itemData.OnGroundOffSet = _onGroundOffset.value;
		}
		entityHandle.GetEntity<AliveEntity>().Translate(direction.value);
		_update.Call(flow);
	}
}
