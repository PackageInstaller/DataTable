using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听Drama对话结束消息", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ListenDramaSignal : Flow_Guide_Condition_UIBase
{
	public override string name => "监听FlowGuideDramaTextFinishSignal消息" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideDramaTextFinishSignal>().AddListener(Callback);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideDramaTextFinishSignal>().RemoveListener(Callback);
	}

	public void Callback()
	{
		OnSuccess();
	}
}
