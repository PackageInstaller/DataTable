using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/AirWall/Condition")]
[Name("检测是否在飞行", 0)]
[Description("判断是否在飞行")]
public class CheckEntityFall : BaseConditionTask
{
	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnCondition()
	{
		if (triggerEntity == null)
		{
			return false;
		}
		Entity entity = triggerEntity.value.entity.entity;
		if (entity == null)
		{
			return false;
		}
		if (!(entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.state.IsFlying())
		{
			return true;
		}
		return false;
	}
}
