using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("旋转节点", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("将单位以一定角度旋转")]
public class RotateNode : FlowNode, IRunning, IGraphElement
{
	public enum ESpeedType
	{
		[InspectorName("匀速")]
		Linear,
		[InspectorName("立即")]
		Immediately
	}

	public enum ERotationType
	{
		[InspectorName("相对角度旋转")]
		RelativeAngle,
		[InspectorName("绝对角度旋转")]
		AbsoluteAngle,
		[InspectorName("转向目标坐标")]
		TargetPosition
	}

	public enum ENodeType
	{
		[InspectorName("节点")]
		Node,
		[InspectorName("实体")]
		Entity
	}

	[GatherPortsCallback]
	[Name("节点类型", 0)]
	public ENodeType m_NodeType;

	[GatherPortsCallback]
	[Name("旋转类型", 0)]
	public ERotationType m_RotateType;

	[GatherPortsCallback]
	[Name("速度类型", 0)]
	public ESpeedType m_SpeedType;

	[GatherPortsCallback]
	[Name("是否旋转特定Entity", 0)]
	public bool m_IsRotateEntity;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowFinish;

	private FlowOutput m_FlowOutput;

	private ValueInput<string> m_NodePath;

	private ValueInput<float> m_TargetAngle;

	private ValueInput<float> m_Speed;

	private ValueInput<Vector3> m_RotateDirection;

	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<EntityHandle> m_RotateEntity;

	private Quaternion m_TargetRotation;

	private Transform m_NodeTransform;

	private Flow m_Flow;

	private bool m_IsOver;

	private bool m_IsUpdating;

	private float m_LastUpdateTime;

	public bool isRunning { get; set; }

	protected override void RegisterPorts()
	{
		if (m_NodeType == ENodeType.Node)
		{
			m_NodePath = AddValueInput<string>("节点路径");
		}
		if (m_RotateType == ERotationType.AbsoluteAngle || m_RotateType == ERotationType.RelativeAngle)
		{
			m_TargetAngle = AddValueInput<float>("角度值");
		}
		if (m_SpeedType == ESpeedType.Linear)
		{
			m_Speed = AddValueInput<float>("速度");
		}
		if (m_IsRotateEntity)
		{
			m_RotateEntity = AddValueInput<EntityHandle>("旋转Entity");
		}
		else
		{
			m_Entity = AddValueInput<EntityHandle>("自定义旋转Entity");
		}
		m_RotateDirection = AddValueInput<Vector3>("旋转轴(默认为y轴)");
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowFinish = AddFlowOutput("Finish");
	}

	protected override void OnReset()
	{
		base.OnReset();
		RemoveUpdateEvent();
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		RemoveUpdateEvent();
	}

	public void Running()
	{
		if (m_IsOver)
		{
			ClearCache();
			RemoveUpdateEvent();
			m_FlowFinish.Call(m_Flow);
			return;
		}
		float num = ((m_LastUpdateTime == 0f) ? Time.deltaTime : (Time.time - m_LastUpdateTime));
		m_LastUpdateTime = Time.time;
		Quaternion quaternion = Quaternion.RotateTowards(GetCurrentRotation(), m_TargetRotation, m_Speed.value * num);
		DoRotate(quaternion);
		if (quaternion == m_TargetRotation)
		{
			DoRotate(m_TargetRotation);
			m_IsOver = true;
		}
	}

	private void OnFlowInput(Flow flow)
	{
		ClearCache();
		m_Flow = flow;
		m_FlowOutput.Call(flow);
		InitTargetRotation();
		if (m_SpeedType != ESpeedType.Immediately)
		{
			m_IsOver = false;
			AddUpdateEvent();
		}
		else
		{
			DoRotate(m_TargetRotation);
			ClearCache();
			m_FlowFinish.Call(flow);
		}
	}

	private void ClearCache()
	{
		m_NodeTransform = null;
		m_LastUpdateTime = 0f;
		RemoveUpdateEvent();
	}

	private void InitTargetRotation()
	{
		Vector3 vector = ((m_RotateDirection.value == Vector3.zero) ? Vector3.up : m_RotateDirection.value);
		if (m_RotateType == ERotationType.RelativeAngle)
		{
			m_TargetRotation = GetCurrentRotation() * Quaternion.Euler(m_TargetAngle.value * vector);
		}
		else if (m_RotateType == ERotationType.AbsoluteAngle)
		{
			m_TargetRotation = Quaternion.Euler(m_TargetAngle.value * vector);
		}
	}

	private Quaternion GetCurrentRotation()
	{
		if (m_NodeType == ENodeType.Node)
		{
			return GetNodeTransform().localRotation;
		}
		return GetRotateEntity().entity.transform.rotation;
	}

	private void DoRotate(Quaternion rotation)
	{
		if (m_NodeType == ENodeType.Node)
		{
			GetNodeTransform().localRotation = rotation;
		}
		else if (m_IsRotateEntity)
		{
			if (GetRotateEntity().entity is AliveEntity aliveEntity)
			{
				aliveEntity.SetRotation(rotation);
			}
		}
		else if (GetRotateEntity().entity is AliveEntity aliveEntity2)
		{
			aliveEntity2.Rotate(rotation);
		}
	}

	private Transform GetNodeTransform()
	{
		if (!m_NodeTransform)
		{
			if (entity == null)
			{
				m_NodeTransform = m_Entity.value.entity.transform.GetRawTransform().Find(m_NodePath.value);
			}
			else
			{
				m_NodeTransform = GetRotateEntity().entity.transform.GetRawTransform().Find(m_NodePath.value);
			}
		}
		return m_NodeTransform;
	}

	private EntityHandle GetRotateEntity()
	{
		if (m_IsRotateEntity)
		{
			return m_RotateEntity.value;
		}
		return entity;
	}

	private void AddUpdateEvent()
	{
		if (!m_IsUpdating)
		{
			UpdateSource.AddIndependentUpdate(OnUpdateEvent, "RotateNode");
			m_IsUpdating = true;
		}
	}

	private void RemoveUpdateEvent()
	{
		if (m_IsUpdating)
		{
			UpdateSource.RemoveIndependentUpdate(OnUpdateEvent);
			m_IsUpdating = false;
		}
	}

	private void OnUpdateEvent()
	{
		Running();
	}
}
