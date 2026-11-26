using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/AirWall/Condition")]
[Name("检测是否有触碰", 0)]
[Description("检测是否有触碰")]
public class CheckIsTrigger : BaseConditionTask
{
	protected override bool OnCondition()
	{
		if (entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldItemEntity worldItemEntity))
		{
			return false;
		}
		return worldItemEntity.data.TriggerEntityId != 0;
	}
}
