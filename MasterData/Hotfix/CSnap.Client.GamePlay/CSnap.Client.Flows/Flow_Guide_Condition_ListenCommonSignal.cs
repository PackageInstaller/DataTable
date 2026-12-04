using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听驱动消息", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ListenCommonSignal : Flow_Guide_Condition_UIBase
{
	public override string name => "监听Flow驱动消息[FlowGuideTriggerSignal]" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideTriggerSignal>().AddListener(Callback);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideTriggerSignal>().RemoveListener(Callback);
	}

	public void Callback()
	{
		OnSuccess();
	}
}
