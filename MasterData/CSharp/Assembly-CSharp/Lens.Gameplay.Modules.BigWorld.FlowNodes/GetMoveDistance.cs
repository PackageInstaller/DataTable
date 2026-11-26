using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("获取两个entity之间的距离", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("获取两个entity之间的距离")]
public class GetMoveDistance : FlowNode
{
	[RequiredField]
	private ValueInput<EntityHandle> m_moveEntity;

	private ValueInput<EntityHandle> m_targetEntity;

	private ValueInput<Vector3> m_offset;

	protected override void RegisterPorts()
	{
		m_moveEntity = AddValueInput<EntityHandle>("要移动的entity");
		m_targetEntity = AddValueInput<EntityHandle>("目标Entity");
		m_offset = AddValueInput<Vector3>("基于目标偏移值");
		AddValueOutput("输出位移值", GetDistance);
	}

	private Vector3 GetDistance()
	{
		if (m_targetEntity.value == null || m_moveEntity.value == null)
		{
			return Vector3.zero;
		}
		if (m_targetEntity.value.IsValid() && m_moveEntity.value.IsValid())
		{
			return (m_targetEntity.value.entity.transform.position + m_targetEntity.value.entity.transform.rotation * m_offset.value - m_moveEntity.value.entity.transform.position) / m_moveEntity.value.entity.data.deltaTime;
		}
		return Vector3.zero;
	}
}
