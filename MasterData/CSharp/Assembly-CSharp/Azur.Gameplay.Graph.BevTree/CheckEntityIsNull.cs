using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/AirWall/Condition")]
[Name("entity是不是为空", 0)]
[Description("判断entity是不是空")]
public class CheckEntityIsNull : BaseConditionTask
{
	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnCondition()
	{
		if (triggerEntity == null)
		{
			return true;
		}
		if (triggerEntity.value.entity == null)
		{
			return true;
		}
		return false;
	}
}
