using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("持续向目标旋转", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("向目标Entity或者单位以一定速度旋转，与目标的角度小于等于precision或步长时或者中断时停止旋转，并且调用Completed。\nprecision小于零时，该节点不会自动退出。\n速度单位为(角度/s)")]
[ContextDefinedInputs(new Type[] { typeof(EntityHandle) })]
[ContextDefinedOutputs(new Type[] { typeof(Quaternion) })]
public class RotateToTarget : FlowNode, IRunning, IGraphElement
{
	public enum TargetType
	{
		Entity,
		Position
	}

	public enum SpeedType
	{
		[InspectorName("自定义")]
		custom,
		[InspectorName("匀加速")]
		uniformLinear,
		[InspectorName("曲线采样")]
		animationCurve
	}

	[GatherPortsCallback]
	[Name("目标类型", 0)]
	public TargetType targetType;

	[GatherPortsCallback]
	[Name("速度类型", 0)]
	public SpeedType speedType;

	private FlowInput _in;

	private FlowInput _interrupt;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _finish;

	[RequiredField]
	private ValueInput<EntityHandle> targetEntity;

	private ValueInput<Vector3> targetPosition;

	private ValueInput<float> speed;

	private ValueInput<float> acceleration;

	private ValueInput<float> targetSpeed;

	private ValueInput<float> duration;

	private ValueInput<AnimationCurve> curve;

	[ExposeField]
	public float precision = 1f;

	private float countDown;

	private float curSpeed;

	private Flow flow;

	private bool m_IsOver;

	public bool isRunning { get; set; }

	public override bool ignoreSelfInstancePortAssignment => true;

	public override string name => $"  向目标{targetType}旋转  ";

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		_interrupt = AddFlowInput("Interrupt", OnInterrupt);
		_out = AddFlowOutput(" ");
		_update = AddFlowOutput("Update");
		_finish = AddFlowOutput("Completed");
		if (targetType == TargetType.Entity)
		{
			targetEntity = AddValueInput<EntityHandle>("目标Entity", "targetEntity");
		}
		else
		{
			targetPosition = AddValueInput<Vector3>("目标Position", "targetPosition");
		}
		if (speedType == SpeedType.custom)
		{
			speed = AddValueInput<float>("角速度", "speed");
		}
		else if (speedType == SpeedType.uniformLinear)
		{
			speed = AddValueInput<float>("初始角速度", "speed");
			acceleration = AddValueInput<float>("加速度", "acceleration");
			targetSpeed = AddValueInput<float>("最终角速度", "targetSpeed");
		}
		else if (speedType == SpeedType.animationCurve)
		{
			speed = AddValueInput<float>("初始角速度", "speed");
			targetSpeed = AddValueInput<float>("最终角速度", "targetSpeed");
			curve = AddValueInput<AnimationCurve>("曲线", "curve");
			duration = AddValueInput<float>("持续时间", "duration");
		}
	}

	private void OnInput(Flow f)
	{
		m_IsOver = false;
		flowGraph.StartRunning(this);
		curSpeed = speed.value;
		if (speedType == SpeedType.animationCurve)
		{
			countDown = duration.value;
		}
		_out.Call(f);
	}

	private void OnInterrupt(Flow f)
	{
		if (isRunning)
		{
			m_IsOver = true;
			flowGraph.StopRunning(this);
			_finish.Call(f);
		}
	}

	public void Running()
	{
		if (m_IsOver)
		{
			flowGraph.StopRunning(this);
			_finish.Call(flow);
			return;
		}
		EntityHandle entityHandle = flowGraph.entity;
		Vector3 vector = entityHandle.GetEntity<AliveEntity>().data.transform.position;
		Vector3 normalized = (((targetType == TargetType.Entity) ? targetEntity.value.GetEntity<AliveEntity>().transform.position : targetPosition.value) - vector).normalized;
		Quaternion rotation = Quaternion.RotateTowards(entityHandle.GetEntity<AliveEntity>().data.transform.rotation, Quaternion.LookRotation(normalized, entityHandle.GetEntity<AliveEntity>().transform.up), curSpeed * flowGraph.deltaTime);
		entityHandle.GetEntity<AliveEntity>().SetRotation(rotation);
		float num = Vector3.Angle(entityHandle.GetEntity<AliveEntity>().data.transform.forward, normalized);
		if (precision > 0f && (num <= precision || num <= curSpeed * flowGraph.deltaTime))
		{
			m_IsOver = true;
			return;
		}
		if (speedType == SpeedType.uniformLinear)
		{
			float value = acceleration.value;
			curSpeed += acceleration.value * flowGraph.deltaTime;
			if (value > 0f)
			{
				if (curSpeed > targetSpeed.value)
				{
					curSpeed = targetSpeed.value;
				}
			}
			else if (curSpeed < targetSpeed.value)
			{
				curSpeed = targetSpeed.value;
			}
		}
		else if (speedType == SpeedType.animationCurve)
		{
			float value2 = speed.value;
			float value3 = targetSpeed.value;
			countDown -= flowGraph.deltaTime;
			if (countDown <= 0f)
			{
				curSpeed = value3;
			}
			else
			{
				curSpeed = curve.value.Evaluate(1f - countDown / duration.value) * (value3 - value2) + value2;
			}
		}
		else if (speedType == SpeedType.custom)
		{
			curSpeed = speed.value;
		}
		_update.Call(flow);
	}
}
