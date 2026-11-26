using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("是否在飞行状态", 0)]
[Description("检查自身是否在飞行状态（包括空中Idle等，在空中状态就算；跳跃这种暂时的不算）")]
public class CheckIsFlying : ConditionTask
{
	protected override bool OnCheck()
	{
		return entity.GetEntity<AliveEntity>().IsAirMove();
	}
}
