using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导关闭所有看板娘", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_CloseDialog : Flow_Guide_Action_UIBase
{
	public override string name => "引导关闭看板娘对话栏，并且清空看板娘队列";

	public override void Invoke()
	{
		Signals.Get<FlowDialogCloseListenSignal>().Dispatch();
	}
}
