using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("通知引导完成")]
[Name("通知引导完成", 0)]
public class NotifyGuideCompleted : ActionTask
{
	[Name("引导ID", 0)]
	public int guideID;

	protected override void OnExecute()
	{
		CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
		e.intArg = guideID;
		ExternalManager.DispatchEvent(EExternalEventType.CompleteGuide, e);
		e.Free();
		EndAction(success: true);
	}
}
