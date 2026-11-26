using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Functions/模型")]
[Name("模型破碎", 0)]
[Description("使指定模型开始破碎。\n模型上必须附加<FractureComponent>脚本\n当蓝图被销毁或者Recover被触发时，会将模型恢复\n仅[模拟速度]和[模拟进度]字段可在运行时修改\n[模拟进度]横轴为时间，纵轴为进度\n")]
[ContextDefinedInputs(new Type[] { typeof(IModel) })]
public class StartFracture : FlowNode, IRunning, IGraphElement
{
	public enum SimulationType
	{
		ByProgress,
		BySpeed
	}

	[GatherPortsCallback]
	public SimulationType simulationType;

	[Name("实际时长", 0)]
	public float duration = 10f;

	[Name("模拟时长", 0)]
	[ShowIf("simulationType", 0, false)]
	public float maxProgressTime = 1f;

	[Name("开始向后端请求掉落时长", 0)]
	public float dropTime = 5f;

	private FlowInput _in;

	private FlowInput _reset;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _complete;

	private FlowOutput _requestDrop;

	[Name("Model", 0)]
	[RequiredField]
	private ValueInput<IModel> m_model;

	private ValueInput<float> simulateSpeed;

	private ValueInput<AnimationCurve> simulateTime;

	private ValueInput<float> explosionTranslateEnergy;

	private ValueInput<float> explosionRotationalEnergy;

	private ValueInput<float> ShrinkSpeed;

	private ValueInput<float> explosionMassInfluence;

	[Tooltip("相对坐标")]
	private ValueInput<Vector3> explosionPoint;

	private ValueInput<Vector3> extraVelocity;

	private ValueInput<Vector3> acceleration;

	private FractureComponent m_fractureComponent;

	private Flow m_flow;

	private float m_enterTime;

	private bool isRequestDrop;

	public override string name => "            模型破碎            ";

	public bool isRunning { get; set; }

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", Start);
		_reset = AddFlowInput("Recover", (Flow flow) =>
		{
			if (m_fractureComponent != null)
			{
				m_fractureComponent.Recover();
			}
		});
		_out = AddFlowOutput(" ");
		_update = AddFlowOutput("Update");
		_complete = AddFlowOutput("Complete");
		_requestDrop = AddFlowOutput("RequestDrop");
		m_model = AddValueInput<IModel>("Model");
		if (simulationType == SimulationType.BySpeed)
		{
			simulateSpeed = AddValueInput<float>("模拟速度");
		}
		else
		{
			simulateTime = AddValueInput<AnimationCurve>("模拟进度");
		}
		explosionPoint = AddValueInput<Vector3>("爆炸点").SetDefaultAndSerializedValue(Vector3.zero);
		explosionTranslateEnergy = AddValueInput<float>("位移系数").SetDefaultAndSerializedValue(2f);
		explosionRotationalEnergy = AddValueInput<float>("旋转系数").SetDefaultAndSerializedValue(2f);
		explosionMassInfluence = AddValueInput<float>("质量影响").SetDefaultAndSerializedValue(0.5f);
		ShrinkSpeed = AddValueInput<float>("收缩速度").SetDefaultAndSerializedValue(0f);
		extraVelocity = AddValueInput<Vector3>("额外冲量").SetDefaultAndSerializedValue(Vector3.zero);
		acceleration = AddValueInput<Vector3>("加速度").SetDefaultAndSerializedValue(Vector3.zero);
	}

	private void Start(Flow f)
	{
		m_flow = f;
		IModel model = flowGraph.entity.GetEntity<AliveEntity>().model;
		if (model == null)
		{
			Error("Model is null");
			return;
		}
		m_fractureComponent = model.Get<FractureComponent>();
		if (m_fractureComponent == null)
		{
			Error("模型[" + model.transform.name + "]不存在<FractureComponent>");
			return;
		}
		m_enterTime = TimeManager.globalTime;
		isRequestDrop = false;
		if (simulationType == SimulationType.BySpeed)
		{
			m_fractureComponent.simulateSpeedScale = simulateSpeed.value;
		}
		else if (simulationType == SimulationType.ByProgress)
		{
			m_fractureComponent.simulateSpeedScale = 0f;
			m_fractureComponent.progress = simulateTime.value.Evaluate((TimeManager.globalTime - m_enterTime) / duration) * maxProgressTime;
		}
		m_fractureComponent.explosionTranslateEnergy = explosionTranslateEnergy.value;
		m_fractureComponent.explosionRotationalEnergy = explosionRotationalEnergy.value;
		m_fractureComponent.shrinkSpeed = ShrinkSpeed.value;
		m_fractureComponent.explosionMassInfluence = explosionMassInfluence.value;
		m_fractureComponent.explosionPoint = explosionPoint.value;
		m_fractureComponent.extraVelocity = extraVelocity.value;
		m_fractureComponent.acceleration = acceleration.value;
		m_fractureComponent.StartFracture();
		flowGraph.StartRunning(this);
		_out.Call(f);
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		m_fractureComponent = null;
	}

	public override void OnGraphStoped()
	{
		if (m_fractureComponent != null)
		{
			m_fractureComponent.Recover();
		}
	}

	public void Running()
	{
		if (m_fractureComponent == null)
		{
			flowGraph.StopRunning(this);
			return;
		}
		if (TimeManager.globalTime - m_enterTime >= duration)
		{
			flowGraph.StopRunning(this);
			_complete.Call(m_flow);
			return;
		}
		if (TimeManager.globalTime - m_enterTime >= dropTime && !isRequestDrop)
		{
			isRequestDrop = true;
			_requestDrop.Call(m_flow);
		}
		if (simulationType == SimulationType.BySpeed)
		{
			m_fractureComponent.simulateSpeedScale = simulateSpeed.value;
		}
		else if (simulationType == SimulationType.ByProgress)
		{
			m_fractureComponent.simulateSpeedScale = 0f;
			m_fractureComponent.progress = simulateTime.value.Evaluate((TimeManager.globalTime - m_enterTime) / duration) * maxProgressTime;
		}
		_update.Call(m_flow);
	}

	[ContextMenu("关联文档")]
	public void URL()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/AfiNwj1PTisANbkBmDhcqi50nMe");
	}
}
