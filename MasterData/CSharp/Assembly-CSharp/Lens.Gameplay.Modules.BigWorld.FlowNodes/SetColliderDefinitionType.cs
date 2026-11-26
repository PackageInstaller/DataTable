using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Description("设置单位碰撞")]
[Name("设置单位碰撞", 0)]
public class SetColliderDefinitionType : CallableActionNode<EntityHandle, EColliderDefinitionType>
{
	public override void Invoke(EntityHandle entity, EColliderDefinitionType colliderDefinitionType)
	{
		if (entity == null)
		{
			entity = parentNode.entity;
		}
		entity.GetEntity<AliveEntity>().data.SetCollisionType((int)colliderDefinitionType);
	}
}
