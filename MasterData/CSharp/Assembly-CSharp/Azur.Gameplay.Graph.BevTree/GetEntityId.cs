using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取entityId", 0)]
[Description("获取指定entity的entityId")]
public class GetEntityId : EntityOneBaseAction
{
	public BBParameter<EntityWrap> targetEntity;

	public BBParameter<int> entityId;

	protected override bool OnPlay()
	{
		if (targetEntity == null)
		{
			EndAction(success: false);
			return false;
		}
		if (targetEntity.value.entity == null)
		{
			EndAction(success: false);
			return false;
		}
		entityId.value = targetEntity.value.entity.GetEntity<AliveEntity>().data.entityId;
		return true;
	}
}
