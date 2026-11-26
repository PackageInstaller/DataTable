using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Name("Get Entity属性(Enum)", 0)]
[Description("根据Battle_Info中的ID获取单位的属性")]
public class GetEntityPropertyEnum : PureFunctionNode<float, EntityHandle, EBattlePropertyType>
{
	public override float Invoke(EntityHandle entity, EBattlePropertyType ID)
	{
		if (entity == null)
		{
			entity = parentNode.graph.entity;
		}
		return entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue((int)ID);
	}
}
