using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("隐藏Boss血条")]
[Name("隐藏Boss血条", 0)]
public class HideBossHPBar : ActionTask
{
	[Name("隐藏", 0)]
	public bool hide = true;

	protected override string info => "隐藏Boss血条";

	protected override void OnExecute()
	{
		CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
		e.boolArg = hide;
		ExternalManager.DispatchEvent(EExternalEventType.HideBossHPBar, e);
		ClassManager.Free(e);
		EndAction();
	}
}
