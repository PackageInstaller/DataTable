using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听GuideMask点击", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ClickMask : Flow_Guide_Condition_UIBase
{
	public override string name => "监听引导过程中玩家点击" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowUIClickSignal>().AddListener(CallBack);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
	}

	private void CallBack(bool target)
	{
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
		OnSuccess();
	}
}
