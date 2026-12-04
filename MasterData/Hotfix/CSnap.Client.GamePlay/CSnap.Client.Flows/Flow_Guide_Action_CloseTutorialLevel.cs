using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导结束序章关卡", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_CloseTutorialLevel : Flow_Guide_Action_UIBase
{
	public override void Invoke()
	{
		Signals.Get<GuideTutorialPlayerQuitGameSignal>().Dispatch();
	}
}
