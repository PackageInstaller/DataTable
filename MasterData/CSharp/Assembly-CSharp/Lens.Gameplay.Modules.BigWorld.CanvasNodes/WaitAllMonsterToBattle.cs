using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待所有怪物进入战斗状态")]
[Name("等待所有怪物进入战斗状态", 0)]
public class WaitAllMonsterToBattle : ActionTask
{
	protected override void OnExecute()
	{
		EndAction();
	}
}
