using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity/移动&旋转")]
[Name("Get Position", 0)]
[Description("获取单位的当前坐标")]
public class GetEntityPosition : PureFunctionNode<Vector3, EntityHandle>
{
	[ExposeField]
	public Vector3 offset = Vector3.zero;

	public override Vector3 Invoke(EntityHandle entity)
	{
		if (entity == null)
		{
			entity = parentNode.graph.entity;
		}
		if (entity == null || entity.entity.data == null || entity.entity.data.transform == null || !entity.entity.data.transform.IsTransformValid())
		{
			return parentNode.graphAgent.transform.position + offset;
		}
		return entity.GetEntity<AliveEntity>().data.transform.position + offset;
	}
}
