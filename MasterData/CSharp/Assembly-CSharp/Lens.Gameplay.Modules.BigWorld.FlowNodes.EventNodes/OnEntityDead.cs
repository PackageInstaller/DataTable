using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("当Entity单位死亡", 0)]
[Category("Events/战场事件/Entity单位死亡")]
[Description("当战场上有任意一个Entity目标死亡时，会触发一次，并向外传出死亡位置，死亡时间戳，死亡单位Entity等信息")]
public class OnEntityDead : EventNode
{
	private FlowOutput output;

	private ValueOutput<EntityHandle> m_output_deadEntity;

	private ValueOutput<Vector3> m_output_position;

	private ValueOutput<Quaternion> m_output_rotation;

	private ValueOutput<float> m_output_deadTime;

	private ValueOutput<ECampType> m_output_campType;

	private EntityHandle m_targetEntity;

	protected override void RegisterPorts()
	{
		output = AddFlowOutput(" ");
		m_output_deadEntity = AddValueOutput("死亡的Entity", () => m_targetEntity);
		m_output_position = AddValueOutput("坐标", () => m_targetEntity.entity.transform.position);
		m_output_rotation = AddValueOutput("旋转", () => m_targetEntity.entity.transform.rotation);
		m_output_campType = AddValueOutput("阵营", () => m_targetEntity.entity.data.campType);
	}

	public override void OnGraphStarted()
	{
		EntityManager.AddOnEntityDeadHandler(OnEntityDeadCB);
	}

	public override void OnGraphStoped()
	{
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDeadCB);
	}

	private void OnEntityDeadCB(EntityHandle entity)
	{
		m_targetEntity = entity;
		output.Call(default);
	}
}
