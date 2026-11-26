using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("是否在游泳状态", 0)]
[Description("检查自身是否在游泳状态（包括水面Idle等，在水面就算）")]
public class CheckIsSwimming : ConditionTask
{
	protected override bool OnCheck()
	{
		return entity.GetEntity<AliveEntity>().IsWaterSurfaceMove();
	}
}
