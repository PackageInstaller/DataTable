using System;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("持续向目标移动", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("使moveEntity(为空时默认为蓝图所在entity)向目标Entity或者单位以一定速度移动，与目标的[命中距离]小于等于precision或步长时或者中断时停止移动，并且调用Completed。\nprecision小于零时，该节点不会自动退出。\n速度单位为(m/s)")]
[ContextDefinedInputs(new Type[] { typeof(EntityHandle) })]
[ContextDefinedOutputs(new Type[] { typeof(Vector3) })]
public class MoveToTarget : FlowNode, IRunning, IGraphElement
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

	[Name("忽视高度差", 0)]
	public bool ignoreHeightDifference;

	[Name("完全精准", 0)]
	public bool isPrecise;

	private FlowInput _in;

	private FlowInput _interrupt;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _finish;

	[RequiredField]
	private ValueInput<EntityHandle> m_moveEntity;

	private ValueInput<EntityHandle> targetEntity;

	private ValueInput<Vector3> targetPosition;

	private ValueInput<float> speed;

	private ValueInput<Vector3> offset;

	private ValueInput<float> acceleration;

	private ValueInput<float> targetSpeed;

	private ValueInput<float> duration;

	private ValueInput<float> distance;

	private ValueInput<AnimationCurve> curve;

	private ValueInput<bool> baseOnCamera;

	private ValueInput<bool> toGround;

	private ValueInput<float> maxDistance;

	[ExposeField]
	public float precision = 0.1f;

	private float countDown;

	private float curSpeed;

	private Flow flow;

	private float m_distance;

	public bool isRunning { get; set; }

	public override bool ignoreSelfInstancePortAssignment => true;

	public override string name => $"  向目标{targetType}移动  ";

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		_interrupt = AddFlowInput("Interrupt", OnInterrupt);
		_out = AddFlowOutput(" ");
		_update = AddFlowOutput("Update");
		_finish = AddFlowOutput("Completed");
		offset = AddValueInput<Vector3>("目标偏移", "offset");
		baseOnCamera = AddValueInput<bool>("是否基于镜头朝向", "baseOnCamera");
		m_moveEntity = AddValueInput<EntityHandle>("要移动的entity", "moveEntity");
		toGround = AddValueInput<bool>("是否贴地", "toGround");
		maxDistance = AddValueInput<float>("最大距离(大于0生效)", "maxDistance");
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
			speed = AddValueInput<float>("速度", "speed");
		}
		else if (speedType == SpeedType.uniformLinear)
		{
			speed = AddValueInput<float>("初始速度", "speed");
			acceleration = AddValueInput<float>("加速度", "acceleration");
			targetSpeed = AddValueInput<float>("最终速度", "targetSpeed");
			distance = AddValueInput<float>("减速距离", "distance");
		}
		else if (speedType == SpeedType.animationCurve)
		{
			speed = AddValueInput<float>("初始速度", "speed");
			targetSpeed = AddValueInput<float>("最终速度", "targetSpeed");
			curve = AddValueInput<AnimationCurve>("曲线", "curve");
			duration = AddValueInput<float>("持续时间", "duration");
			_ = CameraManager.mainCamera;
		}
	}

	private void OnInput(Flow f)
	{
		flowGraph.StartRunning(this);
		curSpeed = speed.value;
		flow = f;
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
			flowGraph.StopRunning(this);
		}
	}

	public void Running()
	{
		EntityHandle entityHandle = m_moveEntity.value ?? flowGraph.entity;
		if (entityHandle == null)
		{
			MJLog.LogError("移动到目标失败，要移动的entity为null");
			flowGraph.StopRunning(this);
			_finish.Call(flow);
			return;
		}
		Vector3 vector = entityHandle.GetEntity<AliveEntity>().data.transform.position;
		Vector3 zero = Vector3.zero;
		if ((targetType == TargetType.Entity || baseOnCamera.value) && targetEntity.value == null)
		{
			flowGraph.StopRunning(this);
			_finish.Call(flow);
			return;
		}
		if (baseOnCamera.value)
		{
			Vector3 vector2 = targetEntity.value.entity.transform.position;
			Transform transform = CameraManager.mainCamera.transform;
			zero = vector2 + transform.right * offset.value.x + new Vector3(0f, offset.value.y, 0f) + new Vector3(transform.forward.x, 0f, transform.forward.z) * offset.value.z;
		}
		else if (targetType == TargetType.Entity)
		{
			zero = targetEntity.value.entity.transform.position;
			Quaternion rotation = targetEntity.value.entity.transform.rotation;
			zero += rotation * offset.value;
		}
		else
		{
			zero = targetPosition.value;
			zero += offset.value;
		}
		if (toGround.value)
		{
			WorldSceneManager.GetPositionHeight(zero, out var height, out var waterDepth);
			if (waterDepth > 0f)
			{
				zero.y = height + waterDepth;
			}
			else
			{
				zero.y = height;
			}
		}
		Vector3 vector3 = zero - vector;
		if (ignoreHeightDifference)
		{
			vector3.y = 0f;
		}
		float num = vector3.magnitude;
		if (targetEntity?.value != null && offset.value == Vector3.zero)
		{
			num = targetEntity.value.HitDistanceWith(entityHandle);
		}
		if (precision > 0f && (num <= precision || num <= curSpeed * flowGraph.deltaTime))
		{
			if (isPrecise)
			{
				if (ignoreHeightDifference)
				{
					zero.y = vector.y;
				}
				entityHandle.GetEntity<AliveEntity>().SetPosition(zero);
			}
			flowGraph.StopRunning(this);
			_finish.Call(flow);
			return;
		}
		if (speedType == SpeedType.uniformLinear)
		{
			float value = acceleration.value;
			if (num <= distance.value)
			{
				curSpeed -= acceleration.value * flowGraph.deltaTime;
				if (curSpeed <= 0f)
				{
					curSpeed = 0.1f;
				}
			}
			else
			{
				curSpeed += acceleration.value * flowGraph.deltaTime;
			}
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
		Vector3 velocity = vector3.normalized * curSpeed;
		m_distance += velocity.magnitude * flowGraph.deltaTime;
		if (maxDistance.value > 0f && m_distance >= maxDistance.value)
		{
			flowGraph.StopRunning(this);
			_finish.Call(flow);
		}
		else
		{
			entityHandle.GetEntity<AliveEntity>().Translate(velocity);
			_update.Call(flow);
		}
	}
}
