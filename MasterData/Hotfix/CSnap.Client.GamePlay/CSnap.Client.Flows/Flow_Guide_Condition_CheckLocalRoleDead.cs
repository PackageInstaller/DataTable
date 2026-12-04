using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导检查本机玩家死亡", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_CheckLocalRoleDead : Flow_Guide_Condition_Base
{
	public override string name => "引导检查本机玩家死亡" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<OnLocalPlayerDeadSignal>().AddListener(CallBack);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<OnLocalPlayerDeadSignal>().RemoveListener(CallBack);
	}

	private void CallBack()
	{
		Log("[Flow_Guide_Condition_CheckLocalRoleDead] 触发本机玩家死亡");
		OnSuccess();
	}
}
