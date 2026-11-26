using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("设置最后怪物死亡Id")]
[Name("设置最后怪物死亡Id", 0)]
public class SetFightOverEntityId : ActionTask
{
	[Name("(set)设置最后怪物死亡Id", 0)]
	public BBParameter<int> overEntityId;

	protected override string info => "设置最后怪物死亡Id";

	protected override void OnExecute()
	{
		overEntityId.value = BattleManager.battleNormalCenter.overDyingMonsterId;
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
