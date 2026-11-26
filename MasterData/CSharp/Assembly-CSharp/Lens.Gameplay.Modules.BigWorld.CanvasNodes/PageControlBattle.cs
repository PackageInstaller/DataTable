using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("控制战斗主界面开关")]
[Name("控制战斗主界面开关", 0)]
public class PageControlBattle : ActionTask
{
	[Name("开启|关闭", 0)]
	public bool isOpen;

	protected override string info => "控制战斗主界面开关";

	protected override void OnExecute()
	{
		CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
		e.boolArg = isOpen;
		ExternalManager.DispatchEvent(EExternalEventType.PageControlBattle, e);
		ClassManager.Free(e);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
