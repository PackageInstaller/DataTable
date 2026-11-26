using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Description("设置单位阵营")]
[Name("设置单位阵营", 0)]
public class SetCampType : CallableActionNode<EntityHandle, ECampType>
{
	public override void Invoke(EntityHandle entity, ECampType campType)
	{
		if (entity == null)
		{
			entity = parentNode.entity;
		}
		entity.GetEntity<AliveEntity>().data.SetCampType(campType);
	}
}
