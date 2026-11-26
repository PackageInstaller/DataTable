using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Gameplay.Modules.BigWorld.Entity.BattleField.Fsm.Condition;

[Name("检查奇波能量", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckKiboCost : ConditionTask
{
	public BBParameter<int> cost;

	protected override string info => "检查奇波能量";

	protected override bool OnCheck()
	{
		return KiboDuelAPI.GetPlayerCardGroup()?.GetCurCost() >= cost.value;
	}
}
