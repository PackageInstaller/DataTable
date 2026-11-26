using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("进入战斗触发引导")]
[Name("进入战斗触发引导", 0)]
public class StartBattleGuide : ActionTask
{
	protected override string info => "进入战斗触发引导";

	protected override void OnExecute()
	{
		BattleGuideManager.EnterBattle();
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
