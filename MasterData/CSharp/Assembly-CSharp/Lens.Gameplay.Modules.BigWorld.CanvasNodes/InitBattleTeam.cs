using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("初始化编队的显示数据")]
[Name("初始化编队的显示数据", 0)]
public class InitBattleTeam : ActionTask
{
	protected override string info => "初始化编队的显示数据";

	protected override void OnExecute()
	{
		ExternalManager.DispatchEvent(EExternalEventType.InitBattleTeam);
		EndAction();
	}

	protected override void OnStop()
	{
	}
}
