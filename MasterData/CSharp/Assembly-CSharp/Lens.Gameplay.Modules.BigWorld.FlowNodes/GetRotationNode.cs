using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("获取节点角度", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("获取节点的欧拉角度")]
public class GetRotationNode : FlowNode
{
	private ValueInput<string> m_NodePath;

	protected override void RegisterPorts()
	{
		m_NodePath = AddValueInput<string>("节点路径");
		AddValueOutput("节点角度", GetNodeRotation);
	}

	private Vector3 GetNodeRotation()
	{
		Transform transform = entity.entity.transform.GetRawTransform().Find(m_NodePath.value);
		if ((bool)transform)
		{
			return transform.transform.localEulerAngles;
		}
		return Vector3.up;
	}
}
