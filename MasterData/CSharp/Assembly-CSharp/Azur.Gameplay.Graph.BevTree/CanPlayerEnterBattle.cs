using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("玩家/状态判定")]
[Description("检测玩家是否能进入战斗")]
[Name("能否进入战斗", 0)]
public class CanPlayerEnterBattle : BaseConditionTask
{
	protected override bool OnCondition()
	{
		return !WorldAdapter.GetPlayerIsUnbelievable();
	}
}
