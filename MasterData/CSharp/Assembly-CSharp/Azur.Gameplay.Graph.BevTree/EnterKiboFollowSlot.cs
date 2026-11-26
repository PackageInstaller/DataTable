using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("进入奇波跟随点阵", 0)]
[Description("如果不处理失败，则要默认已经加载且有空位；如已经在点阵中，返回成功")]
public class EnterKiboFollowSlot : EntityOneBaseAction
{
	protected override bool OnPlay()
	{
		Entity entity = base.entity?.entity;
		if (entity == null)
		{
			return false;
		}
		return AzurWorld.kiboFollowManager.KiboEnterFollowSlot(entity.data.entityId);
	}
}
