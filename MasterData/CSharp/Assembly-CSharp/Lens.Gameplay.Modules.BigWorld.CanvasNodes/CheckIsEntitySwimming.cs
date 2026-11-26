using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("Entity是否在游泳状态", 0)]
[Description("检查Entity是否在游泳状态（包括水面Idle等，在水面就算）")]
public class CheckIsEntitySwimming : ConditionTask
{
	public BBParameter<EntityWrap> checkEntity;

	protected override bool OnCheck()
	{
		if (checkEntity == null)
		{
			return false;
		}
		Entity entity = checkEntity.value.entity.entity;
		if (entity == null)
		{
			return false;
		}
		if (!(entity is AliveEntity aliveEntity))
		{
			return false;
		}
		return aliveEntity.IsWaterSurfaceMove();
	}
}
