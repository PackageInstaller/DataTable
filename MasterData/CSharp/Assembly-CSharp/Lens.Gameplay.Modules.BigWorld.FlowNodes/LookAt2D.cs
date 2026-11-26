using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity/移动&旋转")]
[Description("设置单位朝向目标坐标，仅计算XZ平面")]
public class LookAt2D : CallableActionNode<EntityHandle, Vector3>
{
	public override void Invoke(EntityHandle entity, Vector3 target)
	{
		Vector3 vector = target - entity.GetEntity<AliveEntity>().transform.position;
		Quaternion rotation = Quaternion.AngleAxis(Mathf.Atan2(vector.y, vector.x) * 57.29578f, Vector3.forward);
		entity.GetEntity<AliveEntity>().data.SetRotation(rotation);
	}
}
