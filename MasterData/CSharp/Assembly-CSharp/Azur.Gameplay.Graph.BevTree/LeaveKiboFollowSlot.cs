using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("退出奇波跟随点阵", 0)]
public class LeaveKiboFollowSlot : EntityOneBaseAction
{
	protected override bool OnPlay()
	{
		Entity entity = base.entity?.entity;
		if (entity == null)
		{
			return false;
		}
		return AzurWorld.kiboFollowManager.KiboLeaveFollowSlot(entity.data.entityId);
	}
}
