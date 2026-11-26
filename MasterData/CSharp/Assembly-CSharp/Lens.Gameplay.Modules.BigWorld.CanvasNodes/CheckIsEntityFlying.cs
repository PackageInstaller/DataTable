using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("Entity是否在飞行状态", 0)]
[Description("检查Entity是否在飞行状态（包括空中Idle等，在空中状态就算；跳跃这种暂时的不算）")]
public class CheckIsEntityFlying : ConditionTask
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
		return aliveEntity.IsAirMove();
	}
}
