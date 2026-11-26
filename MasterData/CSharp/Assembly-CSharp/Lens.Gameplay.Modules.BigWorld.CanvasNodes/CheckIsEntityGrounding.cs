using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("Entity是否在地面状态", 0)]
[Description("检查Entity是否在地面状态（包括浅水涉水）")]
public class CheckIsEntityGrounding : ConditionTask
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
		return aliveEntity.IsGroundMove();
	}
}
