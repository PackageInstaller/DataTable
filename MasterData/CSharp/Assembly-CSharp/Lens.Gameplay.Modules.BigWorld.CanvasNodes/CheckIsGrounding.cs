using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("是否在地面状态", 0)]
[Description("检查自身是否在地面状态（包括浅水涉水）")]
public class CheckIsGrounding : ConditionTask
{
	protected override bool OnCheck()
	{
		return entity.GetEntity<AliveEntity>().IsGroundMove();
	}
}
