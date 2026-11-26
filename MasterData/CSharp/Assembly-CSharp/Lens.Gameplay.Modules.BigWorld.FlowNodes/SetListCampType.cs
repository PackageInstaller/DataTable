using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Description("批量设置单位阵营")]
[Name("批量设置单位阵营", 0)]
public class SetListCampType : CallableActionNode<List<int>, ECampType>
{
	public override void Invoke(List<int> entityList, ECampType campType)
	{
		if (entityList == null)
		{
			return;
		}
		foreach (int entity in entityList)
		{
			(EntityManager.GetEntity(entity) ?? parentNode.entity).GetEntity<AliveEntity>().data.SetCampType(campType);
		}
	}
}
