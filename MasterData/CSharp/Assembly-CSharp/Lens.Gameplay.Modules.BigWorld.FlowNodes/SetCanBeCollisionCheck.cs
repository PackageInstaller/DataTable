using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Description("设置单位可否被选中")]
[Name("设置单位可否被选中", 0)]
public class SetCanBeCollisionCheck : CallableActionNode<EntityHandle, bool>
{
	public override void Invoke(EntityHandle entity, bool value)
	{
		if (entity == null)
		{
			entity = parentNode.entity;
		}
		entity.GetEntity<AliveEntity>().data.SetCanBeCollisionChecked(value);
	}
}
