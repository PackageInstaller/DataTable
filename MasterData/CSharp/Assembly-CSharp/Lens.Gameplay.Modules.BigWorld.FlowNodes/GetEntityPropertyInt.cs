using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Name("Get Entity属性(int)", 0)]
[Description("根据Battle_Info中的ID获取单位的属性")]
public class GetEntityPropertyInt : PureFunctionNode<float, EntityHandle, int>
{
	public override float Invoke(EntityHandle entity, int ID)
	{
		if (entity == null)
		{
			entity = parentNode.graph.entity;
		}
		return entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue(ID);
	}
}
