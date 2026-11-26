using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity/移动&旋转")]
[Name("Set Rotation", 0)]
[Description("设置单位的旋转")]
public class SetRotation : CallableActionNode<EntityHandle, Vector3>
{
	public override void Invoke(EntityHandle entity, Vector3 rotation)
	{
		entity.GetEntity<AliveEntity>().data.SetRotation(Quaternion.Euler(rotation));
	}
}
