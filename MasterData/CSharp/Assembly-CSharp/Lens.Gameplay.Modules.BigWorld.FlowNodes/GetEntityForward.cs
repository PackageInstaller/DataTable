using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity/移动&旋转/方向")]
[Name("Get Forward", 0)]
[Description("获取单位的前方向")]
public class GetEntityForward : PureFunctionNode<Vector3, EntityHandle>
{
	public override Vector3 Invoke(EntityHandle entity)
	{
		if (entity == null)
		{
			entity = parentNode.graph.entity;
		}
		return entity.entity.data.transform.forward;
	}
}
