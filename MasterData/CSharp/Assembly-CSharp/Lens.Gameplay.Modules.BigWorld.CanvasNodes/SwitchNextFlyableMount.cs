using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("切到下一个飞行坐骑")]
[Name("切到下一个飞行坐骑", 0)]
public class SwitchNextFlyableMount : ActionTask
{
	protected override void OnExecute()
	{
		AzurWorld.mountMgr.SwitchNextFlyableMount();
		EndAction(success: true);
	}
}
