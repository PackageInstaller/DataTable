using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("停止状态机更新 - 先设置None状态再关闭状态机")]
[Name("停止状态机更新", 0)]
public class CallShutdown : ActionTask
{
	protected override string info => "停止状态机更新";

	protected override void OnExecute()
	{
		entity.entity.Transmit(ETransmitType.ShutdownAliveFsm, null);
		BattleManager.battleNormalCenter?.CallNormalOut(entity.entity.data.entityId);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
