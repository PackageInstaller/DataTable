using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/AirWall/Condition")]
[Name("检测是否有战斗", 0)]
[Description("判断该Entity是否在战斗中")]
public class CheckEntityBattle : BaseConditionTask
{
	protected override bool OnCondition()
	{
		return BattleManager.IsInBattle(entity);
	}
}
