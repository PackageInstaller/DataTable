using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity/移动&旋转")]
[Description("设置单位朝向目标坐标")]
public class LookAt : CallableActionNode<EntityHandle, Vector3>
{
	public override void Invoke(EntityHandle entity, Vector3 target)
	{
		Quaternion rotation = Quaternion.LookRotation(target - entity.GetEntity<AliveEntity>().transform.position);
		entity.GetEntity<AliveEntity>().data.SetRotation(rotation);
	}
}
