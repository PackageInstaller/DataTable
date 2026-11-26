using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("初始化序章临时编队的显示数据")]
[Name("初始化序章临时编队的显示数据", 0)]
public class InitInterimBattleTeam : ActionTask
{
	protected override string info => "初始化序章临时编队的显示数据";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		ExternalManager.DispatchEvent(EExternalEventType.InitInterimBattleTeam);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
