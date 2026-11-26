using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Description("交互获取奖励")]
[Name("获取交互奖励", 0)]
public class InteractReward : CommonOneBaseAction
{
	protected override bool OnPlay()
	{
		if (graphTarget is IDynamicContent { ContainerObjId: var containerObjId } && containerObjId > 0)
		{
			int entityId = 0;
			if (entity != null)
			{
				entityId = entity.GetEntity<AliveEntity>().data.entityId;
			}
			AzurWorld.service.map.TryInteractObject(containerObjId, entityId);
		}
		return true;
	}
}
